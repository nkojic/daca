//using Fiskal;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace WpfAmsterdam
{
    public partial class DlgPlacanje : Form
    {
        private DataTable tblPromet;
        private DataTable tblArtikal;
        private DataTable tblIme;
        private DataTable tblPotpis;
        private double suma = 0;
        private double popust = 0;
        private double konacno = 0;
        private double sumaPodela = 0;
        private int daliTekDugme = 0;
        private bool daliPodela = false;
        private DataTable tblPodela = null;
        private BindingSource bsPodela = null;
        private bool daliNadole = true;
        public static double Broj = 0;
        public static int IdImee = 0;
        public static string potpiss = string.Empty;
        public static string Korisnik = string.Empty;

        public DlgPlacanje(DataTable artikal, DataTable Ime, DataTable potpis)
        {
            InitializeComponent();
            //ThemeManager.ApplyWinFormsTheme(this);
            tblArtikal = artikal;
            tblIme = Ime;
            tblPotpis = potpis;
            popust = Form1.popust;
        }

        private void dlgPlacanje_Load(object sender, EventArgs e)
        {
            Panel2.Visible = false;
            tblPromet = DatabaseHelper.FuncPromet(Window2.konekcija, Window2.BrojStola);

            suma = 0;
            foreach (DataRow redd in tblPromet.Rows)
            {
                suma += Convert.ToDouble(redd["Ukupno"]);
            }

            if (suma <= 0)
            {
                this.DialogResult = DialogResult.Abort;
                this.Close();
            }

            Label6.Text = suma.ToString("0,0.00", CultureInfo.InvariantCulture);
            DataGridView2.AutoGenerateColumns = false;
            DataGridView2.DataSource = tblPromet;
            if (DataGridView2.RowCount < 1)
            {
                this.DialogResult = DialogResult.Abort;
                this.Close();
            }

            konacno = Math.Round(suma * (1 - popust / 100), 2);
            daliPodela = false;
            tblPodela = new DataTable("tblPodela");
            tblPodela.Columns.Add("NacinPlacanja", Type.GetType("System.String"));
            tblPodela.Columns.Add("Iznos", Type.GetType("System.Double"));
            tblPodela.Columns.Add("daliBelo", Type.GetType("System.Boolean"));
            tblPodela.Columns.Add("Potpis", Type.GetType("System.String"));
            tblPodela.Columns.Add("IdIme", Type.GetType("System.Int32"));
            DataRow redPodela = tblPodela.NewRow();
            redPodela["NacinPlacanja"] = "Pazar";
            redPodela["Iznos"] = konacno;
            tblPodela.Rows.Add(redPodela);
            bsPodela = new BindingSource();
            bsPodela.DataSource = tblPodela;
            DataGridView1.AutoGenerateColumns = false;
            DataGridView1.DataSource = bsPodela;
            dgcIdIme.DataSource = tblIme;
            dgcIdIme.ValueMember = "IdIme";
            dgcIdIme.DisplayMember = "Ime";

            Button1.Text = popust.ToString();
            Button1.Enabled = false;
            Label7.Text = konacno.ToString("0,0.00", CultureInfo.InvariantCulture);
            tbSuma.Text = Label7.Text;
        }

        //private void btnDA_Click(object sender, EventArgs e)
        //{
        //    if (!(Label1.Text == string.Empty))
        //    {
        //        try
        //        {
        //            if (!(konacno == Convert.ToDouble(tbSuma.Text)))
        //            {
        //                MessageBox.Show("Podela placanja nije dobra!!!");
        //                return;
        //            }
        //        }
        //        catch (Exception)
        //        {
        //            MessageBox.Show("Suma podele placanja nije dobra!!!");
        //            return;
        //        }

        //        string TextFiskal = string.Empty;
        //        StringBuilder sb = new StringBuilder();
        //        DataRow artikRed = null;
        //        string artik = string.Empty;
        //        string porez = string.Empty;
        //        double cenaPopust = 0;
        //        double Kolicina = 0;
        //        double Iznos = 0;
        //        string deoPorc = string.Empty;
        //        try
        //        {
        //            foreach (DataRow redSt in tblPromet.Rows)
        //            {
        //                artikRed = tblArtikal.Rows.Find(redSt["IdArtikal"]);
        //                artik = Convert.ToString(artikRed["NazivKasa"]);
        //                porez = Convert.ToString(artikRed["Cost"]);
        //                cenaPopust = Math.Round(Convert.ToDouble(redSt["Cena"]) * (1 - popust / 100), 2);
        //                Kolicina = Math.Round(Convert.ToDouble(redSt["Komada"]) * Convert.ToDouble(redSt["DeoPorcije"]), 2);
        //                TextFiskal = redSt["IdArtikal"] + "," + porez.ToString();
        //                sb.AppendLine(string.Format("{0},\"{1}\",{2},{3}", TextFiskal, artik, cenaPopust.ToString(), Kolicina.ToString()));
        //            }
        //            sb.AppendLine("END_OF_SALE,0,0,0,0,0");
        //            string tip = string.Empty;
        //            foreach (DataRow red in tblPodela.Rows)
        //            {
        //                if (red["NacinPlacanja"] is DBNull)
        //                {
        //                    red["NacinPlacanja"] = "Pazar";
        //                }
        //                switch (Convert.ToString(red["NacinPlacanja"]))
        //                {
        //                    case "Pazar":
        //                        tip = "PAY_CASH";
        //                        break;
        //                    case "Kartica":
        //                        tip = "PAY_DEBIT";
        //                        break;
        //                    case "Račun":
        //                        tip = "PAY_CHEQUE";
        //                        break;
        //                    case "Potpis":
        //                        if (Convert.ToString(red["Potpis"]) == string.Empty)
        //                        {
        //                            MessageBox.Show("Unesite ko je potpisao!!!");
        //                            return;
        //                        }
        //                        tip = "PAY_CHEQUE";
        //                        break;
        //                    default:
        //                        tip = "PAY_CHEQUE";
        //                        break;
        //                }
        //                TextFiskal = tip + ",0";
        //                artik = string.Empty;
        //                sb.AppendLine(string.Format("{0},\"{1}\",{2},{3}", TextFiskal, artik, red["Iznos"].ToString(), "0,0"));
        //            }
        //            sb.AppendLine("END_OF_PAY,0,0,0,0,0");
        //            sb.AppendLine("USER_ID,0," + Window2.KonobarId.ToString() + ",0,0,0");
        //            Form1.sb = sb;
        //        }
        //        catch (Exception)
        //        {
        //            MessageBox.Show("Fiskalni račun nije dobar!!!");
        //            return;
        //        }

        //        int id = DatabaseHelper.ProcInsertNarucenoZ(Window2.konekcija, suma, RichTextBox1.Text,
        //            Form1.daliBelo, sb.ToString(), Window2.BrojStola, Window2.KonobarIme);

        //        SqliteConnection con1 = new SqliteConnection();
        //        con1.ConnectionString = Window2.konekcija;
        //        SqliteCommand cmd1 = InsertZNacinKomanda(con1, Form1.daliBelo);
        //        if (tblPodela.Rows.Count > 0)
        //        {
        //            con1.Open();
        //            foreach (DataRow red in tblPodela.Rows)
        //            {
        //                try
        //                {
        //                    cmd1.Parameters["@IdZaglavlje"].Value = id;
        //                    cmd1.Parameters["@Nacin"].Value = red["NacinPlacanja"];
        //                    cmd1.Parameters["@Iznos"].Value = red["Iznos"];
        //                    if (red["IdIme"] == DBNull.Value && Window2.IdImee != 0)
        //                    {
        //                        cmd1.Parameters["@Potpis"].Value = Window2.Korisnik;
        //                        cmd1.Parameters["@IdIme"].Value = Window2.IdImee;
        //                    }
        //                    else
        //                    {
        //                        cmd1.Parameters["@Potpis"].Value = red["Potpis"];
        //                        cmd1.Parameters["@IdIme"].Value = red["IdIme"];
        //                    }
        //                    cmd1.ExecuteNonQuery();
        //                }
        //                catch (Exception ex)
        //                {
        //                    MessageBox.Show(ex.Message + "nije dobro uneseno u bazu");
        //                }
        //            }
        //            con1.Close();
        //            this.DialogResult = DialogResult.OK;
        //            Form1.TipPlacanja = Label1.Text;
        //            Form1.Potpisao = Label3.Text;
        //            Form1.popust = popust;
        //            Form1.koment = RichTextBox1.Text;
        //        }
        //        else
        //        {
        //            MessageBox.Show("niste dobro uneli tip placanja!!!");
        //            return;
        //        }
        //        DatabaseHelper.ProcZatvoriSto(Window2.konekcija, id, Form1.daliBelo);
        //        this.Close();
        //    }
        //    else
        //    {
        //        MessageBox.Show("Unesite način plaćanja!!!");
        //    }
        //}

        private void btnKes_Click(object sender, EventArgs e)
        {
            Label1.Text = ((System.Windows.Forms.Button)sender).Text;
            if (daliPodela)
            {
                try
                {
                    DataRow red = ((DataRowView)bsPodela.Current).Row;
                    red["NacinPlacanja"] = ((System.Windows.Forms.Button)sender).Text;
                    red["daliBelo"] = true;
                    red["Potpis"] = string.Empty;
                    red["IdIme"] = DBNull.Value;
                }
                catch (Exception)
                {
                    tblPodela.Clear();
                    DataRow redPodela = tblPodela.NewRow();
                    redPodela["NacinPlacanja"] = Label1.Text;
                    redPodela["Iznos"] = konacno;
                    redPodela["daliBelo"] = Form1.daliBelo;
                    redPodela["Potpis"] = Label3.Text;
                    if (IdImee == 0)
                    {
                        redPodela["IdIme"] = DBNull.Value;
                    }
                    else
                    {
                        redPodela["IdIme"] = IdImee;
                    }
                    tblPodela.Rows.Add(redPodela);
                    tbSuma.Text = konacno.ToString("0,0.00", CultureInfo.InvariantCulture);
                    sumaPodela = konacno;
                }
            }
            else
            {
                tblPodela.Rows[0]["NacinPlacanja"] = Label1.Text;
                tblPodela.Rows[0]["daliBelo"] = true;
                tblPodela.Rows[0]["Potpis"] = Label3.Text;
                if (IdImee == 0)
                {
                    tblPodela.Rows[0]["IdIme"] = DBNull.Value;
                }
                else
                {
                    tblPodela.Rows[0]["IdIme"] = IdImee;
                }
            }
            daliTekDugme = 0;
            Label3.Text = string.Empty;
            Label2.Text = string.Empty;
            IdImee = 0;
            Form1.daliBelo = true;
        }

        private void btnTek_Click(object sender, EventArgs e)
        {
            switch (daliTekDugme)
            {
                case 0:
                    Label1.Text = "Pazar";
                    Label3.Text = string.Empty;
                    Label2.Text = string.Empty;
                    IdImee = 0;
                    daliTekDugme = 2;
                    break;
                case 1:
                    Label1.Text = "Kartica";
                    Label3.Text = string.Empty;
                    Label2.Text = string.Empty;
                    IdImee = 0;
                    daliTekDugme = 2;
                    break;
                case 2:
                    Label1.Text = "Potpis";
                    DlgPotpis1 frfrm = new DlgPotpis1(tblIme, tblPotpis);
                    if (frfrm.ShowDialog() == DialogResult.OK)
                    {
                        this.Label3.Text = potpiss;
                        this.Label2.Text = Korisnik;
                    }
                    daliTekDugme = 0;
                    break;
            }
            Form1.daliBelo = false;
            if (daliPodela)
            {
                try
                {
                    DataRow red = ((DataRowView)bsPodela.Current).Row;
                    red["NacinPlacanja"] = Label1.Text;
                    red["daliBelo"] = false;
                    red["Potpis"] = Label3.Text;
                    if (IdImee == 0)
                    {
                        red["IdIme"] = DBNull.Value;
                    }
                    else
                    {
                        red["IdIme"] = IdImee;
                    }
                }
                catch (Exception)
                {
                    tblPodela.Clear();
                    DataRow redPodela = tblPodela.NewRow();
                    redPodela["NacinPlacanja"] = Label1.Text;
                    redPodela["Iznos"] = konacno;
                    redPodela["daliBelo"] = false;
                    redPodela["Potpis"] = Label3.Text;
                    if (IdImee == 0)
                    {
                        redPodela["IdIme"] = DBNull.Value;
                    }
                    else
                    {
                        redPodela["IdIme"] = IdImee;
                    }
                    tblPodela.Rows.Add(redPodela);
                    tbSuma.Text = konacno.ToString("0,0.00", CultureInfo.InvariantCulture);
                    sumaPodela = konacno;
                }
            }
            else
            {
                tblPodela.Rows[0]["NacinPlacanja"] = Label1.Text;
                tblPodela.Rows[0]["daliBelo"] = false;
                tblPodela.Rows[0]["Potpis"] = Label3.Text;
                if (IdImee == 0)
                {
                    tblPodela.Rows[0]["IdIme"] = DBNull.Value;
                }
                else
                {
                    tblPodela.Rows[0]["IdIme"] = IdImee;
                }
            }
        }

        private void btnPodela_Click(object sender, EventArgs e)
        {
            if (daliPodela == false)
            {
                Panel2.Visible = true;
                daliPodela = true;
            }
            else
            {
                Panel2.Visible = false;
                daliPodela = false;
                tblPodela.Clear();
                DataRow redPodela = tblPodela.NewRow();
                redPodela["NacinPlacanja"] = Label1.Text;
                redPodela["Iznos"] = konacno;
                redPodela["daliBelo"] = Form1.daliBelo;
                redPodela["Potpis"] = Label3.Text;
                if (IdImee == 0)
                {
                    redPodela["IdIme"] = DBNull.Value;
                }
                else
                {
                    redPodela["IdIme"] = IdImee;
                }
                tblPodela.Rows.Add(redPodela);
                tbSuma.Text = konacno.ToString("0,0.00", CultureInfo.InvariantCulture);
                sumaPodela = konacno;
                DugmadVisible(true);
                btnTek.Visible = true;
            }
        }

        private void btnNova_Click(object sender, EventArgs e)
        {
            DataRow redPodela = tblPodela.NewRow();
            redPodela["NacinPlacanja"] = Label1.Text;
            redPodela["daliBelo"] = Form1.daliBelo;
            redPodela["Potpis"] = Label3.Text;
            redPodela["Iznos"] = konacno - sumaPodela;
            tblPodela.Rows.Add(redPodela);
            sumaPodela = konacno;
            tbSuma.Text = konacno.ToString("0,0.00", CultureInfo.InvariantCulture);
            bsPodela.MoveLast();
            if (bsPodela.Count == 2)
            {
                if (Form1.daliBelo)
                {
                    btnTek.Visible = false;
                }
                else
                {
                    DugmadVisible(false);
                }
            }
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (bsPodela.Count > 1)
            {
                bsPodela.RemoveAt(bsPodela.Count - 1);
                sumaPodela = 0;
                foreach (DataRow redd in tblPodela.Rows)
                {
                    sumaPodela += Convert.ToDouble(redd["Iznos"]);
                }
                tbSuma.Text = sumaPodela.ToString("0,0.00", CultureInfo.InvariantCulture);
            }
            if (bsPodela.Count == 1)
            {
                DugmadVisible(true);
                btnTek.Visible = true;
            }
        }

        private void btnGoreDole_Click(object sender, EventArgs e)
        {
            if (bsPodela.Count > 1)
            {
                switch (daliNadole)
                {
                    case true:
                        if (bsPodela.IndexOf(bsPodela.Current) < bsPodela.Count - 1)
                        {
                            bsPodela.MoveNext();
                        }
                        else
                        {
                            daliNadole = false;
                            bsPodela.MovePrevious();
                        }
                        break;
                    case false:
                        if (bsPodela.IndexOf(bsPodela.Current) > 0)
                        {
                            bsPodela.MovePrevious();
                        }
                        else
                        {
                            daliNadole = true;
                            bsPodela.MoveNext();
                        }
                        break;
                }
            }
        }

        private void btnKalk_Click(object sender, EventArgs e)
        {
            DlgKalkPlacanje frm = new DlgKalkPlacanje();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                DataRow red = ((DataRowView)bsPodela.Current).Row;
                red["Iznos"] = Broj;
            }
            sumaPodela = 0;
            foreach (DataRow redd in tblPodela.Rows)
            {
                sumaPodela += Convert.ToDouble(redd["Iznos"]);
            }
            tbSuma.Text = sumaPodela.ToString("0,0.00", CultureInfo.InvariantCulture);
        }

        private SqliteCommand InsertZNacinKomanda(SqliteConnection kon, bool belo)
        {
            SqliteCommand cmd = kon.CreateCommand();
            cmd.CommandType = CommandType.Text;
            if (belo)
            {
                cmd.CommandText = SQLInsertNarucenoZNacin();
            }
            else
            {
                cmd.CommandText = SQLInsertNarucenoZNacinTek();
            }
            cmd.Parameters.AddWithValue("@IdZaglavlje", 0);
            cmd.Parameters.AddWithValue("@Nacin", "");
            cmd.Parameters.AddWithValue("@Iznos", 0.0);
            cmd.Parameters.AddWithValue("@Potpis", "");
            cmd.Parameters.AddWithValue("@IdIme", 0);
            return cmd;
        }

        private string SQLInsertNarucenoZNacin()
        {
            return "INSERT INTO NarucenoZNacin (IDZaglavlje, NacinPlacanja, Iznos, Potpis, IdIme) " +
                "VALUES (@IdZaglavlje, @Nacin, @Iznos, @Potpis, @IdIme)";
        }

        private string SQLInsertNarucenoZNacinTek()
        {
            return "INSERT INTO KuhinjaZNacin (IDZaglavlje, NacinPlacanja, Iznos, Potpis, IdIme) " +
                "VALUES (@IdZaglavlje, @Nacin, @Iznos, @Potpis, @IdIme)";
        }

        private void DugmadVisible(bool dali)
        {
            btnKes.Visible = dali;
            btnKartica.Visible = dali;
            btnRacun.Visible = dali;
        }

        private void btnDA_Click(object sender, EventArgs e)
        {
            if (!ValidatePaymentInput())
                return;

            try
            {
                Invoice invoice = CreateInvoice();

                string fisk = JsonConvert.SerializeObject(invoice);

                int id = DatabaseHelper.ProcInsertNarucenoZ(
                    Window2.konekcija,
                    suma,
                    RichTextBox1.Text,
                    Form1.daliBelo,
                    fisk,
                    Window2.BrojStola,
                    Window2.KonobarIme);

                SavePaymentMethods(id);

                SetForm1Values(invoice, id);

                DatabaseHelper.ProcZatvoriSto(
                    Window2.konekcija,
                    id,
                    Form1.daliBelo);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Greška pri kreiranju fiskalnog računa." +
                    Environment.NewLine +
                    ex.Message);
            }
        }


        // =============================================================
        // VALIDACIJA
        // =============================================================
        private bool ValidatePaymentInput()
        {
            if (string.IsNullOrWhiteSpace(Label1.Text))
            {
                MessageBox.Show("Unesite način plaćanja!!!");
                return false;
            }

            if (tblPodela.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Niste dobro uneli tip placanja!!!");

                return false;
            }

            NumberStyles style =
                NumberStyles.Number;

            CultureInfo culture =
                CultureInfo.CreateSpecificCulture(
                    "en-GB");

            if (!decimal.TryParse(
                    tbSuma.Text,
                    style,
                    culture,
                    out decimal number))
            {
                MessageBox.Show(
                    "Suma podele placanja nije dobra!!!");

                return false;
            }

            if (Convert.ToDecimal(konacno) != number)
            {
                MessageBox.Show(
                    "Podela placanja nije dobra!!!");

                return false;
            }

            return true;
        }


        // =============================================================
        // KREIRANJE RAČUNA
        // =============================================================
        private Invoice CreateInvoice()
        {
            InvoiceRequest invoiceRequest = new InvoiceRequest
            {
                invoiceType = "Normal",
                transactionType = "Sale",
                cashier = Window2.KonobarIme,
                invoiceNumber = "1059/1.0",
                payment = new List<Payment>(),
                items = new List<Item>()
            };

            Invoice invoice = new()
            {
                invoiceRequest = invoiceRequest
            };

            SetBuyerData(invoiceRequest);
            SetInvoiceDate(invoiceRequest);

            invoiceRequest.items = CreateInvoiceItems();
            invoiceRequest.payment = CreatePayments();

            return invoice;
        }


        // =============================================================
        // PODACI O KUPCU
        // =============================================================
        private void SetBuyerData(InvoiceRequest invoice)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text)) return;

            invoice.buyerId = "10:" + textBox1.Text.Trim();
            if (!string.IsNullOrWhiteSpace(RichTextBox1.Text))
            {
                invoice.buyerCostCenterId = RichTextBox1.Text.Trim();
            }
        }


        // =============================================================
        // DATUM RAČUNA
        // =============================================================
        private void SetInvoiceDate(InvoiceRequest invoice)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text)) return;

            if (int.TryParse(textBox2.Text, out int unazad))
            {
                invoice.dateAndTimeOfIssue = DateTime.Now.AddDays(-unazad);
            }
        }


        // =============================================================
        // STAVKE RAČUNA
        // =============================================================
        private List<Item> CreateInvoiceItems()
        {
            Dictionary<int, char> poreskeOznake = new()
            {
                { 0, 'A' },
                { 1, 'Г' },
                { 3, 'Ђ' },
                { 4, 'Е' }
            };

            List<Item> items = new List<Item>();
            foreach (DataRow redSt in tblPromet.Rows)
            {
                DataRow? artikRed = tblArtikal.Rows.Find(redSt["IdArtikal"]);
                if (artikRed == null)
                {
                    throw new Exception($"Artikal sa ID " + $"{redSt["IdArtikal"]} " + "nije pronađen.");
                }

                string naziv = Convert.ToString(artikRed["NazivKasa"]) ?? string.Empty;
                int porez = Convert.ToInt32(artikRed["Cost"]);
                if (!poreskeOznake.TryGetValue(porez, out char poreskaOznaka))
                {
                    throw new Exception($"Nepoznata poreska oznaka: {porez}");
                }

                decimal cena = Convert.ToDecimal(redSt["Cena"]);
                decimal komada = Convert.ToDecimal(redSt["Komada"]);
                decimal deoPorcije = Convert.ToDecimal(redSt["DeoPorcije"]);
                decimal discount = Convert.ToDecimal(popust);
                decimal price = Math.Round(cena, 4);
                decimal cenaPopust = Math.Round(cena * (1m - discount / 100m), 2);
                decimal kolicina = Math.Round(komada * deoPorcije, 2);

                Item item = new()
                {
                    name = naziv,
                    quantity = kolicina,
                    unitPrice = price,
                    discount = discount,
                    //labels = new List<char>{ poreskaOznaka },
                    labels = new List<char> { 'Ж' },
                    totalAmount = Math.Round(kolicina * cenaPopust, 4)
                };
                items.Add(item);
            }

            return items;
        }

        // =============================================================
        // NAČINI PLAĆANJA
        // =============================================================
        private List<Payment> CreatePayments()
        {
            List<Payment> payments = new List<Payment>();

            foreach (DataRow red in tblPodela.Rows)
            {
                if (red["NacinPlacanja"] == DBNull.Value)
                {
                    red["NacinPlacanja"] = "Pazar";
                }

                string nacinPlacanja = Convert.ToString(red["NacinPlacanja"]) ?? string.Empty;

                Payment payment = new()
                {
                    amount = Convert.ToDecimal(red["Iznos"]),
                    paymentType = GetPaymentType(nacinPlacanja, red)
                };
                payments.Add(payment);
            }

            return payments;
        }


        // =============================================================
        // PRETVARANJE NAČINA PLAĆANJA U PaymentType
        // =============================================================

        //private PaymentType GetPaymentType(
        //    string nacinPlacanja,
        //    DataRow red)
        //{
        //    switch (nacinPlacanja)
        //    {
        //        case "Pazar":

        //            return PaymentType.Cash;

        //        case "Kartica":

        //            return PaymentType.Card;

        //        case "Račun":

        //            return PaymentType.WireTransfer;

        //        case "Avans":

        //            return PaymentType.WireTransfer;

        //        case "Potpis":

        //            if (string.IsNullOrWhiteSpace(
        //                    Convert.ToString(
        //                        red["Potpis"])))
        //            {
        //                throw new Exception(
        //                    "Unesite ko je potpisao!!!");
        //            }

        //            return PaymentType.WireTransfer;

        //        default:

        //            return PaymentType.Other;
        //    }
        //}

        private string GetPaymentType(string nacinPlacanja, DataRow red)
        {
            switch (nacinPlacanja)
            {
                case "Pazar": return "Cash";
                case "Kartica": return "Card";
                case "Račun": return "WireTransfer";
                case "Avans": return "WireTransfer";
                case "Potpis": if (string.IsNullOrWhiteSpace(Convert.ToString(red["Potpis"])))
                    {
                        throw new Exception("Unesite ko je potpisao!!!");
                    }

                    return "WireTransfer";
                default:
                    return "Other";
            }
        }


        // =============================================================
        // UPIS NAČINA PLAĆANJA U SQL SERVER
        // =============================================================
        private void SavePaymentMethods(int idZaglavlje)
        {
            using SqliteConnection con = new SqliteConnection(Window2.konekcija);

            using SqliteCommand cmd = InsertZNacinKomanda(con, Form1.daliBelo);
            con.Open();

            foreach (DataRow red in tblPodela.Rows)
            {
                SetPaymentParameters(cmd, red, idZaglavlje);
                cmd.ExecuteNonQuery();
            }
        }


        // =============================================================
        // SQL PARAMETRI ZA NAČIN PLAĆANJA
        // =============================================================
        private void SetPaymentParameters(SqliteCommand cmd, DataRow red, int idZaglavlje)
        {
            cmd.Parameters["@IdZaglavlje"].Value = idZaglavlje;
            cmd.Parameters["@Nacin"].Value = red["NacinPlacanja"] ?? DBNull.Value;
            cmd.Parameters["@Iznos"].Value = red["Iznos"] ?? DBNull.Value;
            if (red["IdIme"] == DBNull.Value && Window2.IdImee != 0)
            {
                cmd.Parameters["@Potpis"].Value = Window2.Korisnik;
                cmd.Parameters["@IdIme"].Value = Window2.IdImee;
            }
            else
            {
                cmd.Parameters["@Potpis"].Value = red["Potpis"] == DBNull.Value ? DBNull.Value : red["Potpis"];
                cmd.Parameters["@IdIme"].Value = red["IdIme"] == DBNull.Value ? DBNull.Value : red["IdIme"];
            }
        }


        // =============================================================
        // PRENOS PODATAKA NA FORM1
        // =============================================================
        private void SetForm1Values(Invoice invoice, int id)
        {
            Form1.TipPlacanja = Label1.Text;
            Form1.Potpisao = Label3.Text;
            Form1.popust = popust;
            Form1.koment = RichTextBox1.Text;
            Form1.invoice = invoice;
            Form1.idzaglavlje = id;
        }
    }
}
