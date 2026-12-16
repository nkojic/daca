using Microsoft.Data.Sqlite;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfAmsterdam
{
    public partial class Window2 : Window
    {
        public static string konekcija;
        private string[] parts;
        private System.Drawing.Image slika;
        private Form1 _frm1;
        public static System.Windows.Forms.Timer Timer1 = new System.Windows.Forms.Timer();
        public static DataTable tblStolovi = null;
        public static DataTable tblKonobari;
        public static DataTable tblOtvoreniStolovi = new DataTable();
        private DataTable tblNajnovijeStavke = new DataTable();
        public static string KonobarIme = string.Empty;
        public static int KonobarId = 0;
        public static int IdImee = 0;
        public static string Korisnik = string.Empty;
        public static bool daliAdmin = false;
        public static bool KoristiKartice = false;
        public static string BrojStola = string.Empty;
        public static string Sto1 = string.Empty;
        public static string Sto2 = string.Empty;
        public static int IdZaglavlje = 0;
        public static string dokument = string.Empty;
        public static string brojdokumenta = string.Empty;
        private string myValue = string.Empty;
            private Dictionary<string, Button> dctButton;

        public Window2()
        {
            InitializeComponent();

            // Inicijalizacija SQLite baze
            DatabaseHelper.InitializeDatabase();
            konekcija = DatabaseHelper.GetConnectionString();

            string tekstKonobari = "SELECT K.IdKonobar, K.Ime, KK.Kod " +
                "FROM Konobari K INNER JOIN KonobariKodoviKartica KK ON " +
                "K.BrojKartice = KK.IdKod WHERE K.aktivan = 1";
            tblKonobari = DatabaseHelper.ReaderTabela(konekcija, tekstKonobari);

            // Učitaj konfiguraciju
            LoadKonfiguracija();

            dctButton = new Dictionary<string, Button>();
            ReloadTablesFromDatabase();

            Timer1.Tick += Tikovanje;
            Timer1.Interval = 5000;
            DlgLogin dlgLogin = new DlgLogin();
            dlgLogin.ShowDialog();
            if (dlgLogin.Izlaz || !dlgLogin.LoginUspeo)
            {
                this.Close();
                return;
            }

            ApplyTheme();
            txtVerzija.Text = "v" + AppVersion.Current;
            _frm1 = new Form1(this);
            tblOtvoreniStolovi = DatabaseHelper.ReaderTabela(konekcija, "SELECT * FROM KonobariStolovi");
            BojenjeStolova();

            // Očisti .old fajlove od prethodnog update-a
            AutoUpdater.CleanupAfterUpdate();

            // Proveri ažuriranja u pozadini
            _ = AutoUpdater.CheckForUpdatesAsync();

            // Pokreni timer samo ako se koriste kartice
            if (KoristiKartice)
            {
                Timer1.Start();
            }

            // Registracija Click event-a za kontrolna dugmad
            refundacija.Click += refundacija_Click;
            exp.Click += exp_Click;
            staf.Click += staf_Click;
            izlaz.Click += izlaz_Click;
            ZamenaStolova.Click += ZamenaStolova_Click;
            ZamenaKonobara.Click += ZamenaKonobara_Click;
            RasporedStolova.Click += RasporedStolova_Click;
            btnKonfiguracija.Click += Konfiguracija_Click;
            btnTransakcije.Click += Transakcije_Click;

            // Admin dugme vidljivo samo za admina
            if (daliAdmin)
            {
                btnKonfiguracija.Visibility = Visibility.Visible;
            }
        }

        private void LoadKonfiguracija()
        {
            try
            {
                DataTable dt = DatabaseHelper.ReaderTabela(konekcija,
                    "SELECT Kljuc, Vrednost FROM Konfiguracija");
                foreach (DataRow row in dt.Rows)
                {
                    string kljuc = row["Kljuc"].ToString();
                    string vrednost = row["Vrednost"].ToString();
                    if (kljuc == "KoristiKartice")
                        KoristiKartice = vrednost == "1";
                    else if (kljuc == "Tema")
                        ThemeManager.CurrentTheme = vrednost;
                }
            }
            catch
            {
                KoristiKartice = false;
            }
        }

        private static ImageBrush PozadinaStolova()
        {
            try
            {
                // Svaka tema ima svoju sliku (ThemeManager.CanvasImage)
                var slika = new System.Windows.Media.Imaging.BitmapImage(
                    new Uri("pack://application:,,,/Resources/" + ThemeManager.CanvasImage));
                return new ImageBrush(slika) { Stretch = Stretch.UniformToFill };
            }
            catch
            {
                return null;
            }
        }

        private void Konfiguracija_Click(object sender, RoutedEventArgs e)
        {
            Timer1.Stop();
            DlgKonfiguracija dlg = new DlgKonfiguracija();
            dlg.ShowDialog();

            // Primeni temu odmah
            ApplyTheme();
            ReloadTablesFromDatabase();
            tblOtvoreniStolovi = DatabaseHelper.ReaderTabela(konekcija, "SELECT * FROM KonobariStolovi");
            BojenjeStolova();

            if (!KoristiKartice && !daliAdmin)
            {
                // Ako su kartice isključene, ne pokreći timer
            }
            else if (!daliAdmin)
            {
                Timer1.Start();
            }
        }

        public void ApplyTheme()
        {
            // Window pozadina
            this.Background = new SolidColorBrush(ThemeManager.WindowBackground);

            // Container (glavni Border)
            if (this.Content is System.Windows.Controls.Border mainBorder)
            {
                mainBorder.Background = new SolidColorBrush(ThemeManager.ContainerBackground);

                if (mainBorder.Child is Grid grid)
                {
                    // Header (Row 0)
                    if (grid.Children[0] is System.Windows.Controls.Border headerBorder)
                    {
                        headerBorder.Background = ThemeManager.MakeGradient(
                            ThemeManager.HeaderGradient1, ThemeManager.HeaderGradient2);
                        headerBorder.BorderBrush = new SolidColorBrush(ThemeManager.HeaderBorder);

                        // Dugmad u headeru (header je DockPanel - dugmad se boje direktno po imenu)
                        // Kraj
                        izlaz.Background = ThemeManager.MakeGradient(
                            ThemeManager.BtnKraj1, ThemeManager.BtnKraj2);
                        // Stolovi
                        ZamenaStolova.Background = ThemeManager.MakeGradient(
                            ThemeManager.BtnStolovi1, ThemeManager.BtnStolovi2);
                        // Konobari
                        ZamenaKonobara.Background = ThemeManager.MakeGradient(
                            ThemeManager.BtnKonobari1, ThemeManager.BtnKonobari2);
                        // Raspored
                        RasporedStolova.Background = ThemeManager.MakeGradient(
                            ThemeManager.BtnRaspored1, ThemeManager.BtnRaspored2);
                        // Secondary dugmad (Refund, exp)
                        foreach (Button sec in new[] { refundacija, exp })
                        {
                            sec.Background = ThemeManager.MakeGradient(
                                ThemeManager.BtnSecondary1, ThemeManager.BtnSecondary2);
                            sec.Foreground = new SolidColorBrush(ThemeManager.BtnSecondaryFg);
                        }
                        // Zaposleni
                        staf.Background = ThemeManager.MakeGradient(
                            ThemeManager.BtnZaposleni1, ThemeManager.BtnZaposleni2);
                        // Transakcije
                        btnTransakcije.Background = ThemeManager.MakeGradient(
                            ThemeManager.BtnTransakcije1, ThemeManager.BtnTransakcije2);
                        // Admin
                        btnKonfiguracija.Background = ThemeManager.MakeGradient(
                            ThemeManager.BtnAdmin1, ThemeManager.BtnAdmin2);
                    }

                    // Waiter info strip (Row 1)
                    if (grid.Children[1] is System.Windows.Controls.Border waiterBorder)
                    {
                        waiterBorder.Background = new SolidColorBrush(ThemeManager.FooterBackground);
                        waiterBorder.BorderBrush = new SolidColorBrush(ThemeManager.HeaderBorder);
                    }
                    txtKonobarLabela.Foreground = new SolidColorBrush(ThemeManager.TextSecondary);
                    txtKonobarIme.Foreground = new SolidColorBrush(ThemeManager.WaiterAccent);
                    txtDatum.Foreground = new SolidColorBrush(ThemeManager.TextMuted);

                    // Canvas border (Row 2)
                    if (grid.Children[2] is System.Windows.Controls.Border canvasBorder)
                    {
                        canvasBorder.BorderBrush = new SolidColorBrush(ThemeManager.HeaderBorder);
                        // Grid pattern pozadina
                        DrawingBrush gridBrush = new DrawingBrush();
                        gridBrush.TileMode = TileMode.Tile;
                        gridBrush.Viewport = new Rect(0, 0, 30, 30);
                        gridBrush.ViewportUnits = BrushMappingMode.Absolute;
                        DrawingGroup dg = new DrawingGroup();
                        dg.Children.Add(new GeometryDrawing(
                            new SolidColorBrush(ThemeManager.CanvasBackground),
                            null,
                            new RectangleGeometry(new Rect(0, 0, 30, 30))));
                        Pen gridPen = new Pen(new SolidColorBrush(ThemeManager.GridLine), 0.5);
                        GeometryGroup gg = new GeometryGroup();
                        gg.Children.Add(new LineGeometry(new System.Windows.Point(30, 0), new System.Windows.Point(30, 30)));
                        gg.Children.Add(new LineGeometry(new System.Windows.Point(0, 30), new System.Windows.Point(30, 30)));
                        dg.Children.Add(new GeometryDrawing(null, gridPen, gg));
                        gridBrush.Drawing = dg;
                        // Slika pozadine; mreža ostaje samo ako slika ne može da se učita
                        // (mreža za postavljanje stolova je u prozoru Raspored)
                        canvasBorder.Background = (Brush)PozadinaStolova() ?? gridBrush;
                    }

                    // Legenda (Row 3) - kvadratići u bojama statusa stolova aktuelne teme
                    if (grid.Children[3] is System.Windows.Controls.Border legendBorder)
                    {
                        legendBorder.Background = new SolidColorBrush(ThemeManager.FooterBackground);
                        legendBorder.BorderBrush = new SolidColorBrush(ThemeManager.HeaderBorder);
                        lgSlobodan.Background = new SolidColorBrush(ThemeManager.StatusEmpty);
                        lgSlobodan.BorderBrush = new SolidColorBrush(ThemeManager.StatusEmptyFg);
                        lgMoj.Background = new SolidColorBrush(ThemeManager.StatusMine);
                        lgMoj.BorderBrush = new SolidColorBrush(ThemeManager.StatusMineFg);
                        lgDrugi.Background = new SolidColorBrush(ThemeManager.StatusOther);
                        lgDrugi.BorderBrush = new SolidColorBrush(ThemeManager.StatusOtherFg);
                        lgNova.Background = new SolidColorBrush(ThemeManager.StatusNewOrder);
                        lgNova.BorderBrush = new SolidColorBrush(ThemeManager.StatusNewOrderFg);
                        foreach (TextBlock t in new[] { lgTxtSlobodan, lgTxtMoj, lgTxtDrugi, lgTxtNova })
                            t.Foreground = new SolidColorBrush(ThemeManager.TextSecondary);
                        lgTxtStatus.Foreground = new SolidColorBrush(ThemeManager.TextMuted);
                        txtVerzija.Foreground = new SolidColorBrush(ThemeManager.TextMuted);
                    }
                }
            }

            // Ažuriraj status brusheve
            UpdateStatusBrushes();
        }

        private void UpdateStatusBrushes()
        {
            BrushEmpty = new SolidColorBrush(ThemeManager.StatusEmpty);
            BrushMine = new SolidColorBrush(ThemeManager.StatusMine);
            BrushOther = new SolidColorBrush(ThemeManager.StatusOther);
            BrushNewOrder = new SolidColorBrush(ThemeManager.StatusNewOrder);
            BrushNewOrderRecent = new SolidColorBrush(ThemeManager.StatusNewOrderRecent);
        }

        // Boje za status stolova
        private static SolidColorBrush BrushEmpty = new SolidColorBrush(Color.FromRgb(240, 242, 245));
        private static SolidColorBrush BrushMine = new SolidColorBrush(Color.FromRgb(184, 245, 216));
        private static SolidColorBrush BrushOther = new SolidColorBrush(Color.FromRgb(255, 224, 178));
        private static SolidColorBrush BrushNewOrder = new SolidColorBrush(Color.FromRgb(255, 184, 184));
        private static SolidColorBrush BrushNewOrderRecent = new SolidColorBrush(Color.FromRgb(255, 118, 117));

        public void ReloadTablesFromDatabase()
        {
            canvasTables.Children.Clear();
            dctButton.Clear();

            // Učitaj pasivne elemente (zone, labele, zidove) - pre stolova da budu ispod
            LoadPassiveElements();

            tblStolovi = DatabaseHelper.ReaderTabela(konekcija,
                "SELECT BrojStola, PosX, PosY, TipStola, COALESCE(Velicina,'mali') AS Velicina FROM Stolovi");

            foreach (DataRow row in tblStolovi.Rows)
            {
                string name = row["BrojStola"].ToString();
                string type = row["TipStola"].ToString();
                double posX = Convert.ToDouble(row["PosX"]);
                double posY = Convert.ToDouble(row["PosY"]);
                string velicina = row["Velicina"].ToString();

                Button btn = new Button();
                btn.Content = name;
                btn.Tag = name;
                btn.Background = BrushEmpty;
                btn.Foreground = new SolidColorBrush(ThemeManager.StatusEmptyFg);
                btn.Click += button_Click;

                double mult;             
                switch (velicina)
                {
                    case "srednji": mult = 1.5; break;
                    case "veliki": mult = 2.0; break;
                    case "extra veliki": mult = 3.0; break;
                    default: mult = 1.0; break;
                }

                if (type == "round")
                {
                    double d = 60 * mult;
                    btn.Style = (Style)FindResource("StoKrugW2");
                    btn.Width = d;
                    btn.Height = d;
                    btn.Loaded += (s, ev) =>
                    {
                        if (System.Windows.Media.VisualTreeHelper.GetChildrenCount(btn) > 0)
                        {
                            var border = System.Windows.Media.VisualTreeHelper.GetChild(btn, 0) as System.Windows.Controls.Border;
                            if (border != null) border.CornerRadius = new CornerRadius(d / 2);
                        }
                    };
                }
                else
                {
                    btn.Style = (Style)FindResource("StoKvadratW2");
                    btn.Width = 45 * mult;
                    btn.Height = 45 * mult;
                }

                btn.FontSize = 14 * mult;

                Canvas.SetLeft(btn, posX);
                Canvas.SetTop(btn, posY);
                canvasTables.Children.Add(btn);
                dctButton[name] = btn;
            }

            // Ažuriraj waiter strip
            txtKonobarIme.Text = KonobarIme;
            txtDatum.Text = DateTime.Now.ToString("dd. MMMM yyyy.  |  HH:mm", new CultureInfo("sr-Latn-RS"));
        }

        private void LoadPassiveElements()
        {
            try
            {
                // Zone
                DataTable dtZone = DatabaseHelper.ReaderTabela(konekcija,
                    "SELECT Naziv, PosX, PosY, Sirina, Visina, Boja FROM PasivniElementi WHERE Tip = 'zona'");
                foreach (DataRow row in dtZone.Rows)
                {
                    string boja = row["Boja"].ToString();
                    string borderColor = "#B2BEC3";
                    // Mapiranje boja zona na border boje
                    string[] bgPalette = { "#E8F4FD", "#E8F8E8", "#FFF3E0", "#FCE4EC", "#F3E5F5", "#E0F2F1", "#FFF9C4", "#E8EAF6" };
                    string[] brPalette = { "#90CAF9", "#A5D6A7", "#FFB74D", "#F48FB1", "#CE93D8", "#80CBC4", "#FFF176", "#9FA8DA" };
                    int idx = Array.IndexOf(bgPalette, boja);
                    if (idx >= 0) borderColor = brPalette[idx];

                    System.Windows.Controls.Border border = new System.Windows.Controls.Border
                    {
                        Width = Convert.ToDouble(row["Sirina"]),
                        Height = Convert.ToDouble(row["Visina"]),
                        Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(boja)),
                        BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(borderColor)),
                        BorderThickness = new Thickness(2),
                        CornerRadius = new CornerRadius(8),
                        Opacity = 0.7,
                        IsHitTestVisible = false
                    };
                    border.Child = new System.Windows.Controls.TextBlock
                    {
                        Text = row["Naziv"].ToString(),
                        FontSize = 13,
                        FontWeight = FontWeights.SemiBold,
                        Foreground = new SolidColorBrush(Color.FromRgb(99, 110, 114)),
                        Margin = new Thickness(8, 6, 0, 0)
                    };
                    Canvas.SetLeft(border, Convert.ToDouble(row["PosX"]));
                    Canvas.SetTop(border, Convert.ToDouble(row["PosY"]));
                    System.Windows.Controls.Panel.SetZIndex(border, -1);
                    canvasTables.Children.Add(border);
                }

                // Labele
                DataTable dtLabele = DatabaseHelper.ReaderTabela(konekcija,
                    "SELECT Naziv, PosX, PosY FROM PasivniElementi WHERE Tip = 'labela'");
                foreach (DataRow row in dtLabele.Rows)
                {
                    System.Windows.Controls.TextBlock text = new System.Windows.Controls.TextBlock
                    {
                        Text = row["Naziv"].ToString(),
                        FontSize = 12,
                        FontWeight = FontWeights.SemiBold,
                        Foreground = new SolidColorBrush(Color.FromRgb(99, 110, 114)),
                        Background = new SolidColorBrush(Color.FromArgb(200, 255, 255, 255)),
                        Padding = new Thickness(6, 3, 6, 3),
                        IsHitTestVisible = false
                    };
                    Canvas.SetLeft(text, Convert.ToDouble(row["PosX"]));
                    Canvas.SetTop(text, Convert.ToDouble(row["PosY"]));
                    canvasTables.Children.Add(text);
                }

                // Zidovi
                DataTable dtZidovi = DatabaseHelper.ReaderTabela(konekcija,
                    "SELECT PosX, PosY, Sirina, Visina FROM PasivniElementi WHERE Tip = 'zid'");
                foreach (DataRow row in dtZidovi.Rows)
                {
                    double duzina = Convert.ToDouble(row["Sirina"]);
                    bool vertikalan = Convert.ToDouble(row["Visina"]) == 1;
                    System.Windows.Shapes.Line line = new System.Windows.Shapes.Line
                    {
                        X1 = 0, Y1 = 0,
                        X2 = vertikalan ? 0 : duzina,
                        Y2 = vertikalan ? duzina : 0,
                        Stroke = new SolidColorBrush(Color.FromRgb(99, 110, 114)),
                        StrokeThickness = 4,
                        StrokeStartLineCap = System.Windows.Media.PenLineCap.Round,
                        StrokeEndLineCap = System.Windows.Media.PenLineCap.Round,
                        IsHitTestVisible = false
                    };
                    Canvas.SetLeft(line, Convert.ToDouble(row["PosX"]));
                    Canvas.SetTop(line, Convert.ToDouble(row["PosY"]));
                    canvasTables.Children.Add(line);
                }
            }
            catch
            {
                // Tabela možda još ne postoji
            }
        }

        private void RasporedStolova_Click(object sender, RoutedEventArgs e)
        {
            Timer1.Stop();
            RasporedStolova rasporedWin = new RasporedStolova();
            rasporedWin.ShowDialog();
            // Po zatvaranju prozora, ponovo učitaj stolove iz baze
            ReloadTablesFromDatabase();
            tblOtvoreniStolovi = DatabaseHelper.ReaderTabela(konekcija, "SELECT * FROM KonobariStolovi");
            BojenjeStolova();
            if (KoristiKartice) Timer1.Start();
        }

        private void Transakcije_Click(object sender, RoutedEventArgs e)
        {
            Timer1.Stop();
            DlgTransakcije dlg = new DlgTransakcije();
            dlg.Owner = this;
            dlg.ShowDialog();
            if (KoristiKartice) Timer1.Start();
        }

        private void staf_Click(object sender, RoutedEventArgs e)
        {
            Timer1.Stop();
            DlgStaff frfrm = new DlgStaff();
            frfrm.ShowDialog();
            if (KoristiKartice) Timer1.Start();
        }

        private void refundacija_Click(object sender, RoutedEventArgs e)
        {
            string qrkod = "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";
            //string json = @"{ invoiceRequest': { 'invoiceType': 'Copy', 'transactionType': 'Sale', 'referentDocumentNumber': '4TCASQVE-Dt1Ov1o0-13196', 'referentDocumentDT': '2024-01-04T11:30:02.956+01:00', 'payment': [ { 'amount': 100.00, 'paymentType': 'Cash' }, { 'amount': 200.00, 'paymentType': 'Card' } ], 'items': [ { 'name': 'Artikl 1', 'labels': [ 'Ж' ], 'totalAmount': 100.00, 'unitPrice': 50.00, 'quantity': 2.000 }, { 'name': 'Artikl 2', 'labels': [ 'Ж' ], 'totalAmount': 200.00, 'unitPrice': 200.00, 'quantity': 1.000 } ], 'cashier': 'Teron' } }";

            DataTable tblrefund = DatabaseHelper.ReaderTabela(konekcija, "SELECT IdZaglavlje, FiskalTekst, sdcDateTime, invoiceNumber FROM NarucenoZaglavlje where invoiceNumber is not null and (isRefunded is null or isRefunded != 1) ");
            if(tblrefund.Rows.Count == 0)
            {
                System.Windows.Forms.MessageBox.Show("Nema računa za refundaciju");
                if (KoristiKartice) Timer1.Start();
                return;
            }

            DlgRefundacija frfm = new DlgRefundacija(tblrefund);
            if (frfm.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                try
                {
                    DataRow red = tblrefund.Select("IdZaglavlje = " + IdZaglavlje)[0];
                    //    Dim proksi = New VSDCApiProxy("sr-Cyrl-RS", "RequestId:")
                    Invoice inv = JsonConvert.DeserializeObject<Invoice>(red["FiskalTekst"].ToString());
                    inv.invoiceRequest.transactionType = "Refund";
                    inv.invoiceRequest.buyerId = dokument == "Pasoš" ? "30:" + brojdokumenta : "20:" + brojdokumenta;
                    inv.invoiceRequest.referentDocumentNumber = red["invoiceNumber"].ToString();
                    inv.invoiceRequest.referentDocumentDT = DateTime.Parse(red["sdcDateTime"].ToString());
                    FiskalResponse poruka;
                    string respjson = Task.Run(async () => await FiskalTeron.SendInvoiceAsync(inv)).GetAwaiter().GetResult();
                    poruka = JsonConvert.DeserializeObject<FiskalResponse>(respjson);
                    if (poruka.messages == "Success")
                    {
                        string tekst = poruka.journal;
                        //int? Occurrences = tekst.Split("\r\n", StringSplitOptions.None).Length;
                        string[] parts = tekst.Split("\r\n", StringSplitOptions.None);
                        //string qrkod = poruka.verificationUrl;
                        byte[] niz = Convert.FromBase64String(qrkod);
                        MemoryStream ms = new MemoryStream(niz);
                        var slika = System.Drawing.Image.FromStream(ms);
                        Form1.parts = parts;
                        Form1.slika = slika;
                        Form1.StampanjeFiskala();
                    }
                    else
                    {
                        MessageBox.Show("Internet je u prekidu!");
                    }

                    inv.invoiceRequest.invoiceType = "Copy";
                    inv.invoiceRequest.referentDocumentNumber = poruka.invoiceNumber;
                    inv.invoiceRequest.referentDocumentDT = poruka.sdcDateTime;
                    FiskalResponse poruka1;
                    var respjson1 = Task.Run(async () => await FiskalTeron.SendInvoiceAsync(inv)).GetAwaiter().GetResult();
                    poruka1 = JsonConvert.DeserializeObject<FiskalResponse>(respjson1);
                    if (poruka1.messages == "Success")
                    {
                        string tekst = poruka1.journal;
                        string[] parts = tekst.Split("\r\n", StringSplitOptions.None);
                        //string qrkod = poruka.verificationUrl;
                        byte[] niz = Convert.FromBase64String(qrkod);
                        MemoryStream ms = new MemoryStream(niz);
                        var slika = System.Drawing.Image.FromStream(ms);
                        Form1.parts = parts;
                        Form1.slika = slika;
                        Form1.StampanjeFiskala();
                        DatabaseHelper.ProcDodajRefundOdgovor(Window2.konekcija, IdZaglavlje, poruka.invoiceNumber, inv.invoiceRequest.buyerId, poruka.sdcDateTime, respjson, respjson1);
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
                
            if (KoristiKartice) Timer1.Start();
        }

        private void exp_Click(object sender, RoutedEventArgs e)
        {
            DataTable tblrefund = DatabaseHelper.ReaderTabela(konekcija, "SELECT IdZaglavlje, FiskalOdgovor, invoiceNumber FROM NarucenoZaglavlje where invoiceNumber is not null");
            if (tblrefund.Rows.Count == 0)
            {
                System.Windows.Forms.MessageBox.Show("Nema računa");
                if (KoristiKartice) Timer1.Start();
                return;
            }

            DlgSviFiskali frfm = new DlgSviFiskali(tblrefund);
            frfm.ShowDialog();
            if (KoristiKartice) Timer1.Start();
        }

        private void button_Click(object sender, RoutedEventArgs e)
        {
            Timer1.Stop();
            Button TT = (Button)sender;
            BrojStola = TT.Tag?.ToString() ?? TT.Content.ToString();
            try
            {
                IdImee = Convert.ToInt32(tblOtvoreniStolovi.Select("BrojStola = '" + BrojStola + "'")[0]["IdIme"]);
                Korisnik = tblOtvoreniStolovi.Select("BrojStola = '" + BrojStola + "'")[0]["Korisnik"].ToString();
            }
            catch (Exception)
            {
                IdImee = 0;
                Korisnik = string.Empty;
            }
            if (!daliAdmin)
            {
                if (tblOtvoreniStolovi.Select("BrojStola = '" + BrojStola + "'").Length == 0)
                {
                    DlgOkno frrm = new DlgOkno("Da li želite da otvorite sto " + BrojStola + " ?");
                    if (frrm.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        TT.Background = Brushes.Red;
                        InsertStola();
                    }
                    else
                    {
                        if (KoristiKartice) Timer1.Start();
                        return;
                    }
                }
                else if (Convert.ToInt32(tblOtvoreniStolovi.Select("BrojStola = '" + BrojStola + "'")[0]["IdKonobar"]) != KonobarId)
                {
                    string konobar = tblOtvoreniStolovi.Select("BrojStola = '" + BrojStola + "'")[0]["Ime"].ToString();
                    System.Windows.Forms.MessageBox.Show(konobar);
                    if (KoristiKartice) Timer1.Start();
                    return;
                }
            }
            else
            {
                if (tblOtvoreniStolovi.Select("BrojStola = '" + BrojStola + "'").Length == 0)
                {
                    DlgOkno frrm = new DlgOkno("Da li želite da otvorite sto " + BrojStola + " ?");
                    if (frrm.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        TT.Background = Brushes.Red;
                        InsertStola();
                    }
                    else
                    {
                        return;
                    }
                }
                else
                {
                    KonobarId = Convert.ToInt32(tblOtvoreniStolovi.Select("BrojStola = '" + BrojStola + "'")[0]["IdKonobar"]);
                    KonobarIme = tblOtvoreniStolovi.Select("BrojStola = '" + BrojStola + "'")[0]["Ime"].ToString();
                }
            }
            this.Hide();
            _frm1.Show();
            Form1.daliPaint = true;
        }

        private void BojenjeStolova()
        {
            SolidColorBrush fgEmpty = new SolidColorBrush(ThemeManager.StatusEmptyFg);
            SolidColorBrush fgMine = new SolidColorBrush(ThemeManager.StatusMineFg);
            SolidColorBrush fgOther = new SolidColorBrush(ThemeManager.StatusOtherFg);
            SolidColorBrush fgNew = new SolidColorBrush(ThemeManager.StatusNewOrderFg);

            foreach (Button dugme in dctButton.Values)
            {
                dugme.Background = BrushEmpty;
                dugme.Foreground = fgEmpty;
            }
            if (daliAdmin)
            {
                tblNajnovijeStavke = DatabaseHelper.ViewNajnovijeStavke(konekcija);
                foreach (DataRow red in tblNajnovijeStavke.Rows)
                {
                    string brojStola = red["BrojStola"].ToString();
                    if (dctButton.ContainsKey(brojStola))
                    {
                        if (Convert.ToInt32(red["proteklo"]) < 2)
                        {
                            dctButton[brojStola].Background = BrushNewOrderRecent;
                            dctButton[brojStola].Foreground = Brushes.White;
                        }
                        else
                        {
                            dctButton[brojStola].Background = BrushNewOrder;
                            dctButton[brojStola].Foreground = fgNew;
                        }
                    }
                }
            }
            else
            {
                foreach (DataRow red in tblOtvoreniStolovi.Rows)
                {
                    string brojStola = red["BrojStola"].ToString();
                    if (dctButton.ContainsKey(brojStola))
                    {
                        if (Convert.ToInt32(red["IdKonobar"]) == KonobarId)
                        {
                            dctButton[brojStola].Background = BrushMine;
                            dctButton[brojStola].Foreground = fgMine;
                        }
                        else
                        {
                            dctButton[brojStola].Background = BrushOther;
                            dctButton[brojStola].Foreground = fgOther;
                        }
                    }
                }
            }

            // Ažuriraj waiter strip
            txtKonobarIme.Text = KonobarIme;
            txtDatum.Text = DateTime.Now.ToString("dd. MMMM yyyy.  |  HH:mm", new CultureInfo("sr-Latn-RS"));
        }

        private void InsertStola()
        {
            using (SqliteConnection con = new SqliteConnection(konekcija))
            {
                con.Open();
                using (SqliteCommand cmd = new SqliteCommand(
                    "INSERT INTO KonobariStolovi (IDKonobar, BrojStola, Ime) VALUES (@IdKonobar, @BrojStola, @Ime)", con))
                {
                    cmd.Parameters.AddWithValue("@BrojStola", BrojStola);
                    cmd.Parameters.AddWithValue("@Ime", KonobarIme);
                    cmd.Parameters.AddWithValue("@IdKonobar", KonobarId);
                    cmd.ExecuteNonQuery();
                }
            }
            tblOtvoreniStolovi = DatabaseHelper.ReaderTabela(konekcija, "SELECT * FROM KonobariStolovi");
        }

        private void Tikovanje(object sender, EventArgs e)
        {
            this.Hide();
            Timer1.Stop();
            DlgLogin dlgLogin = new DlgLogin();
            dlgLogin.ShowDialog();
            if (dlgLogin.Izlaz)
            {
                this.Close();
                return;
            }
            this.Show();

            tblOtvoreniStolovi = DatabaseHelper.ReaderTabela(konekcija, "SELECT * FROM KonobariStolovi");
            BojenjeStolova();
            if (!daliAdmin && KoristiKartice)
            {
                Timer1.Interval = 5000;
                Timer1.Start();
            }
        }

        private void izlaz_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ZamenaStolova_Click(object sender, RoutedEventArgs e)
        {
            if (!daliAdmin)
            {
                DlgZamenaStolova frmZamena = new DlgZamenaStolova();
                if (frmZamena.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    if (tblOtvoreniStolovi.Select("BrojStola = '" + Sto2 + "'").Length != 0)
                    {
                        System.Windows.Forms.MessageBox.Show("Sto " + Sto2 + " je već otvoren");
                        if (KoristiKartice) Timer1.Start();
                        return;
                    }
                    else if (tblOtvoreniStolovi.Select("BrojStola = '" + Sto1 + "'").Length == 0)
                    {
                        System.Windows.Forms.MessageBox.Show("Sto " + Sto1 + " nije otvoren");
                        if (KoristiKartice) Timer1.Start();
                        return;
                    }
                    DatabaseHelper.ProcZamenaStolova(konekcija, Sto1, Sto2);
                    Timer1.Interval = 500;
                    if (KoristiKartice) Timer1.Start();
                }
            }
            tblOtvoreniStolovi = DatabaseHelper.ReaderTabela(konekcija, "SELECT * FROM KonobariStolovi");
            BojenjeStolova();
        }

        private void ZamenaKonobara_Click(object sender, RoutedEventArgs e)
        {
            DlgZamenaKonobara frmZamena = new DlgZamenaKonobara();
            if (frmZamena.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Timer1.Interval = 500;
                if (KoristiKartice) Timer1.Start();
            }
        }
    }
}
