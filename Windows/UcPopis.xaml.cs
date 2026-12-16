using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfAmsterdam
{
    /// <summary>
    /// Strana u prozoru Transakcije koja može imati nesačuvane izmene.
    /// Prozor je pita pre promene stavke menija i pre zatvaranja.
    /// </summary>
    public interface IStranaSaIzmenama
    {
        bool MozeNapustiti();
    }

    /// <summary>
    /// Popis: unos stanja artikala (bez normativa) na početku izabranog dana u tabelu ArtikliStanje.
    /// Knjižno stanje je obračunsko stanje na početku tog dana (bez prodaje tog dana i otvorenih stolova).
    /// </summary>
    public partial class UcPopis : UserControl, IStranaSaIzmenama
    {
        private const string KolPopisano = "Popisano";
        private const string KolKnjizno = "Knjižno stanje";
        private const string KolRazlika = "Razlika";

        private static readonly CultureInfo Sr = CultureInfo.GetCultureInfo("sr-Latn-RS");
        private static readonly Brush PozadinaIzmenljive = new SolidColorBrush(Color.FromRgb(0xFF, 0xFB, 0xEA));
        private static readonly Brush Uspeh = new SolidColorBrush(Color.FromRgb(0x27, 0xAE, 0x60));
        private static readonly Brush Greska = new SolidColorBrush(Color.FromRgb(0xC0, 0x39, 0x2B));

        private readonly DataGridFilter filter;
        private DataTable tabela;
        private DateTime datum;
        private bool vracanjeDatuma;

        public UcPopis()
        {
            InitializeComponent();

            filter = new DataGridFilter(dgPopis);
            filter.Promenjeno += () =>
            {
                txtBrojRedova.Text = filter.Aktivan
                    ? "Prikazano artikala: " + filter.BrojPrikazanih + " od " + filter.BrojUkupno
                    : "Ukupno artikala: " + filter.BrojUkupno;
            };

            datum = DateTime.Today;
            vracanjeDatuma = true;
            dpDatum.SelectedDate = datum;
            vracanjeDatuma = false;
            Ucitaj();
        }

        /// <summary>
        /// Učitava artikle sa knjižnim stanjem na početku dana i ranije unet popis za taj dan
        /// </summary>
        private void Ucitaj()
        {
            // Knjižno stanje na početku dana = stanje na kraju prethodnog dana, bez otvorenih stolova
            DataTable dt = StanjeArtikala.Citaj(
                "SELECT a.IdArtikal AS \"Šifra\", a.Naziv AS \"Naziv artikla\", IFNULL(a.ProdajnaJedMere, '') AS \"JM\", " +
                "s.Stanje AS \"" + KolKnjizno + "\" " +
                "FROM Artikli a JOIN s ON s.IdArtikal = a.IdArtikal WHERE a.aktivan = 1 ORDER BY a.Naziv",
                datum.AddDays(-1), false);

            DataColumn popisano = dt.Columns.Add(KolPopisano, typeof(string));
            DataColumn razlika = dt.Columns.Add(KolRazlika, typeof(double));

            DataTable ranije = DatabaseHelper.ReaderTabela(Window2.konekcija,
                "SELECT IdArtikal, Stanje FROM ArtikliStanje WHERE Datum = '" + StanjeArtikala.DanIso(datum) + "'");
            var unetoRanije = ranije.Rows.Cast<DataRow>().ToDictionary(r => Convert.ToInt64(r[0]), r => Convert.ToDouble(r[1]));

            foreach (DataRow r in dt.Rows)
            {
                if (unetoRanije.TryGetValue(Convert.ToInt64(r["Šifra"]), out double st))
                    r[popisano] = st.ToString("0.####", Sr);
                IzracunajRazliku(r);
            }
            dt.AcceptChanges();
            dt.ColumnChanged += (s, e) =>
            {
                if (e.Column.ColumnName == KolPopisano) IzracunajRazliku(e.Row);
            };

            tabela = dt;
            filter.Povezi(dt);
            dt.RowChanged += (s, e) => btnSacuvaj.IsEnabled = ImaIzmena();
            dgPopis.ItemsSource = dt.DefaultView;
            btnSacuvaj.IsEnabled = false;
            Status(unetoRanije.Count > 0
                ? "Za " + datum.ToString("dd.MM.yyyy.") + " je već uneto " + unetoRanije.Count + " popisanih artikala."
                : "Za " + datum.ToString("dd.MM.yyyy.") + " još nema unetog popisa.", null);
        }

        private static bool Broj(string tekst, out double broj)
        {
            return double.TryParse((tekst ?? "").Trim().Replace(',', '.'), NumberStyles.Float,
                CultureInfo.InvariantCulture, out broj);
        }

        private static void IzracunajRazliku(DataRow r)
        {
            string tekst = Convert.ToString(r[KolPopisano]);
            r[KolRazlika] = Broj(tekst, out double p) ? (object)(p - Convert.ToDouble(r[KolKnjizno])) : DBNull.Value;
        }

        private bool ImaIzmena()
        {
            return tabela != null && tabela.GetChanges() != null;
        }

        private void dgPopis_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() => btnSacuvaj.IsEnabled = ImaIzmena()));
        }

        private void btnSacuvaj_Click(object sender, RoutedEventArgs e)
        {
            Sacuvaj();
        }

        /// <summary>
        /// Upisuje izmenjene redove: broj upisuje stanje na dan popisa, prazno polje briše ranije uneto
        /// </summary>
        private bool Sacuvaj()
        {
            dgPopis.CommitEdit(DataGridEditingUnit.Row, true);
            if (!ImaIzmena()) return true;

            var stavke = new List<KeyValuePair<long, double?>>();
            var neispravni = new List<string>();
            foreach (DataRow r in tabela.Rows)
            {
                if (r.RowState != DataRowState.Modified) continue;
                string tekst = Convert.ToString(r[KolPopisano]).Trim();
                string ranije = Convert.ToString(r[KolPopisano, DataRowVersion.Original]).Trim();
                if (tekst == ranije) continue;

                long id = Convert.ToInt64(r["Šifra"]);
                if (tekst == "") stavke.Add(new KeyValuePair<long, double?>(id, null));
                else if (Broj(tekst, out double v) && v >= 0) stavke.Add(new KeyValuePair<long, double?>(id, v));
                else neispravni.Add(r["Naziv artikla"] + " (" + tekst + ")");
            }

            if (neispravni.Count > 0)
            {
                Status("Popis nije sačuvan. Neispravne količine: " + string.Join(", ", neispravni.Take(10)) +
                    (neispravni.Count > 10 ? " i još " + (neispravni.Count - 10) : ""), false);
                return false;
            }

            try
            {
                StanjeArtikala.SnimiPopis(datum, stavke);
                Ucitaj();
                Status("Sačuvano: " + stavke.Count(s => s.Value.HasValue) + " popisanih artikala" +
                    (stavke.Any(s => !s.Value.HasValue) ? ", obrisano: " + stavke.Count(s => !s.Value.HasValue) : "") +
                    " za " + datum.ToString("dd.MM.yyyy.") + ".", true);
                return true;
            }
            catch (Exception ex)
            {
                Status("Popis nije sačuvan: " + ex.Message, false);
                return false;
            }
        }

        public bool MozeNapustiti()
        {
            dgPopis.CommitEdit(DataGridEditingUnit.Row, true);
            if (!ImaIzmena()) return true;

            MessageBoxResult odgovor = MessageBox.Show(Window.GetWindow(this),
                "Popis za " + datum.ToString("dd.MM.yyyy.") + " ima nesačuvane izmene.\n\nDa li želite da ih sačuvate?",
                "Nesačuvane izmene", MessageBoxButton.YesNoCancel, MessageBoxImage.Warning);
            if (odgovor == MessageBoxResult.Yes) return Sacuvaj();
            if (odgovor == MessageBoxResult.No)
            {
                tabela.RejectChanges();
                return true;
            }
            return false;
        }

        private void dpDatum_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (vracanjeDatuma || dpDatum.SelectedDate == null || dpDatum.SelectedDate.Value.Date == datum) return;

            if (!MozeNapustiti())
            {
                // Vraća se prethodni datum posle završetka tekuće promene
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    vracanjeDatuma = true;
                    dpDatum.SelectedDate = datum;
                    vracanjeDatuma = false;
                }));
                return;
            }
            datum = dpDatum.SelectedDate.Value.Date;
            Ucitaj();
        }

        private void Status(string poruka, bool? uspeh)
        {
            txtStatus.Text = poruka;
            txtStatus.Foreground = uspeh == null ? Brushes.DimGray : uspeh.Value ? Uspeh : Greska;
        }

        /// <summary>
        /// Brojevi desno (stanja sa dve decimale); menja se samo kolona Popisano (svetložuta)
        /// </summary>
        private void dgPopis_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (!(e.Column is DataGridTextColumn kolona) || e.PropertyName.StartsWith("__f_")) return;
            bool izmenljiva = e.PropertyName == KolPopisano;
            kolona.IsReadOnly = !izmenljiva;

            Type tip = e.PropertyType;
            bool decimalni = tip == typeof(double);
            bool desno = decimalni || tip == typeof(long) || izmenljiva;
            var b = kolona.Binding as System.Windows.Data.Binding;
            if (decimalni && b != null) b.StringFormat = "N2";

            Style stil = new Style(typeof(TextBlock));
            stil.Setters.Add(new Setter(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center));
            stil.Setters.Add(new Setter(TextBlock.TextAlignmentProperty, desno ? TextAlignment.Right : TextAlignment.Left));
            stil.Setters.Add(new Setter(TextBlock.PaddingProperty, desno ? new Thickness(0, 0, 8, 0) : new Thickness(8, 0, 0, 0)));
            kolona.ElementStyle = stil;

            if (izmenljiva)
            {
                Style unos = new Style(typeof(TextBox));
                unos.Setters.Add(new Setter(TextBox.TextAlignmentProperty, TextAlignment.Right));
                kolona.EditingElementStyle = unos;

                Style celija = new Style(typeof(DataGridCell));
                celija.Setters.Add(new Setter(Control.BackgroundProperty, PozadinaIzmenljive));
                celija.Setters.Add(new Setter(Control.ForegroundProperty, Brushes.Black));
                kolona.CellStyle = celija;
                kolona.MinWidth = 130;
            }
            else if (decimalni) kolona.MinWidth = 130;
            else if (e.PropertyName == "Naziv artikla") kolona.Width = new DataGridLength(1, DataGridLengthUnitType.Star);
        }
    }
}
