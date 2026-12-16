using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfAmsterdam
{
    public partial class DlgTransakcije : Window
    {
        // Tabele u kojima je tekstualna kolona već dobila preostalu širinu
        private readonly HashSet<DataGrid> imaZvezdu = new HashSet<DataGrid>();
        private DataGridFilter filter;
        private DataGridFilter filterDetalja;
        private IzvestajDefinicija tekuci;

        // Red gornje tabele čiji su detalji prikazani i podaci donje tabele
        private DataRowView redDetalja;
        private DataTable tabelaDetalja;
        private bool detaljiIzmenljivi;

        // Sprečava ponovni ulazak u SelectionChanged dok se izbor vraća posle "Otkaži"
        private bool vracanjeIzbora;

        private static readonly Brush PozadinaIzmenljive = new SolidColorBrush(Color.FromRgb(0xFF, 0xFB, 0xEA));

        public DlgTransakcije()
        {
            InitializeComponent();

            filter = new DataGridFilter(dgIzvestaj);
            filter.Promenjeno += () =>
            {
                txtBrojRedova.Text = filter.Aktivan
                    ? "Prikazano redova: " + filter.BrojPrikazanih + " od " + filter.BrojUkupno
                    : "Ukupno redova: " + filter.BrojUkupno;
            };

            filterDetalja = new DataGridFilter(dgDetalji);
            filterDetalja.Promenjeno += () =>
            {
                txtBrojRedovaDetalja.Text = filterDetalja.Aktivan
                    ? "Prikazano redova: " + filterDetalja.BrojPrikazanih + " od " + filterDetalja.BrojUkupno
                    : "Ukupno redova: " + filterDetalja.BrojUkupno;
            };

            // Skoro preko celog ekrana (radna površina, bez trake sa zadacima)
            this.Width = SystemParameters.WorkArea.Width * 0.95;
            this.Height = SystemParameters.WorkArea.Height * 0.92;

            vracanjeIzbora = true;
            dpDan.SelectedDate = DateTime.Today;
            dpDo.SelectedDate = DateTime.Today;
            vracanjeIzbora = false;

            // Stavke menija dolaze iz registra izveštaja (Data/Izvestaji.cs)
            lstMeni.ItemsSource = Izvestaji.Svi;
        }

        private void lstMeni_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (vracanjeIzbora) return;
            IzvestajDefinicija izv = lstMeni.SelectedItem as IzvestajDefinicija;
            if (izv == null) return;

            if (!MozeNapustitiDetalje() || !MozeNapustitiStranu())
            {
                VratiIzbor(() => lstMeni.SelectedItem = tekuci);
                return;
            }
            tekuci = izv;

            if (!izv.Implementiran)
            {
                PrikaziPoruku(izv.Naslov + "\n\nIzveštaj još nije definisan.");
                return;
            }

            // Stavka sa sopstvenom stranom: strana se pravi iznova da bi podaci bili sveži
            if (izv.Strana != null)
            {
                PostaviDetalje(false);
                dgIzvestaj.ItemsSource = null;
                pnlIzvestaj.Visibility = Visibility.Collapsed;
                txtPoruka.Visibility = Visibility.Collapsed;
                ccStrana.Content = izv.Strana();
                ccStrana.Visibility = Visibility.Visible;
                return;
            }
            ccStrana.Content = null;
            ccStrana.Visibility = Visibility.Collapsed;

            bool zaPeriod = izv.UcitajZaPeriod != null;
            pnlDan.Visibility = izv.UcitajZaDan != null || zaPeriod ? Visibility.Visible : Visibility.Collapsed;
            pnlDo.Visibility = zaPeriod ? Visibility.Visible : Visibility.Collapsed;
            txtDanOznaka.Text = zaPeriod ? "Period od:" : "Datum:";
            UcitajIzvestaj();
        }

        private void dpDan_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (vracanjeIzbora || tekuci == null || (tekuci.UcitajZaDan == null && tekuci.UcitajZaPeriod == null)) return;
            DatePicker dp = (DatePicker)sender;

            if (!MozeNapustitiDetalje())
            {
                DateTime? prethodni = e.RemovedItems.Count > 0 ? (DateTime?)e.RemovedItems[0] : null;
                VratiIzbor(() => dp.SelectedDate = prethodni);
                return;
            }

            // Period mora da ima Od <= Do: pomera se drugi datum
            if (tekuci.UcitajZaPeriod != null && dpDan.SelectedDate > dpDo.SelectedDate)
            {
                vracanjeIzbora = true;
                if (dp == dpDan) dpDo.SelectedDate = dpDan.SelectedDate;
                else dpDan.SelectedDate = dpDo.SelectedDate;
                vracanjeIzbora = false;
            }
            UcitajIzvestaj();
        }

        /// <summary>
        /// Učitava gornju tabelu tekućeg izveštaja (za izabrani dan ili period, ako izveštaj to traži)
        /// </summary>
        private void UcitajIzvestaj()
        {
            try
            {
                DataTable dt;
                if (tekuci.UcitajZaDan != null)
                {
                    DateTime dan = dpDan.SelectedDate ?? DateTime.Today;
                    dt = tekuci.UcitajZaDan(dan.Date);
                    txtDatum.Text = "Dan: " + dan.ToString("dd.MM.yyyy.") +
                        "   ·   Datum izrade: " + DateTime.Now.ToString("dd.MM.yyyy. HH:mm");
                }
                else if (tekuci.UcitajZaPeriod != null)
                {
                    DateTime od = (dpDan.SelectedDate ?? DateTime.Today).Date;
                    DateTime @do = (dpDo.SelectedDate ?? od).Date;
                    dt = tekuci.UcitajZaPeriod(od, @do);
                    txtDatum.Text = "Period: " + od.ToString("dd.MM.yyyy.") +
                        (od == @do ? "" : " – " + @do.ToString("dd.MM.yyyy.")) +
                        "   ·   Datum izrade: " + DateTime.Now.ToString("dd.MM.yyyy. HH:mm");
                }
                else
                {
                    dt = tekuci.Ucitaj();
                    txtDatum.Text = "Datum izrade: " + DateTime.Now.ToString("dd.MM.yyyy. HH:mm");
                }

                txtNaslov.Text = tekuci.Naslov;
                imaZvezdu.Remove(dgIzvestaj);
                PostaviDetalje(tekuci.Detalji != null);
                filter.Povezi(dt);
                dgIzvestaj.ItemsSource = dt.DefaultView;
                pnlIzvestaj.Visibility = Visibility.Visible;
                txtPoruka.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                PrikaziPoruku("Greška pri učitavanju izveštaja:\n" + ex.Message);
            }
        }

        /// <summary>
        /// Prikazuje ili skriva donju tabelu; kad je prikazana, deli visinu sa gornjom
        /// </summary>
        private void PostaviDetalje(bool prikazi)
        {
            rowDetalji.Height = prikazi ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
            rowDetalji.MinHeight = prikazi ? 120 : 0;
            splDetalji.Visibility = prikazi ? Visibility.Visible : Visibility.Collapsed;
            btnPdf.Visibility = prikazi ? Visibility.Visible : Visibility.Collapsed;
            btnPdf.IsEnabled = false;
            pnlDetalji.Visibility = prikazi ? Visibility.Visible : Visibility.Collapsed;
            OcistiDetalje(tekuci?.Detalji != null ? "Kliknite red u gornjoj tabeli za prikaz detalja." : "");
        }

        private void OcistiDetalje(string poruka)
        {
            redDetalja = null;
            tabelaDetalja = null;
            detaljiIzmenljivi = false;
            dgDetalji.ItemsSource = null;
            dgDetalji.IsReadOnly = true;
            txtNaslovDetalja.Text = "Detalji";
            txtNapomenaDetalja.Visibility = Visibility.Collapsed;
            btnSacuvajDetalje.Visibility = Visibility.Collapsed;
            btnSacuvajDetalje.IsEnabled = false;
            txtBrojRedovaDetalja.Text = "";
            txtPorukaDetalja.Text = poruka;
            txtPorukaDetalja.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Klik na red gornje tabele učitava detalje tog reda u donju tabelu
        /// </summary>
        private void dgIzvestaj_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (vracanjeIzbora || tekuci?.Detalji == null) return;

            DataRowView red = dgIzvestaj.SelectedItem as DataRowView;
            if (red == redDetalja) return;

            if (!MozeNapustitiDetalje())
            {
                DataRowView prethodni = redDetalja;
                VratiIzbor(() => dgIzvestaj.SelectedItem = prethodni);
                return;
            }

            btnPdf.IsEnabled = red != null;
            btnPdf.ToolTip = red != null ? "PDF izveštaj za " + OpisReda(red) : "Izaberite red u gornjoj tabeli";
            if (red == null)
            {
                OcistiDetalje("Kliknite red u gornjoj tabeli za prikaz detalja.");
                return;
            }
            UcitajDetalje(red);
        }

        private void UcitajDetalje(DataRowView red)
        {
            try
            {
                DataTable dt = tekuci.Detalji(red);
                redDetalja = red;
                tabelaDetalja = dt;
                txtNaslovDetalja.Text = tekuci.NaslovDetalja != null ? tekuci.NaslovDetalja(red) : "Detalji";

                // Izmena je dozvoljena ako izveštaj ima izmenljive kolone i red nije zaključan
                string zabrana = tekuci.ZabranaIzmene?.Invoke(red);
                bool imaIzmenu = tekuci.IzmenljiveKolone != null && tekuci.SnimiDetalje != null;
                detaljiIzmenljivi = imaIzmenu && zabrana == null && dt.Rows.Count > 0;

                // DataTable.Load izračunate kolone (npr. IFNULL(...)) označava samo za čitanje
                if (detaljiIzmenljivi)
                    foreach (string ime in tekuci.IzmenljiveKolone)
                        if (dt.Columns.Contains(ime))
                        {
                            dt.Columns[ime].ReadOnly = false;
                            dt.Columns[ime].MaxLength = -1;
                        }

                if (imaIzmenu)
                {
                    txtNapomenaDetalja.Text = detaljiIzmenljivi
                        ? "Može se menjati: " + string.Join(", ", tekuci.IzmenljiveKolone) +
                          " (polja označena svetložutom bojom)."
                        : "🔒 " + (zabrana ?? "Nema stavki za izmenu.");
                    txtNapomenaDetalja.Visibility = Visibility.Visible;
                }
                else txtNapomenaDetalja.Visibility = Visibility.Collapsed;

                btnSacuvajDetalje.Visibility = detaljiIzmenljivi ? Visibility.Visible : Visibility.Collapsed;
                btnSacuvajDetalje.IsEnabled = false;
                dgDetalji.IsReadOnly = !detaljiIzmenljivi;

                imaZvezdu.Remove(dgDetalji);
                filterDetalja.Povezi(dt);
                dt.RowChanged += (s, e) => OsveziDugmeSacuvaj();
                dgDetalji.ItemsSource = dt.DefaultView;
                txtPorukaDetalja.Text = dt.Rows.Count == 0 ? "Nema podataka za izabrani red." : "";
                txtPorukaDetalja.Visibility = dt.Rows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                OcistiDetalje("Greška pri učitavanju detalja:\n" + ex.Message);
            }
        }

        private bool ImaNesacuvanihIzmena()
        {
            return detaljiIzmenljivi && tabelaDetalja != null && tabelaDetalja.GetChanges() != null;
        }

        private void OsveziDugmeSacuvaj()
        {
            btnSacuvajDetalje.IsEnabled = ImaNesacuvanihIzmena();
        }

        private void dgDetalji_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            // Izmena se upisuje u DataRow tek posle ovog događaja
            Dispatcher.BeginInvoke(new Action(OsveziDugmeSacuvaj));
        }

        private void btnSacuvajDetalje_Click(object sender, RoutedEventArgs e)
        {
            SnimiDetalje();
        }

        /// <summary>
        /// Upisuje izmene donje tabele u bazu i ponovo učitava detalje iz baze
        /// </summary>
        private bool SnimiDetalje()
        {
            dgDetalji.CommitEdit(DataGridEditingUnit.Row, true);
            if (!ImaNesacuvanihIzmena()) return true;

            try
            {
                int izmenjeno = tabelaDetalja.Rows.Cast<DataRow>().Count(r => r.RowState == DataRowState.Modified);
                tekuci.SnimiDetalje(redDetalja, tabelaDetalja);
                UcitajDetalje(redDetalja);
                txtBrojRedovaDetalja.Text = "Sačuvano izmenjenih redova: " + izmenjeno;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Izmene nisu sačuvane:\n" + ex.Message, "Greška",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        /// <summary>
        /// Pre promene izveštaja, dana ili reda: ako ima nesačuvanih izmena, pita da li da ih sačuva.
        /// Vraća false ako korisnik odustane (ili snimanje ne uspe).
        /// </summary>
        private bool MozeNapustitiDetalje()
        {
            dgDetalji.CommitEdit(DataGridEditingUnit.Row, true);
            if (!ImaNesacuvanihIzmena()) return true;

            MessageBoxResult odgovor = MessageBox.Show(this,
                "Postoje nesačuvane izmene u donjoj tabeli.\n\nDa li želite da ih sačuvate?",
                "Nesačuvane izmene", MessageBoxButton.YesNoCancel, MessageBoxImage.Warning);

            if (odgovor == MessageBoxResult.Yes) return SnimiDetalje();
            if (odgovor == MessageBoxResult.No)
            {
                tabelaDetalja.RejectChanges();
                return true;
            }
            return false;
        }

        private void VratiIzbor(Action vrati)
        {
            // Izbor se vraća posle završetka tekuće promene izbora
            Dispatcher.BeginInvoke(new Action(() =>
            {
                vracanjeIzbora = true;
                try { vrati(); }
                finally { vracanjeIzbora = false; }
            }));
        }

        /// <summary>
        /// Strana stavke menija (npr. Popis) sama pita za svoje nesačuvane izmene
        /// </summary>
        private bool MozeNapustitiStranu()
        {
            return !(ccStrana.Content is IStranaSaIzmenama strana) || strana.MozeNapustiti();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!MozeNapustitiDetalje() || !MozeNapustitiStranu()) e.Cancel = true;
        }

        private string OpisReda(DataRowView red)
        {
            return tekuci?.OpisReda != null ? tekuci.OpisReda(red) : "";
        }

        /// <summary>
        /// PDF izveštaj za izabrani red: zbir iz gornje tabele i svi detalji (bez filtera donje tabele).
        /// Otvara se u PDF pregledaču, odakle se po potrebi štampa.
        /// </summary>
        private void btnPdf_Click(object sender, RoutedEventArgs e)
        {
            DataRowView red = dgIzvestaj.SelectedItem as DataRowView;
            if (tekuci?.Detalji == null || red == null) return;

            // PDF se pravi iz baze, pa nesačuvane izmene prvo moraju da se reše
            if (!MozeNapustitiDetalje()) return;

            Cursor = System.Windows.Input.Cursors.Wait;
            try
            {
                string opis = OpisReda(red);
                string naslovDetalja = tekuci.NaslovDetalja != null ? tekuci.NaslovDetalja(red) : "Detalji";
                string imeFajla = tekuci.Naslov + " " + opis;
                foreach (char c in System.IO.Path.GetInvalidFileNameChars())
                    imeFajla = imeFajla.Replace(c, '_');
                imeFajla = imeFajla.Replace(' ', '_').Replace("(", "").Replace(")", "").Replace(",", "");

                IzvestajPdf.NapraviIPrikazi(tekuci.Naslov, opis, red, naslovDetalja, tekuci.Detalji(red), imeFajla);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Greška pri izradi PDF izveštaja:\n" + ex.Message, "PDF izveštaj",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Cursor = null;
            }
        }

        private void PrikaziPoruku(string poruka)
        {
            ccStrana.Content = null;
            ccStrana.Visibility = Visibility.Collapsed;
            dgIzvestaj.ItemsSource = null;
            pnlDan.Visibility = Visibility.Collapsed;
            PostaviDetalje(false);
            pnlIzvestaj.Visibility = Visibility.Collapsed;
            txtPoruka.Text = poruka;
            txtPoruka.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Brojevi poravnati desno, decimalni sa dve decimale; poslednja kolona popunjava širinu.
        /// U donjoj tabeli se mogu menjati samo kolone iz IzmenljiveKolone (kad je izmena dozvoljena).
        /// </summary>
        private void dgIzvestaj_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            DataGridTextColumn kolona = e.Column as DataGridTextColumn;
            // Pomoćne kolone filtera se ne prikazuju (DataGridFilter ih otkazuje)
            if (kolona == null || e.PropertyName.StartsWith("__f_")) return;

            bool izmenljiva = sender == dgDetalji && detaljiIzmenljivi &&
                tekuci.IzmenljiveKolone.Contains(e.PropertyName);
            kolona.IsReadOnly = !izmenljiva;

            Type tip = e.PropertyType;
            bool decimalni = tip == typeof(double) || tip == typeof(decimal) || tip == typeof(float);
            bool ceo = tip == typeof(long) || tip == typeof(int) || tip == typeof(short);

            if (decimalni && kolona.Binding is System.Windows.Data.Binding b)
                b.StringFormat = "N2";

            if (tip == typeof(DateTime) && kolona.Binding is System.Windows.Data.Binding bd)
                bd.StringFormat = "dd.MM.yyyy.";

            if (decimalni || ceo)
            {
                Style desno = new Style(typeof(TextBlock));
                desno.Setters.Add(new Setter(TextBlock.TextAlignmentProperty, TextAlignment.Right));
                desno.Setters.Add(new Setter(TextBlock.PaddingProperty, new Thickness(0, 0, 8, 0)));
                kolona.ElementStyle = desno;

                // Brojčane kolone dele preostalu širinu, ali nisu uže od 120
                kolona.Width = new DataGridLength(1, DataGridLengthUnitType.Star);
                kolona.MinWidth = 120;
            }
            else if (izmenljiva)
            {
                // Izmenljiva tekstualna kolona je dovoljno široka za unos
                kolona.Width = new DataGridLength(1.5, DataGridLengthUnitType.Star);
                kolona.MinWidth = 220;
            }
            else if (tip != typeof(DateTime) && imaZvezdu.Add((DataGrid)sender))
            {
                // Prva tekstualna kolona (npr. naziv) zauzima preostalu širinu
                kolona.Width = new DataGridLength(1, DataGridLengthUnitType.Star);
            }

            if (izmenljiva)
            {
                Style celija = new Style(typeof(DataGridCell));
                celija.Setters.Add(new Setter(Control.BackgroundProperty, PozadinaIzmenljive));
                celija.Setters.Add(new Setter(Control.ForegroundProperty, Brushes.Black));
                kolona.CellStyle = celija;
            }

            Style padding = new Style(typeof(TextBlock), kolona.ElementStyle);
            padding.Setters.Add(new Setter(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center));
            if (!(decimalni || ceo))
                padding.Setters.Add(new Setter(TextBlock.PaddingProperty, new Thickness(8, 0, 0, 0)));
            kolona.ElementStyle = padding;
        }

        private void btnZatvori_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
