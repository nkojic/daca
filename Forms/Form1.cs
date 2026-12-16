using Microsoft.Data.Sqlite;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WpfAmsterdam
{
    public partial class Form1 : Form
    {
        private string Direktorijum = System.IO.Directory.GetParent(System.IO.Directory.GetCurrentDirectory()).ToString() + "\\Data\\";
        private static int margina = 10;
        public static PrintDocument prn;
        //public static string strPrinterName = "BIXOLON SRP-350plusII";
        //private string strPrinterNameDatecs = "Datecs EP-1000";
        public static string strPrinterName = "Microsoft Print to PDF";    //"Adobe PDF";
        //private string strPrinterNameCanon = "Canon iP4800 series";
        //private string strPrinterNameBixolon = "Datecs EP-10001";
        private Window2 _win2;
        public static bool daliPaint = true;
        private DsKonStoloviStavke dsPrebacivanje;
        private KonobStoloviStavkeTableAdapter daPrebacivanje;
        public static int TrenutniIdArt = 0;
        public static int IdArt = 0;
        public static string ImeArt = string.Empty;
        private double deo = 1;
        public static double sumica = 0;
        public static double kom = 0;
        public static string tip = string.Empty;
        public static double cenaArt = 0;
        public static string TipPlacanja = string.Empty;
        public static bool daliBelo = true;
        public static string Potpisao = string.Empty;
        public static string koment = string.Empty;
        public static double popust = 0;
        private string TextToBePrinted = string.Empty;
        private DataTable tblKonStStavke = null;
        public static StringBuilder sb = null;
        public static StringBuilder sbPredracun = null;
        public static double konacno = 0;
        public static bool daliNapravljenRacun = false;
        private DataTable tblIme;
        private DataTable tblPotpis;
        private DataTable tblArtikliKojiImajuPrilog;
        private DataTable tblArtikliPrilog;
        public static Invoice invoice;
        public static int idzaglavlje;
        public static string[] parts;
        public static System.Drawing.Image slika;

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            if (daliPaint)
            {
                daliPaint = false;
                Label1.Text = Window2.BrojStola + "  " + Window2.KonobarIme;
                daliNapravljenRacun = Convert.ToBoolean(Window2.tblOtvoreniStolovi.Select("BrojStola = '" + Window2.BrojStola + "'")[0]["daliRacun"]);
                popust = Convert.ToDouble(Window2.tblOtvoreniStolovi.Select("BrojStola = '" + Window2.BrojStola + "'")[0]["popust"]);
                dsPrebacivanje.KonobStoloviStavke.Clear();
                daPrebacivanje.Fill(dsPrebacivanje.KonobStoloviStavke, Window2.BrojStola, Window2.KonobarId);
                DataView dw1 = dsPrebacivanje.KonobStoloviStavke.DefaultView;
                tblKonStStavke = dsPrebacivanje.KonobStoloviStavke.Copy();
                DataView dw2 = tblKonStStavke.DefaultView;
                dw1.RowFilter = "Odneto = False";
                dw2.RowFilter = "Odneto = True";
                DataGridView1.DataSource = dw1;
                DataGridView2.DataSource = dw2;
                sumica = 0;
                foreach (DataRow rdd in dsPrebacivanje.KonobStoloviStavke.Rows)
                {
                    sumica += Convert.ToDouble(rdd["Ukupno"]);
                }
                lblSuma.Text = sumica.ToString("0,0.00", CultureInfo.InvariantCulture);
                if (daliNapravljenRacun)
                {
                    DaliNapravljenRacunVisible(false);
                }
                else
                {
                    DaliNapravljenRacunVisible(true);
                    PraznjenjeKontrola();
                }
            }
        }

        public Form1(Window2 win2)
        {
            InitializeComponent();
            // ensure adapters are instantiated
            this.ArtikliTableAdapter = new ArtikliTableAdapter();
            this.Kategorija1TableAdapter = new Kategorija1TableAdapter();
            this.KategorijaTableAdapter = new KategorijaTableAdapter();

            //ThemeManager.ApplyWinFormsTheme(this);

            //// Kategorije levo - šire i tematske boje
            //KategorijaDataGridView.DefaultCellStyle.BackColor = ThemeManager.WfAccent;
            //KategorijaDataGridView.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
            //KategorijaDataGridView.DefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            //KategorijaDataGridView.DefaultCellStyle.SelectionBackColor = ThemeManager.WfHeader;
            //KategorijaDataGridView.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            //KategorijaDataGridView.RowTemplate.DefaultCellStyle.BackColor = ThemeManager.WfAccent;
            //KategorijaDataGridView.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
            //KategorijaDataGridView.AlternatingRowsDefaultCellStyle.BackColor = ThemeManager.WfAccent;
            //KategorijaDataGridView.AlternatingRowsDefaultCellStyle.ForeColor = System.Drawing.Color.White;

            //// Zatvori sto, Račun - beo tekst na tematskoj boji
            //btnZatvoriSto.BackColor = ThemeManager.WfButtonNe;
            //btnZatvoriSto.ForeColor = System.Drawing.Color.White;
            //btnZatvoriSto.FlatStyle = FlatStyle.Flat;
            //btnZatvoriSto.FlatAppearance.BorderSize = 0;
            //btnZatvoriSto.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            //btnRacun.BackColor = ThemeManager.WfButtonDa;
            //btnRacun.ForeColor = System.Drawing.Color.White;
            //btnRacun.FlatStyle = FlatStyle.Flat;
            //btnRacun.FlatAppearance.BorderSize = 0;
            //btnRacun.Font = new Font("Segoe UI", 13, FontStyle.Bold);

            //// Komada, deo porcije, cena - beo tekst
            //lblKomada.BackColor = ThemeManager.WfHeader;
            //lblKomada.ForeColor = System.Drawing.Color.White;
            //lblKomada.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            //lblCena.BackColor = ThemeManager.WfHeader;
            //lblCena.ForeColor = System.Drawing.Color.White;
            //lblCena.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            _win2 = win2;
            strPrinterName = ConfigurationManager.AppSettings["strPrinterName"];
            margina = Convert.ToInt32(ConfigurationManager.AppSettings["margina"]);

            //switch (Environment.MachineName)
            //{
            //    case "DESKTOP1":
            //        strPrinterName = "Datecs EP-700";
            //        break;
            //    case "DACA-PC":
            //        strPrinterName = strPrinterNameCanon;
            //        break;
            //    case "DESKTOP-HP":
            //        strPrinterName = strPrinterNameCanon;
            //        break;
            //    default:
            //        //strPrinterName = strPrinterNameDatecs;
            //        //fiskalFilename = fiskalFilenameUser;
            //        //margina = 3;
            //        break;
            //}

            prn = new PrintDocument();
            prn.PrinterSettings.PrinterName = strPrinterName;
            prn.PrinterSettings.Copies = 1;

            dsPrebacivanje = new DsKonStoloviStavke();
            daPrebacivanje = new KonobStoloviStavkeTableAdapter();
            daPrebacivanje.ConnectionString = Window2.konekcija;
            DataGridView1.AutoGenerateColumns = false;
            DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DataGridView2.AutoGenerateColumns = false;
            DataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.ArtikliTableAdapter.ConnectionString = Window2.konekcija;
            this.ArtikliTableAdapter.Fill(this.DsArtikli.Artikli);
            this.Kategorija1TableAdapter.ConnectionString = Window2.konekcija;
            this.Kategorija1TableAdapter.Fill(this.DsArtikli.Kategorija1);
            this.KategorijaTableAdapter.ConnectionString = Window2.konekcija;
            this.KategorijaTableAdapter.Fill(this.DsArtikli.Kategorija);
            Label1.Text = Window2.BrojStola + "  " + Window2.KonobarIme;

            // Sakrij stari DataGridView za kategorije
            KategorijaDataGridView.Visible = true;

            // Generiši tastere za kategorije
            foreach (DataRow red in DsArtikli.Kategorija.Rows)
            {
                Button btn = new Button();
                btn.Name = red["IdKat"].ToString();
                btn.Text = red["Kategorija"].ToString();
                btn.Width = 126;
                btn.Height = 55;
                btn.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                btn.BackColor = ThemeManager.WfAccent;
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Margin = new Padding(2);
                btn.Cursor = Cursors.Hand;
                ThemeManager.RoundControl(btn, 16);
                btn.Click += KategorijaBtn_Click;
                //flPanelKategorije.Controls.Add(btn);
            }

            tblIme = DatabaseHelper.ReaderTabela(Window2.konekcija, "SELECT * FROM Ime WHERE (IdPotpis <> 24) AND (aktivan = 1)");
            tblPotpis = DatabaseHelper.ReaderTabela(Window2.konekcija, "SELECT * FROM tblPotpis WHERE IdPotpis BETWEEN 1 AND 20");
            tblArtikliKojiImajuPrilog = DatabaseHelper.ReaderTabela(Window2.konekcija, "SELECT IdArtikal FROM ArtikliKojiImajuPrilog");
            tblArtikliPrilog = DatabaseHelper.ReaderTabela(Window2.konekcija, "SELECT IdArtikal, Naziv FROM ArtikliPrilog");

            dsPrebacivanje.KonobStoloviStavke.Columns["Odneto"].DefaultValue = false;
        }

        private void KategorijaBtn_Click(object sender, EventArgs e)
        {
            int idkat = Convert.ToInt32(((Button)sender).Name);
            DataRow[] redovi = DsArtikli.Kategorija1.Select("IdKat = " + idkat);
            KategorijaDataGridView_PopuniPodkategorije(idkat, redovi);
        }

        private void KategorijaDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int idkat = Convert.ToInt32(((DataRowView)KategorijaBindingSource.Current).Row["IdKat"]);
            DataRow[] redovi = DsArtikli.Kategorija1.Select("IdKat = " + idkat);
            KategorijaDataGridView_PopuniPodkategorije(idkat, redovi);
        }

        private void KategorijaDataGridView_PopuniPodkategorije(int idkat, DataRow[] redovi)
        {
            flPanel1.Controls.Clear();
            foreach (DataRow red in redovi)
            {
                Button btn = Dugme(red["PodKat"].ToString(), red["IdKat1"].ToString());
                btn.Click += Button_Click;
                flPanel1.Controls.Add(btn);
            }
            flPanel2.Controls.Clear();
            PraznjenjeKontrola();
        }

        private Button Dugme(string capt, string ime)
        {
            Button dgm = new Button();
            dgm.Name = ime;
            dgm.Text = capt;
            dgm.Width = 100;
            dgm.Height = 80;
            dgm.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgm.BackColor = ThemeManager.WfAccent;
            dgm.ForeColor = Color.White;
            dgm.FlatStyle = FlatStyle.Flat;
            dgm.FlatAppearance.BorderSize = 0;
            dgm.Margin = new Padding(3);
            dgm.Cursor = Cursors.Hand;
            ThemeManager.RoundControl(dgm, 16);
            return dgm;
        }

        private Button DugmeArtikli(string capt, string ime)
        {
            Button dgm = new Button();
            dgm.Name = ime;
            dgm.Text = capt;
            dgm.Width = 110;
            dgm.Height = 75;
            dgm.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgm.BackColor = ThemeManager.WfButtonBg;
            dgm.ForeColor = ThemeManager.WfTextColor;
            dgm.FlatStyle = FlatStyle.Flat;
            dgm.FlatAppearance.BorderColor = ThemeManager.WfAccent;
            dgm.FlatAppearance.BorderSize = 2;
            dgm.Margin = new Padding(3);
            dgm.Cursor = Cursors.Hand;
            ThemeManager.RoundControl(dgm, 16);
            return dgm;
        }

        private void Button_Click(object sender, EventArgs e)
        {
            flPanel2.Controls.Clear();
            int idkat1 = Convert.ToInt32(((Button)sender).Name);
            DataRow[] redovi = DsArtikli.Artikli.Select("IdKat1 = " + idkat1);

            // Ne nude se artikli kojih nema na stanju, ni normativi kojima nedostaje neki sastojak
            // (stanje se računa pri svakom otvaranju podkategorije, sa otvorenim stolovima i ovim unosom)
            HashSet<long> ponuda = StanjeArtikala.ZaPonudu(redovi.Select(r => Convert.ToInt64(r["IdArtikal"])), NaCekanju());

            foreach (DataRow red in redovi)
            {
                if (!ponuda.Contains(Convert.ToInt64(red["IdArtikal"])))
                    continue;
                Button btn = DugmeArtikli(red["Naziv"].ToString(), red["IdArtikal"].ToString());
                btn.Click += ButtonArtikli_Click;
                flPanel2.Controls.Add(btn);
            }
            lblKomada.Text = "0";
            kom = 0;
        }

        private void ButtonArtikli_Click(object sender, EventArgs e)
        {
            IdArt = Convert.ToInt32(((Button)sender).Name);
            if (IdArt != TrenutniIdArt)
            {
                TrenutniIdArt = IdArt;
                kom = 0;
                DataRow red = DsArtikli.Artikli.Select("IdArtikal = " + IdArt.ToString())[0];
                lblJM.Text = red["ProdajnaJedMere"].ToString();
                deo = 1;
                lblDeo.Text = "1";
                cenaArt = Convert.ToDouble(red["Price"]);
                tip = red["Tip"].ToString();
                ImeArt = red["NazivKasa"].ToString();
                this.Label2.Text = ImeArt;
                lblCena.Text = cenaArt.ToString();
            }
            kom = kom + 1;
            lblKomada.Text = kom.ToString();
            lblUkupno.Text = (deo * kom * cenaArt).ToString();
        }

        private void PraznjenjeKontrola()
        {
            Label2.Text = "";
            lblKomada.Text = "";
            kom = 0;
            lblJM.Text = "";
            deo = 1;
            lblDeo.Text = "1";
            cenaArt = 0;
            tip = string.Empty;
            TrenutniIdArt = 0;
            IdArt = 0;
            ImeArt = string.Empty;
            lblCena.Text = "";
            lblUkupno.Text = "";
            rtb1.Text = "";
        }

        private void btnKomada_Click(object sender, EventArgs e)
        {
            DlgKalk frm = new DlgKalk(false);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                lblKomada.Text = kom.ToString();
                lblUkupno.Text = (deo * kom * cenaArt).ToString();
            }
        }

        private void btnCena_Click(object sender, EventArgs e)
        {
            DlgKalk frm = new DlgKalk(true);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                lblCena.Text = cenaArt.ToString();
                lblUkupno.Text = (deo * kom * cenaArt).ToString();
            }
        }

        private void btnDeo_Click(object sender, EventArgs e)
        {
            if (deo == 1)
            {
                deo = 0.7;
            }
            else
            {
                deo = 1;
            }
            lblDeo.Text = deo.ToString();
            lblUkupno.Text = (deo * kom * cenaArt).ToString();
        }

        /// <summary>
        /// Stavke unete za ovaj sto koje još nisu upisane u bazu (IdArtikal -> Komada x DeoPorcije).
        /// Upisane stavke otvorenih stolova stanje već oduzima iz KonobStoloviStavke.
        /// </summary>
        private Dictionary<long, double> NaCekanju()
        {
            var rezultat = new Dictionary<long, double>();
            foreach (DataRow r in dsPrebacivanje.KonobStoloviStavke.Rows)
            {
                if (r.RowState != DataRowState.Added) continue;
                long id = Convert.ToInt64(r["IdArtikal"]);
                double kol = Convert.ToDouble(r["Komada"]) * (r["DeoPorcije"] == DBNull.Value ? 1 : Convert.ToDouble(r["DeoPorcije"]));
                rezultat[id] = (rezultat.TryGetValue(id, out double k) ? k : 0) + kol;
            }
            return rezultat;
        }

        private void btnUpisi_Click(object sender, EventArgs e)
        {
            if (IdArt != 0)
            {
                // Poručuje se samo ako ima dovoljno na stanju (za normativ: dovoljno svih sastojaka)
                double trazeno = kom * deo;
                double dostupno = StanjeArtikala.Dostupno(new long[] { IdArt }, NaCekanju())[IdArt];
                if (trazeno > dostupno + 1e-9)
                {
                    MessageBox.Show("Nema dovoljno na stanju za: " + ImeArt + "\n\nTraženo: " +
                        trazeno.ToString("0.##") + ", može najviše: " + Math.Max(0, Math.Floor(dostupno * 100) / 100).ToString("0.##"),
                        "Stanje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataRow novaStavka = dsPrebacivanje.KonobStoloviStavke.NewRow();
                int id = dsPrebacivanje.KonobStoloviStavke.Select("BrojStola = '" + Window2.BrojStola + "' AND IdKonobar = " + Window2.KonobarId.ToString()).Length;
                novaStavka["Id"] = id + 1;
                novaStavka["BrojStola"] = Window2.BrojStola;
                novaStavka["IdKonobar"] = Window2.KonobarId;
                novaStavka["IdArtikal"] = IdArt;
                novaStavka["Komada"] = kom;
                novaStavka["vreme"] = DateTime.Now.TimeOfDay.ToString();
                try
                {
                    novaStavka["DeoPorcije"] = deo;
                }
                catch (Exception)
                {
                    novaStavka["DeoPorcije"] = 1;
                }
                novaStavka["Cena"] = cenaArt;
                novaStavka["JedMere"] = lblJM.Text;
                if (tip != "Kuhinja")
                {
                    tip = "Šank";
                }
                novaStavka["Tip"] = tip;
                novaStavka["ImeArtikal"] = ImeArt;
                novaStavka["Komentar"] = rtb1.Text;
                try
                {
                    dsPrebacivanje.KonobStoloviStavke.Rows.Add(novaStavka);
                }
                catch (Exception)
                {
                    MessageBox.Show("pokušajte ponovo");
                }
            }
            if (tblArtikliKojiImajuPrilog.Select("IdArtikal = " + IdArt.ToString()).Length != 0)
            {
                DlgPrilozi frfrm = new DlgPrilozi(tblArtikliPrilog);
                if (frfrm.ShowDialog() == DialogResult.OK)
                {
                    if (IdArt != 0)
                    {
                        DataRow novaStavka = dsPrebacivanje.KonobStoloviStavke.NewRow();
                        int id = dsPrebacivanje.KonobStoloviStavke.Select("BrojStola = '" + Window2.BrojStola + "' AND IdKonobar = " + Window2.KonobarId.ToString()).Length;
                        novaStavka["Id"] = id + 1;
                        novaStavka["BrojStola"] = Window2.BrojStola;
                        novaStavka["IdKonobar"] = Window2.KonobarId;
                        novaStavka["IdArtikal"] = IdArt;
                        novaStavka["Komada"] = kom;
                        novaStavka["vreme"] = DateTime.Now.TimeOfDay.ToString();
                        try
                        {
                            novaStavka["DeoPorcije"] = deo;
                        }
                        catch (Exception)
                        {
                            novaStavka["DeoPorcije"] = 1;
                        }
                        novaStavka["Cena"] = 0;
                        novaStavka["JedMere"] = "kom";
                        if (tip != "Kuhinja")
                        {
                            tip = "Šank";
                        }
                        novaStavka["Tip"] = tip;
                        novaStavka["ImeArtikal"] = ImeArt;
                        novaStavka["Komentar"] = string.Empty;
                        try
                        {
                            dsPrebacivanje.KonobStoloviStavke.Rows.Add(novaStavka);
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("pokušajte ponovo");
                        }
                    }
                }
            }
            PraznjenjeKontrola();
        }

        private void btnPrebaci_Click(object sender, EventArgs e)
        {
            TekstNarudzbine("Kuhinja");
            TekstNarudzbine("Šank");
            try
            {
                DataRow[] redovi = dsPrebacivanje.KonobStoloviStavke.Select("Odneto = FALSE");
                if (redovi.Length > 0)
                {
                    for (int i = redovi.Length - 1; i >= 0; i--)
                    {
                        dsPrebacivanje.KonobStoloviStavke.Rows.Remove(redovi[i]);
                    }
                }
            }
            catch (Exception)
            {
            }
            daPrebacivanje.Update(dsPrebacivanje.KonobStoloviStavke);
            flPanel1.Controls.Clear();
            flPanel2.Controls.Clear();
            PraznjenjeKontrola();
            this.Hide();
            _win2.Show();
            _win2.WindowState = System.Windows.WindowState.Maximized;
            if (!Window2.daliAdmin && Window2.KoristiKartice)
            {
                DlgOkno frrm = new DlgOkno("Da li želite da nastavite unos?");
                if (frrm.ShowDialog() == DialogResult.OK)
                {
                    Window2.Timer1.Interval = 7000;
                    Window2.Timer1.Start();
                }
                else
                {
                    Window2.Timer1.Interval = 700;
                    Window2.Timer1.Start();
                }
            }
        }

        private void btnPonisti_Click(object sender, EventArgs e)
        {
            try
            {
                DataRow[] redovi = dsPrebacivanje.KonobStoloviStavke.Select("Odneto = FALSE");
                if (redovi.Length > 0)
                {
                    dsPrebacivanje.KonobStoloviStavke.Rows.Remove(redovi[redovi.Length - 1]);
                }
            }
            catch (Exception)
            {
            }
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                kom = kom - 1;
            }
            catch (Exception)
            {
                kom = -1;
            }
            lblKomada.Text = kom.ToString();
            try
            {
                lblUkupno.Text = (deo * kom * cenaArt).ToString();
            }
            catch (Exception)
            {
                lblUkupno.Text = "0";
            }
        }

        private void btnRacun_Click(object sender, EventArgs e)
        {
            if (DataGridView1.RowCount > 0)
            {
                MessageBox.Show("Niste isporučili zadnju narudžbinu");
                return;
            }
            else if (DataGridView2.RowCount == 0)
            {
                MessageBox.Show("Nema ništa za naplatu!!!");
                return;
            }
            else if (sumica <= 0)
            {
                MessageBox.Show("Suma za naplatu je 0. Proverite šta se desilo!!!");
                return;
            }
            DlgRacun frfrm = new DlgRacun();
            DialogResult result = frfrm.ShowDialog();
            if (result == DialogResult.OK)
            {
                if (popust != 0)
                {
                    DlgPopust fr = new DlgPopust(tblIme, tblPotpis);
                    fr.ShowDialog();
                }
                if (!daliNapravljenRacun)
                {
                    try
                    {
                        StampanjePredracuna();
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Proverite štampač");
                    }
                }
                daliNapravljenRacun = true;
                SqliteConnection con1 = new SqliteConnection();
                con1.ConnectionString = Window2.konekcija;
                SqliteCommand cmd1 = con1.CreateCommand();
                cmd1.CommandType = CommandType.Text;
                cmd1.CommandText = SQLUpdateKonobariStolovi();
                try
                {
                    con1.Open();
                    cmd1.ExecuteNonQuery();
                    con1.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                Window2.tblOtvoreniStolovi.Select("BrojStola = '" + Window2.BrojStola + "'")[0]["daliRacun"] = true;
                Window2.tblOtvoreniStolovi.Select("BrojStola = '" + Window2.BrojStola + "'")[0]["popust"] = popust;
                DaliNapravljenRacunVisible(false);
            }
            else if (result == DialogResult.Abort)
            {
                MessageBox.Show("Greška u stavkama računa. Proverite!!!");
            }
        }

        private void btnZatvoriSto_Click(object sender, EventArgs e)
        {
            string qrkod = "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";

            if (daliNapravljenRacun)
            {
                DlgPlacanje frfrm = new DlgPlacanje(this.DsArtikli.Artikli, tblIme, tblPotpis);
                DialogResult result = frfrm.ShowDialog();
                if (result == DialogResult.OK)
                {
                    if (daliBelo)
                    {
                        try
                        {
                            FiskalResponse poruka;                           
                            string respjson = Task.Run(async () => await FiskalTeron.SendInvoiceAsync(invoice)).GetAwaiter().GetResult();
                            poruka = JsonConvert.DeserializeObject<FiskalResponse>(respjson); 
                            if (poruka.messages == "Success")
                            {
                                string tekst = poruka.journal;
                                //int? Occurrences = tekst.Split("\r\n", StringSplitOptions.None).Length;
                                parts = tekst.Split("\r\n", StringSplitOptions.None);
                                //string qrkod = poruka.verificationUrl;
                                byte[] niz = Convert.FromBase64String(qrkod);
                                MemoryStream ms = new MemoryStream(niz);
                                slika = System.Drawing.Image.FromStream(ms);
                                StampanjeFiskala();
                                DatabaseHelper.ProcInsertFiskalOdgovor(Window2.konekcija, idzaglavlje, respjson, poruka.requestedBy, poruka.sdcDateTime,
                                        poruka.invoiceCounter, poruka.invoiceNumber, poruka.verificationUrl);
                            }
                            else
                            {
                                MessageBox.Show("Internet je u prekidu!");
                            }
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("Internet je u prekidu!");
                        }
                    }
                }
                else if (result == DialogResult.Abort)
                {
                    rtb1.Visible = true;
                    MessageBox.Show("Suma za naplatu je pogresna. Upišite šta se desilo (najmanje 5 reči)!!!");
                    return;
                }
                else
                {
                    return;
                }
            }
            else
            {
                if (DataGridView2.RowCount == 0)
                {
                    MessageBox.Show("Nema ništa za naplatu. Sto se zatvara!!!");
                }
                if (sumica <= 0)
                {
                    if (rtb1.Text.Length < 10)
                    {
                        MessageBox.Show("Suma za naplatu je 0. Upišite šta se desilo (najmanje 5 reči)!!!");
                        return;
                    }
                    else
                    {
                        int id = DatabaseHelper.ProcInsertNarucenoZ(Window2.konekcija, sumica, rtb1.Text, false, "", Window2.BrojStola, Window2.KonobarIme);
                    }
                }
                else
                {
                    MessageBox.Show("Niste napravili račun");
                    return;
                }
            }
            DatabaseHelper.ProcBrisanjeStola(Window2.konekcija, Window2.BrojStola);
            flPanel1.Controls.Clear();
            PraznjenjeKontrola();
            this.Hide();
            _win2.Show();
            _win2.WindowState = System.Windows.WindowState.Maximized;
            if (!Window2.daliAdmin && Window2.KoristiKartice)
            {
                Window2.Timer1.Interval = 700;
                Window2.Timer1.Start();
            }
        }

        private string SQLUpdateKonobariStolovi()
        {
            string tekst = "UPDATE KonobariStolovi SET daliRacun = 1, popust = " + popust.ToString() +
                " WHERE brojStola = '" + Window2.BrojStola + "'";
            if (popust > 0)
            {
                tekst = "UPDATE KonobariStolovi SET daliRacun = 1, popust = " + popust.ToString() +
                    ", IdIme = " + Window2.IdImee.ToString() + ", Korisnik = '" + Window2.Korisnik +
                    "' WHERE brojStola = '" + Window2.BrojStola + "'";
            }
            return tekst;
        }

        private void TekstNarudzbine(string tipParam)
        {
            string Text = string.Empty;
            int brojRedovaVecihOdNule = 0;
            DataRow[] redovi = dsPrebacivanje.KonobStoloviStavke.Select("Odneto = FALSE and Tip = '" + tipParam + "'");
            if (redovi.Length > 0)
            {
                TextToBePrinted = DateTime.Now.ToString() + "\r\n";
                TextToBePrinted += tipParam.ToUpper() + ":    " + "\r\n" + Window2.KonobarIme + " - " + Window2.BrojStola + "\r\n\r\n";
                double iznos = 0;
                foreach (DataRow red in redovi)
                {
                    red["Odneto"] = true;
                    if (Convert.ToDouble(red["Komada"]) > 0)
                    {
                        brojRedovaVecihOdNule += 1;
                        iznos += Convert.ToDouble(red["Komada"]) * Convert.ToDouble(red["Cena"]);
                        Text = string.Empty;
                        Text += red["Komada"].ToString() + " X ";
                        if (Convert.ToDouble(red["DeoPorcije"]) != 1)
                        {
                            Text += "1/2 porc. ";
                        }
                        Text += red["ImeArtikal"].ToString();
                        TextToBePrinted += DatabaseHelper.UbacenvbCrLf(Text, 31) + "\r\n";
                        Text = string.Empty;
                        Text += red["Komada"].ToString() + " X ";
                        Text += red["Cena"].ToString() + " = " + (Convert.ToDouble(red["Cena"]) * Convert.ToDouble(red["Komada"])).ToString();
                        TextToBePrinted += DatabaseHelper.UbacenvbCrLf(Text, 31) + "\r\n";
                        if (red["Komentar"].ToString() != string.Empty)
                        {
                            TextToBePrinted += DatabaseHelper.UbacenvbCrLf(red["Komentar"].ToString(), 31) + "\r\n";
                        }
                    }
                }
                TextToBePrinted += "." + "\r\n" + "---------------------------------------";
                TextToBePrinted += "." + "\r\n" + "  UKUPNO: " + iznos.ToString();
                if (brojRedovaVecihOdNule > 0)
                {
                    try
                    {
                        StampanjeNarudzbine();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Proverite štampač");
                    }
                }
            }
        }

        private void StampanjeNarudzbine()
        {
            prn.PrintPage += StampanjeNarudzbineHandler;
            prn.Print();
            prn.PrintPage -= StampanjeNarudzbineHandler;
        }

        private void StampanjeNarudzbineHandler(object sender, PrintPageEventArgs args)
        {
            Font myFont = new Font("Microsoft San Serif", 11);
            args.Graphics.DrawString(TextToBePrinted, new Font(myFont, FontStyle.Regular), System.Drawing.Brushes.Black, margina, 0);
        }

        private void StampanjePredracuna()
        {
            prn.PrintPage += StampanjePredracunaHendler;
            prn.Print();
            prn.PrintPage -= StampanjePredracunaHendler;
        }

        private void StampanjePredracunaHendler(object sender, PrintPageEventArgs args)
        {
            float yPos = 30;
            Font myFont = new Font("Microsoft San Serif", 18);
            Font drawFont = new Font("Arial", 12);
            Font normalFont = new Font("TimesNewRoman", 10);
            float visina = myFont.GetHeight(args.Graphics);
            float visina1 = drawFont.GetHeight(args.Graphics);
            args.Graphics.DrawString("SPECIFIKACIJA" + "\r\n", new Font(myFont, FontStyle.Bold), System.Drawing.Brushes.Black, margina, yPos);
            yPos += visina;
            args.Graphics.DrawString("ovo nije fiskalni račun !!!", new Font(normalFont, FontStyle.Bold), System.Drawing.Brushes.Black, margina + 19, yPos);

            yPos += visina;
            args.Graphics.DrawString(DateTime.Now.ToLongDateString() + "   " + DateTime.Now.ToShortTimeString(), new Font(normalFont, FontStyle.Italic), System.Drawing.Brushes.Black, margina + 17, yPos);
            yPos += 2 * visina1;
            args.Graphics.DrawString("Konobar " + Window2.KonobarId.ToString(), new Font(normalFont, FontStyle.Bold), System.Drawing.Brushes.Black, margina + 45, yPos);
            yPos += visina;
            args.Graphics.DrawString("Iznos za naplatu: ", new Font(normalFont, FontStyle.Italic), System.Drawing.Brushes.Black, margina, yPos + 3);
            args.Graphics.DrawString(konacno.ToString("0,0.00", CultureInfo.InvariantCulture), new Font(drawFont, FontStyle.Bold), System.Drawing.Brushes.Black, 125, yPos);

            yPos += visina;
            args.Graphics.DrawString(sbPredracun.ToString(), new Font(normalFont, FontStyle.Regular), System.Drawing.Brushes.Black, margina, yPos);
        }

        public static void StampanjeFiskala()
        {
            prn.PrintPage += StampanjeFiskalaHendler;
            prn.Print();
            prn.PrintPage -= StampanjeFiskalaHendler;
        }

        public static void StampanjeFiskalaHendler(object sender, PrintPageEventArgs args)
        {
            float yPos = 30;
            Font normalFont = new Font("Courier New", 7);
            float visina = normalFont.GetHeight(args.Graphics);
            
            for(int i = 1; i < parts.Length - 2; i++)
            {
                args.Graphics.DrawString(parts[i - 1], new Font(normalFont, FontStyle.Bold), System.Drawing.Brushes.Black, margina, yPos);
                yPos += visina;
            }

            args.Graphics.DrawImage(slika, 3 * margina, yPos, 200, 200);
            yPos += 205;
            args.Graphics.DrawString(parts[parts.Length - 2], new Font(normalFont, FontStyle.Bold), Brushes.Black, margina, yPos);
            yPos += visina;
            args.Graphics.DrawString(parts[parts.Length - 1], new Font(normalFont, FontStyle.Bold), Brushes.Black, margina, yPos);
        }

        private void DaliNapravljenRacunVisible(bool dali)
        {
            Panel2.Visible = dali;
            lblKomada.Visible = dali;
            Button1.Visible = dali;
            btnUpisi.Visible = dali;
            btnRacun.Visible = dali;
            KategorijaDataGridView.Visible = dali;
            Label2.Visible = dali;
            DataGridView1.Visible = dali;
        }
    }
}
