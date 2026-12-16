using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace WpfAmsterdam
{
    public partial class DlgRefundacija : Form
    {
        private DataTable tblZaglavlje;
        private int idZaglavlje = 0;

        public DlgRefundacija(DataTable zaglavlje)
        {
            InitializeComponent();
            //ThemeManager.ApplyWinFormsTheme(this);
            tblZaglavlje = zaglavlje;
        }

        private void dlgRefundacija_Load(object sender, EventArgs e)
        {
            Window2.Timer1.Stop();
            ComboBox1.SelectedItem = "Lična karta";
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

        private void btnDA_Click(object sender, EventArgs e)
        {
            if (idZaglavlje > 0)
            {
                Window2.IdZaglavlje = idZaglavlje;
                Window2.dokument = (string)ComboBox1.SelectedItem;
                Window2.brojdokumenta = TextBox1.Text;
                DialogResult = DialogResult.OK;
            }
            Close();
        }
    }
}
