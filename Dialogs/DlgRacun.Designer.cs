namespace WpfAmsterdam
{
    partial class DlgRacun
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DlgRacun));
            btnNE = new System.Windows.Forms.Button();
            btnDA = new System.Windows.Forms.Button();
            RichTextBox1 = new System.Windows.Forms.RichTextBox();
            lblPopust = new System.Windows.Forms.Label();
            Label4 = new System.Windows.Forms.Label();
            Label5 = new System.Windows.Forms.Label();
            Label6 = new System.Windows.Forms.Label();
            Label7 = new System.Windows.Forms.Label();
            DataGridView2 = new System.Windows.Forms.DataGridView();
            Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            IdArtikal1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            DeoPorcije1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Komada1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            JedMere1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Cena1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Ukupno1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)DataGridView2).BeginInit();
            SuspendLayout();
            // 
            // btnNE
            // 
            btnNE.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnNE.BackColor = System.Drawing.Color.Red;
            btnNE.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            btnNE.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnNE.ForeColor = System.Drawing.Color.White;
            btnNE.Location = new System.Drawing.Point(310, 474);
            btnNE.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnNE.Name = "btnNE";
            btnNE.Size = new System.Drawing.Size(106, 80);
            btnNE.TabIndex = 4;
            btnNE.Text = "NE";
            btnNE.UseVisualStyleBackColor = false;
            // 
            // btnDA
            // 
            btnDA.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnDA.BackColor = System.Drawing.Color.Red;
            btnDA.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnDA.ForeColor = System.Drawing.Color.White;
            btnDA.Location = new System.Drawing.Point(418, 474);
            btnDA.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnDA.Name = "btnDA";
            btnDA.Size = new System.Drawing.Size(106, 80);
            btnDA.TabIndex = 3;
            btnDA.Text = "DA";
            btnDA.UseVisualStyleBackColor = false;
            btnDA.Click += btnDA_Click;
            // 
            // RichTextBox1
            // 
            RichTextBox1.Location = new System.Drawing.Point(4, 479);
            RichTextBox1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            RichTextBox1.Name = "RichTextBox1";
            RichTextBox1.Size = new System.Drawing.Size(299, 69);
            RichTextBox1.TabIndex = 18;
            RichTextBox1.Text = "";
            // 
            // lblPopust
            // 
            lblPopust.BackColor = System.Drawing.Color.Transparent;
            lblPopust.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            lblPopust.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            lblPopust.ForeColor = System.Drawing.Color.Black;
            lblPopust.Location = new System.Drawing.Point(201, 354);
            lblPopust.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblPopust.Name = "lblPopust";
            lblPopust.Size = new System.Drawing.Size(102, 39);
            lblPopust.TabIndex = 19;
            lblPopust.Text = "Popust %";
            lblPopust.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Label4
            // 
            Label4.BackColor = System.Drawing.Color.Transparent;
            Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            Label4.ForeColor = System.Drawing.Color.Black;
            Label4.Location = new System.Drawing.Point(4, 354);
            Label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            Label4.Name = "Label4";
            Label4.Size = new System.Drawing.Size(184, 74);
            Label4.TabIndex = 21;
            Label4.Text = "Iznos";
            Label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Label5
            // 
            Label5.BackColor = System.Drawing.Color.Transparent;
            Label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            Label5.ForeColor = System.Drawing.Color.Black;
            Label5.Location = new System.Drawing.Point(310, 354);
            Label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            Label5.Name = "Label5";
            Label5.Size = new System.Drawing.Size(213, 74);
            Label5.TabIndex = 22;
            Label5.Text = "Ukupno";
            Label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Label6
            // 
            Label6.BackColor = System.Drawing.Color.Transparent;
            Label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            Label6.ForeColor = System.Drawing.Color.Red;
            Label6.Location = new System.Drawing.Point(4, 437);
            Label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            Label6.Name = "Label6";
            Label6.Size = new System.Drawing.Size(184, 33);
            Label6.TabIndex = 23;
            Label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Label7
            // 
            Label7.BackColor = System.Drawing.Color.Transparent;
            Label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            Label7.ForeColor = System.Drawing.Color.Red;
            Label7.Location = new System.Drawing.Point(310, 437);
            Label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            Label7.Name = "Label7";
            Label7.Size = new System.Drawing.Size(213, 33);
            Label7.TabIndex = 24;
            Label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DataGridView2
            // 
            DataGridView2.AllowUserToAddRows = false;
            DataGridView2.AllowUserToDeleteRows = false;
            DataGridView2.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(128, 255, 255);
            DataGridView2.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { Id, IdArtikal1, DeoPorcije1, Komada1, JedMere1, Cena1, Ukupno1 });
            DataGridView2.Location = new System.Drawing.Point(4, 5);
            DataGridView2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            DataGridView2.Name = "DataGridView2";
            DataGridView2.ReadOnly = true;
            DataGridView2.RowHeadersWidth = 11;
            DataGridView2.Size = new System.Drawing.Size(520, 336);
            DataGridView2.TabIndex = 25;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.HeaderText = "Id";
            Id.Name = "Id";
            Id.ReadOnly = true;
            Id.Width = 30;
            // 
            // IdArtikal1
            // 
            IdArtikal1.DataPropertyName = "ImeArtikal";
            IdArtikal1.HeaderText = "Artikal";
            IdArtikal1.Name = "IdArtikal1";
            IdArtikal1.ReadOnly = true;
            IdArtikal1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            IdArtikal1.Width = 170;
            // 
            // DeoPorcije1
            // 
            DeoPorcije1.DataPropertyName = "DeoPorcije";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            DeoPorcije1.DefaultCellStyle = dataGridViewCellStyle2;
            DeoPorcije1.HeaderText = "deo";
            DeoPorcije1.Name = "DeoPorcije1";
            DeoPorcije1.ReadOnly = true;
            DeoPorcije1.Width = 40;
            // 
            // Komada1
            // 
            Komada1.DataPropertyName = "Komada";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            Komada1.DefaultCellStyle = dataGridViewCellStyle3;
            Komada1.HeaderText = "kom";
            Komada1.Name = "Komada1";
            Komada1.ReadOnly = true;
            Komada1.Width = 40;
            // 
            // JedMere1
            // 
            JedMere1.DataPropertyName = "JedMere";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            JedMere1.DefaultCellStyle = dataGridViewCellStyle4;
            JedMere1.HeaderText = "jm.";
            JedMere1.Name = "JedMere1";
            JedMere1.ReadOnly = true;
            JedMere1.Width = 40;
            // 
            // Cena1
            // 
            Cena1.DataPropertyName = "Cena";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "N0";
            dataGridViewCellStyle5.NullValue = "0";
            Cena1.DefaultCellStyle = dataGridViewCellStyle5;
            Cena1.HeaderText = "cena";
            Cena1.Name = "Cena1";
            Cena1.ReadOnly = true;
            Cena1.Width = 50;
            // 
            // Ukupno1
            // 
            Ukupno1.DataPropertyName = "Ukupno";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N0";
            dataGridViewCellStyle6.NullValue = "0";
            Ukupno1.DefaultCellStyle = dataGridViewCellStyle6;
            Ukupno1.HeaderText = "Uk.";
            Ukupno1.Name = "Ukupno1";
            Ukupno1.ReadOnly = true;
            Ukupno1.Width = 60;
            // 
            // Button1
            // 
            Button1.BackColor = System.Drawing.Color.Red;
            Button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            Button1.ForeColor = System.Drawing.Color.White;
            Button1.Location = new System.Drawing.Point(201, 397);
            Button1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Button1.Name = "Button1";
            Button1.Size = new System.Drawing.Size(103, 75);
            Button1.TabIndex = 29;
            Button1.Text = "0";
            Button1.UseVisualStyleBackColor = false;
            Button1.Click += Button1_Click;
            // 
            // DlgRacun
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackgroundImage = (System.Drawing.Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new System.Drawing.Size(539, 562);
            Controls.Add(Button1);
            Controls.Add(DataGridView2);
            Controls.Add(Label7);
            Controls.Add(Label6);
            Controls.Add(Label5);
            Controls.Add(Label4);
            Controls.Add(lblPopust);
            Controls.Add(RichTextBox1);
            Controls.Add(btnNE);
            Controls.Add(btnDA);
            DoubleBuffered = true;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Name = "DlgRacun";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "dlgPlacanje";
            Load += dlgPlacanje_Load;
            ((System.ComponentModel.ISupportInitialize)DataGridView2).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnNE;
        private System.Windows.Forms.Button btnDA;
        private System.Windows.Forms.RichTextBox RichTextBox1;
        private System.Windows.Forms.Label lblPopust;
        private System.Windows.Forms.Label Label4;
        private System.Windows.Forms.Label Label5;
        private System.Windows.Forms.Label Label6;
        private System.Windows.Forms.Label Label7;
        private System.Windows.Forms.DataGridView DataGridView2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdArtikal1;
        private System.Windows.Forms.DataGridViewTextBoxColumn DeoPorcije1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Komada1;
        private System.Windows.Forms.DataGridViewTextBoxColumn JedMere1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cena1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Ukupno1;
        private System.Windows.Forms.Button Button1;
    }
}
