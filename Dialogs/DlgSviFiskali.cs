using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace WpfAmsterdam
{
    public partial class DlgSviFiskali : Form
    {
        private DataTable tblZaglavlje;
        private int idZaglavlje = 0;

        public DlgSviFiskali(DataTable zaglavlje)
        {
            InitializeComponent();
            tblZaglavlje = zaglavlje;
        }

        private void dlgSviFiskali_Load(object sender, EventArgs e)
        {
            Window2.Timer1.Stop();
            foreach (DataRow red in tblZaglavlje.Rows)
            {
                Button btn = Dugme(red["invoiceNumber"].ToString(), red["IdZaglavlje"].ToString());
                btn.Click += Button_Click;
                Panel1.Controls.Add(btn);
            }
        }

        private void Button_Click(object sender, EventArgs e)
        {
            idZaglavlje = int.Parse(((Button)sender).Name);
            Label1.Text = ((Button)sender).Text;
            DataRow red = tblZaglavlje.Select("IdZaglavlje = " + idZaglavlje)[0];
            FiskalResponse inv = JsonConvert.DeserializeObject<FiskalResponse>(red["FiskalOdgovor"].ToString());
            RichTextBox1.Text = inv.journal;
        }

        private Button Dugme(string capt, string ime)
        {
            Button dgm = new Button();
            dgm.Name = ime;
            dgm.Text = capt;
            dgm.Width = 315;
            dgm.Height = 39;
            dgm.Font = new Font("Microsoft Sans Serif", 12, FontStyle.Regular);
            dgm.BackColor = Color.DarkGoldenrod;
            dgm.ForeColor = Color.White;
            return dgm;
        }

        private void btnNE_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
