using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace WpfAmsterdam
{
    /// <summary>
    /// Unos nabavki artikala (strana Nabavka u prozoru Transakcije).
    /// Količina se unosi u jedinici kupovine; u stanje ulazi količina x odnos kupovne i prodajne jedinice.
    /// </summary>
    public partial class UcNabavka : UserControl
    {
        private class Artikal
        {
            public long Id;
            public string Naziv, JmProdaja, JmKupovina, Kljuc;
            public double Odnos;
            public string Prikaz { get; set; }
        }

        private static readonly Brush Uspeh = new SolidColorBrush(Color.FromRgb(0x27, 0xAE, 0x60));
        private static readonly Brush Greska = new SolidColorBrush(Color.FromRgb(0xC0, 0x39, 0x2B));
        private static readonly CultureInfo Sr = CultureInfo.GetCultureInfo("sr-Latn-RS");

        private readonly List<Artikal> artikli = new List<Artikal>();
        private readonly DataGridFilter filter;
        private Artikal izabran;
        private bool ucitavanje = true;

        public UcNabavka()
        {
            InitializeComponent();

            filter = new DataGridFilter(dgNabavke);
            filter.Promenjeno += () =>
            {
                txtBrojRedova.Text = filter.Aktivan
                    ? "Prikazano redova: " + filter.BrojPrikazanih + " od " + filter.BrojUkupno
                    : "Ukupno redova: " + filter.BrojUkupno;
            };

            DateTime danas = DateTime.Today;
            dpDatum.DisplayDateEnd = danas;
            dpDatum.SelectedDate = danas;
            dpOd.SelectedDate = new DateTime(danas.Year, danas.Month, 1);
            dpDo.SelectedDate = danas;

            UcitajArtikle();
            PrikaziArtikle("");
            ucitavanje = false;
            UcitajNabavke();

            Loaded += (s, e) => txtPretraga.Focus();
        }

        private void UcitajArtikle()
        {
            DataTable dt = DatabaseHelper.ReaderTabela(Window2.konekcija,
                "SELECT IdArtikal, Naziv, IFNULL(ProdajnaJedMere, '') AS JmP, IFNULL(meraKupovina, '') AS JmK, " +
                "IFNULL(OdnosKupProd, 1) AS Odnos FROM Artikli WHERE aktivan = 1 AND IFNULL(normativ, 0) <> 1 ORDER BY Naziv");
            foreach (DataRow r in dt.Rows)
            {
                var a = new Artikal
                {
                    Id = Convert.ToInt64(r["IdArtikal"]),
                    Naziv = Convert.ToString(r["Naziv"]).Trim(),
                    JmProdaja = Convert.ToString(r["JmP"]).Trim(),
                    JmKupovina = Convert.ToString(r["JmK"]).Trim(),
                    Odnos = r["Odnos"] == DBNull.Value ? 1 : Convert.ToDouble(r["Odnos"])
                };
                // Bez jedinice kupovine ili sa neispravnim odnosom kupuje se u prodajnoj jedinici
                if (a.Odnos <= 0 || a.JmKupovina == "") { a.Odnos = 1; a.JmKupovina = a.JmProdaja; }
                if (a.JmProdaja == "") a.JmProdaja = a.JmKupovina;
                a.Prikaz = a.Naziv + "   ·   " + a.Id;
                a.Kljuc = DataGridFilter.Normalizuj(a.Naziv + " " + a.Id);
                artikli.Add(a);
            }
        }

        /// <summary>
        /// Lista artikala koji sadrže sve reči iz pretrage (najviše 200)
        /// </summary>
        private void PrikaziArtikle(string pretraga)
        {
            string[] reci = DataGridFilter.Normalizuj(pretraga).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            lstArtikli.ItemsSource = artikli.Where(a => reci.All(r => a.Kljuc.Contains(r))).Take(200).ToList();
        }

        private void txtPretraga_TextChanged(object sender, TextChangedEventArgs e)
        {
            PrikaziArtikle(txtPretraga.Text);
            if (lstArtikli.Items.Count == 1) lstArtikli.SelectedIndex = 0;
        }

        private void txtPretraga_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            // Strelica dole prelazi u listu, Enter bira prvi artikal i prelazi na količinu
            if (e.Key == Key.Down && lstArtikli.Items.Count > 0)
            {
                lstArtikli.SelectedIndex = Math.Max(0, lstArtikli.SelectedIndex);
                (lstArtikli.ItemContainerGenerator.ContainerFromIndex(lstArtikli.SelectedIndex) as ListBoxItem)?.Focus();
                e.Handled = true;
            }
            else if (e.Key == Key.Enter && lstArtikli.Items.Count > 0)
            {
                if (lstArtikli.SelectedIndex < 0) lstArtikli.SelectedIndex = 0;
                txtKolicina.Focus();
                e.Handled = true;
            }
        }

        private void lstArtikli_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            izabran = lstArtikli.SelectedItem as Artikal ?? izabran;
            PrikaziIzabran();
        }

        private void dpDatum_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!ucitavanje) PrikaziIzabran();
        }

        private void PrikaziIzabran()
        {
            if (izabran == null) return;
            txtOznakaKolicina.Text = "Količina (" + izabran.JmKupovina + ")";
            txtOznakaCena.Text = "Nabavna cena po " + izabran.JmKupovina;

            string odnos = izabran.Odnos == 1 ? ""
                : "\n1 " + izabran.JmKupovina + " = " + izabran.Odnos.ToString("0.####", Sr) + " " + izabran.JmProdaja;
            txtIzabran.Text = izabran.Naziv + "  (šifra " + izabran.Id + ")" + odnos +
                "\nTrenutno stanje: " + StanjeArtikala.Trenutno(izabran.Id).ToString("N2", Sr) + " " + izabran.JmProdaja;
            txtKolicina_TextChanged(null, null);
        }

        private void txtKolicina_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (izabran == null) return;
            txtUStanje.Text = Broj(txtKolicina.Text, out double kol) && kol > 0 && izabran.Odnos != 1
                ? "U stanje ulazi: " + (kol * izabran.Odnos).ToString("N2", Sr) + " " + izabran.JmProdaja
                : "";
        }

        /// <summary>
        /// Broj sa decimalnim zarezom ili tačkom (bez razdvajanja hiljada)
        /// </summary>
        private static bool Broj(string tekst, out double broj)
        {
            return double.TryParse((tekst ?? "").Trim().Replace(',', '.'), NumberStyles.Float,
                CultureInfo.InvariantCulture, out broj);
        }

        private void btnDodaj_Click(object sender, RoutedEventArgs e)
        {
            DateTime? datum = dpDatum.SelectedDate;
            double cena = 0;
            string greska = null;

            if (izabran == null) greska = "Izaberite artikal.";
            else if (datum == null) greska = "Izaberite datum nabavke.";
            else if (datum.Value.Date > DateTime.Today) greska = "Datum nabavke ne može biti u budućnosti.";
            else if (!Broj(txtKolicina.Text, out double k) || k <= 0) greska = "Unesite količinu veću od nule.";
            else if (txtCena.Text.Trim() != "" && (!Broj(txtCena.Text, out cena) || cena < 0))
                greska = "Nabavna cena nije ispravan broj.";

            if (greska != null)
            {
                Status(greska, false);
                return;
            }

            Broj(txtKolicina.Text, out double kolicina);
            try
            {
                StanjeArtikala.DodajNabavku(datum.Value.Date, izabran.Id, kolicina, izabran.Odnos, cena,
                    txtDobavljac.Text.Trim(), txtNapomena.Text.Trim());
                Status("Upisano: " + izabran.Naziv + ", " + kolicina.ToString("0.####", Sr) + " " + izabran.JmKupovina + ".", true);

                // Datum i dobavljač ostaju za sledeću stavku iste nabavke
                txtKolicina.Text = "";
                txtCena.Text = "";
                txtNapomena.Text = "";
                PrikaziIzabran();
                UcitajNabavke();
                txtPretraga.SelectAll();
                txtPretraga.Focus();
            }
            catch (Exception ex)
            {
                Status("Nabavka nije upisana: " + ex.Message, false);
            }
        }

        private void Status(string poruka, bool uspeh)
        {
            txtStatus.Text = poruka;
            txtStatus.Foreground = uspeh ? Uspeh : Greska;
        }

        private void Period_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ucitavanje) return;
            // Period mora da ima Od <= Do: pomera se drugi datum
            if (dpOd.SelectedDate > dpDo.SelectedDate)
            {
                ucitavanje = true;
                if (sender == dpOd) dpDo.SelectedDate = dpOd.SelectedDate;
                else dpOd.SelectedDate = dpDo.SelectedDate;
                ucitavanje = false;
            }
            UcitajNabavke();
        }

        private void UcitajNabavke()
        {
            DateTime od = (dpOd.SelectedDate ?? DateTime.Today).Date;
            DateTime @do = (dpDo.SelectedDate ?? od).Date;

            DataTable dt = DatabaseHelper.ReaderTabela(Window2.konekcija,
                "SELECT n.IdNabavka AS \"Br.\", n.Datum AS Dan, n.IdArtikal AS \"Šifra\", IFNULL(a.Naziv, '') AS \"Naziv artikla\", " +
                "CAST(n.Kolicina AS REAL) AS \"Količina\", IFNULL(NULLIF(a.meraKupovina, ''), IFNULL(a.ProdajnaJedMere, '')) AS \"JM\", " +
                "CAST(n.NabavnaCena AS REAL) AS \"Nabavna cena\", CAST(n.Kolicina * n.NabavnaCena AS REAL) AS \"Iznos\", " +
                "CAST(n.Kolicina * n.OdnosKupProd AS REAL) AS \"U stanje\", IFNULL(a.ProdajnaJedMere, '') AS \"Prod. JM\", " +
                "n.Dobavljac AS \"Dobavljač\", n.Napomena AS \"Napomena\" " +
                "FROM Nabavka n LEFT JOIN Artikli a ON a.IdArtikal = n.IdArtikal " +
                "WHERE n.Datum BETWEEN '" + StanjeArtikala.DanIso(od) + "' AND '" + StanjeArtikala.DanIso(@do) + "' " +
                "ORDER BY n.Datum DESC, n.IdNabavka DESC");

            // Prazan rezultat: SQLite ne zna tipove izračunatih kolona (byte[]) - prikazuju se kao tekst
            if (dt.Rows.Count == 0)
                foreach (DataColumn c in dt.Columns)
                    if (c.DataType == typeof(byte[])) c.DataType = typeof(string);

            // Datum kao DateTime na drugom mestu (sortiranje i prikaz dd.MM.yyyy.)
            DataColumn datum = new DataColumn("Datum", typeof(DateTime));
            dt.Columns.Add(datum);
            datum.SetOrdinal(1);
            foreach (DataRow r in dt.Rows)
                if (DateTime.TryParseExact(Convert.ToString(r["Dan"]), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out DateTime d))
                    r[datum] = d;
            dt.Columns.Remove("Dan");
            dt.AcceptChanges();

            filter.Povezi(dt);
            dgNabavke.ItemsSource = dt.DefaultView;
            btnObrisi.IsEnabled = false;
        }

        private void dgNabavke_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnObrisi.IsEnabled = dgNabavke.SelectedItem is DataRowView;
        }

        private void btnObrisi_Click(object sender, RoutedEventArgs e)
        {
            if (!(dgNabavke.SelectedItem is DataRowView red)) return;

            string opis = "br. " + red["Br."] + ": " + red["Naziv artikla"] + ", " +
                Convert.ToDouble(red["Količina"]).ToString("0.####", Sr) + " " + red["JM"] +
                (red["Datum"] is DateTime d ? " (" + d.ToString("dd.MM.yyyy.") + ")" : "");
            if (MessageBox.Show(Window.GetWindow(this), "Obrisati nabavku " + opis + "?\n\nStanje artikla će se umanjiti za tu količinu.",
                    "Brisanje nabavke", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                StanjeArtikala.ObrisiNabavku(Convert.ToInt64(red["Br."]));
                Status("Obrisana nabavka " + opis + ".", true);
                UcitajNabavke();
                PrikaziIzabran();
            }
            catch (Exception ex)
            {
                Status("Nabavka nije obrisana: " + ex.Message, false);
            }
        }

        /// <summary>
        /// Brojevi desno sa dve decimale (šifre i brojevi bez decimala), datum dd.MM.yyyy., naziv popunjava širinu
        /// </summary>
        private void dgNabavke_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (!(e.Column is DataGridTextColumn kolona) || e.PropertyName.StartsWith("__f_")) return;
            Type tip = e.PropertyType;
            bool decimalni = tip == typeof(double);
            bool ceo = tip == typeof(long);
            var b = kolona.Binding as System.Windows.Data.Binding;

            if (decimalni && b != null) b.StringFormat = "N2";
            if (tip == typeof(DateTime) && b != null) b.StringFormat = "dd.MM.yyyy.";

            Style stil = new Style(typeof(TextBlock));
            stil.Setters.Add(new Setter(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center));
            if (decimalni || ceo)
            {
                stil.Setters.Add(new Setter(TextBlock.TextAlignmentProperty, TextAlignment.Right));
                stil.Setters.Add(new Setter(TextBlock.PaddingProperty, new Thickness(0, 0, 8, 0)));
                kolona.MinWidth = decimalni ? 100 : 60;
            }
            else
            {
                stil.Setters.Add(new Setter(TextBlock.PaddingProperty, new Thickness(8, 0, 0, 0)));
                if (e.PropertyName == "Naziv artikla")
                    kolona.Width = new DataGridLength(1, DataGridLengthUnitType.Star);
            }
            kolona.ElementStyle = stil;
        }
    }
}
