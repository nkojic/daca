using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace WpfAmsterdam
{
    /// <summary>
    /// Stavka levog menija u prozoru Šifarnik.
    /// Naziv - tekst u meniju, Kreiraj - pravi sadržaj desnog dela
    /// </summary>
    public class SifarnikStavka
    {
        public string Naziv { get; set; }
        public Func<UserControl> Kreiraj { get; set; }
    }

    public partial class DlgSifarnik : Window
    {
        private bool vracanjeSelekcije;

        public DlgSifarnik()
        {
            InitializeComponent();

            // Skoro preko celog ekrana (radna površina, bez trake sa zadacima)
            this.Width = SystemParameters.WorkArea.Width * 0.95;
            this.Height = SystemParameters.WorkArea.Height * 0.92;

            lstMeni.ItemsSource = Stavke();
        }

        /// <summary>
        /// Stavke menija - nova stavka se dodaje kao novi element liste
        /// </summary>
        private static List<SifarnikStavka> Stavke()
        {
            // Definicije tabela su u Data/SifarnikTabele.cs
            return new List<SifarnikStavka>
            {
                new SifarnikStavka { Naziv = "Kategorije", Kreiraj = () => SifarnikTabele.Kategorije.NapraviEditor() },
                new SifarnikStavka { Naziv = "Podkategorije", Kreiraj = () => SifarnikTabele.Podkategorije.NapraviEditor() },
                new SifarnikStavka { Naziv = "Artikli", Kreiraj = () => SifarnikTabele.Artikli.NapraviEditor() },
                new SifarnikStavka { Naziv = "Konobari", Kreiraj = () => SifarnikTabele.Konobari.NapraviEditor() },
                new SifarnikStavka { Naziv = "EnergyStar", Kreiraj = () => new UcEnergyStar() },
                new SifarnikStavka { Naziv = "Import podataka", Kreiraj = () => new UcImportPodataka() },
            };
        }

        private void lstMeni_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (vracanjeSelekcije) return;

            if (!MozeNapustiti())
            {
                // Vrati selekciju na prethodnu stavku
                vracanjeSelekcije = true;
                lstMeni.SelectedItem = e.RemovedItems.Count > 0 ? e.RemovedItems[0] : null;
                vracanjeSelekcije = false;
                return;
            }

            SifarnikStavka stavka = lstMeni.SelectedItem as SifarnikStavka;
            if (stavka == null) return;

            try
            {
                ccSadrzaj.Content = stavka.Kreiraj();
                txtPoruka.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                ccSadrzaj.Content = null;
                txtPoruka.Text = "Greška pri otvaranju: " + ex.Message;
                txtPoruka.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// Ako trenutni editor ima nesačuvane izmene, pita korisnika da li da ih odbaci
        /// </summary>
        private bool MozeNapustiti()
        {
            UcCrudEditor editor = ccSadrzaj.Content as UcCrudEditor;
            if (editor == null || !editor.ImaNesacuvanihIzmena()) return true;

            var rezultat = System.Windows.Forms.MessageBox.Show(
                "Postoje nesačuvane izmene. Da li želite da ih odbacite?",
                "Nesačuvane izmene", System.Windows.Forms.MessageBoxButtons.YesNo,
                System.Windows.Forms.MessageBoxIcon.Warning);
            return rezultat == System.Windows.Forms.DialogResult.Yes;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!MozeNapustiti()) e.Cancel = true;
        }

        private void btnZatvori_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
