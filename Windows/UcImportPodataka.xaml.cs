using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace WpfAmsterdam
{
    public partial class UcImportPodataka : UserControl
    {
        private readonly string[] fajlovi = new string[3];
        private readonly TextBox[] polja;
        private readonly ZamenaSifarnika zamena = new ZamenaSifarnika();
        private bool blokirano;

        public UcImportPodataka()
        {
            InitializeComponent();
            polja = new[] { txtKategorije, txtPodkategorije, txtArtikli };
            ProveriBlokadu();
        }

        private void ProveriBlokadu()
        {
            string razlog;
            try
            {
                razlog = zamena.RazlogBlokade();
            }
            catch (Exception ex)
            {
                razlog = "Nije moguće proveriti stanje baze: " + ex.Message +
                         "\n\nPokušajte ponovo; ako se greška ponavlja, proverite da li je baza dostupna.";
            }

            blokirano = razlog != null;
            pnlBlokada.Visibility = blokirano ? Visibility.Visible : Visibility.Collapsed;
            txtBlokada.Text = razlog ?? "";
            btnKategorije.IsEnabled = btnPodkategorije.IsEnabled = btnArtikli.IsEnabled = !blokirano;
            OsveziStanje();
        }

        private void btnIzaberi_Click(object sender, RoutedEventArgs e)
        {
            int i = int.Parse((string)((Button)sender).Tag);
            var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "Excel (*.xlsx)|*.xlsx" };
            if (dlg.ShowDialog() != true) return;

            fajlovi[i] = dlg.FileName;
            polja[i].Text = dlg.FileName;
            polja[i].Foreground = System.Windows.Media.Brushes.Black;
            pnlGreske.Visibility = Visibility.Collapsed;
            OsveziStanje();
        }

        private void OsveziStanje()
        {
            int izabrano = Array.FindAll(fajlovi, f => f != null).Length;
            btnUploaduj.IsEnabled = !blokirano && izabrano == 3;
            if (blokirano)
                txtStatus.Text = "Import trenutno nije moguć - pogledajte objašnjenje iznad.";
            else
                txtStatus.Text = izabrano == 3
                    ? "Svi fajlovi su izabrani. Kliknite Uploaduj - prvo će se proveriti ispravnost sva tri fajla."
                    : "Izabrano " + izabrano + " od 3 fajla. Izaberite sva tri fajla da biste omogućili Uploaduj.";
        }

        private void btnUploaduj_Click(object sender, RoutedEventArgs e)
        {
            // Fajlovi moraju biti različiti
            if (fajlovi[0] == fajlovi[1] || fajlovi[0] == fajlovi[2] || fajlovi[1] == fajlovi[2])
            {
                PrikaziGreske("Isti fajl je izabran za više tabela.", new[]
                {
                    "Za Kategorije, Podkategorije i Artikle treba izabrati tri različita fajla - " +
                    "svaki napravljen tasterom \"Export to Excel\" na odgovarajućoj stranici."
                });
                return;
            }

            ZamenaSifarnika.Rezultat rez;
            try
            {
                rez = zamena.Proveri(fajlovi[0], fajlovi[1], fajlovi[2]);
            }
            catch (IOException)
            {
                PrikaziGreske("Neki od fajlova nije moguće otvoriti.", new[]
                {
                    "Najčešći razlog je da je fajl otvoren u Excelu. Zatvorite fajlove u Excelu i ponovo kliknite Uploaduj.",
                    "Ako fajlovi nisu otvoreni, proverite da li još postoje na izabranoj lokaciji."
                });
                return;
            }
            catch (Exception ex)
            {
                PrikaziGreske("Fajlove nije moguće pročitati.", new[]
                {
                    "Greška: " + ex.Message,
                    "Proverite da li su izabrani .xlsx fajlovi napravljeni tasterom \"Export to Excel\" i da nisu oštećeni."
                });
                return;
            }

            if (rez.Greske.Count > 0)
            {
                PrikaziGreske("Import nije izvršen - baza nije menjana. Pronađeno grešaka: " + rez.Greske.Count +
                              ". Ispravite ih u fajlovima, sačuvajte fajlove i ponovo kliknite Uploaduj.", rez.Greske);
                return;
            }

            pnlGreske.Visibility = Visibility.Collapsed;
            var potvrda = System.Windows.Forms.MessageBox.Show(
                "Sva tri fajla su ispravna.\n\n" +
                "PAŽNJA: svi dosadašnji podaci za kategorije, podkategorije i artikle biće OBRISANI " +
                "i zamenjeni podacima iz fajlova:\n" +
                "   Kategorija: " + rez.Kategorije.Count + "\n" +
                "   Podkategorija: " + rez.Podkategorije.Count + "\n" +
                "   Artikala: " + rez.Artikli.Count + "\n\n" +
                "Biće obrisani i prilozi uz artikle i spisak artikala za zaposlene, a EnergyStar uparivanja " +
                "moraće ponovo da se urade.\n\n" +
                "Pre zamene se automatski pravi rezervna kopija baze.\n\nDa li ste sigurni da želite da nastavite?",
                "Import podataka - potvrda", System.Windows.Forms.MessageBoxButtons.YesNo,
                System.Windows.Forms.MessageBoxIcon.Warning, System.Windows.Forms.MessageBoxDefaultButton.Button2);
            if (potvrda != System.Windows.Forms.DialogResult.Yes)
            {
                txtStatus.Text = "Import je otkazan - baza nije menjana.";
                return;
            }

            try
            {
                string backup = zamena.Zameni(rez);
                pnlGreske.Visibility = Visibility.Collapsed;
                txtStatus.Text = "Import je uspešno završen.";
                System.Windows.Forms.MessageBox.Show(
                    "Import je uspešno završen.\n\n" +
                    "Kategorija: " + rez.Kategorije.Count + "\n" +
                    "Podkategorija: " + rez.Podkategorije.Count + "\n" +
                    "Artikala: " + rez.Artikli.Count + "\n\n" +
                    "Rezervna kopija prethodnog stanja baze:\n" + backup,
                    "Import podataka", System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                // Stanje baze se promenilo u međuvremenu (npr. otvoren sto)
                PrikaziGreske("Import nije izvršen - baza nije menjana.", new[] { ex.Message });
                ProveriBlokadu();
            }
            catch (Exception ex)
            {
                PrikaziGreske("Import nije izvršen - baza nije menjana.", new[]
                {
                    "Greška pri upisu u bazu: " + ex.Message,
                    "Sve izmene su poništene i podaci su ostali kakvi su bili. Pokušajte ponovo; " +
                    "ako se greška ponavlja, zatvorite i ponovo pokrenite aplikaciju."
                });
            }
        }

        private void PrikaziGreske(string naslov, System.Collections.Generic.IEnumerable<string> greske)
        {
            txtGreskeNaslov.Text = naslov;
            lstGreske.ItemsSource = greske;
            pnlGreske.Visibility = Visibility.Visible;
            txtStatus.Text = "Import nije izvršen.";
        }
    }
}
