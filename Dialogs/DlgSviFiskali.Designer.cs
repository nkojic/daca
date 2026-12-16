namespace WpfAmsterdam
{
    partial class DlgSviFiskali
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
            this.btnNE = new System.Windows.Forms.Button();
            this.Label1 = new System.Windows.Forms.Label();
            this.Panel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.RichTextBox1 = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            //
            // btnNE
            //
            this.btnNE.BackColor = System.Drawing.Color.Red;
            this.btnNE.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnNE.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNE.ForeColor = System.Drawing.Color.White;
            this.btnNE.Location = new System.Drawing.Point(3, 6);
            this.btnNE.Name = "btnNE";
            this.btnNE.Size = new System.Drawing.Size(54, 40);
            this.btnNE.TabIndex = 36;
            this.btnNE.Text = "X";
            this.btnNE.UseVisualStyleBackColor = false;
            this.btnNE.Click += new System.EventHandler(this.btnNE_Click);
            //
            // Label1
            //
            this.Label1.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.Color.White;
            this.Label1.Location = new System.Drawing.Point(63, 6);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(274, 40);
            this.Label1.TabIndex = 35;
            this.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // Panel1
            //
            this.Panel1.BackColor = System.Drawing.Color.Transparent;
            this.Panel1.Location = new System.Drawing.Point(3, 52);
            this.Panel1.Name = "Panel1";
            this.Panel1.Size = new System.Drawing.Size(334, 448);
            this.Panel1.TabIndex = 37;
            //
            // RichTextBox1
            //
            this.RichTextBox1.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RichTextBox1.Location = new System.Drawing.Point(343, 9);
            this.RichTextBox1.Name = "RichTextBox1";
            this.RichTextBox1.Size = new System.Drawing.Size(320, 491);
            this.RichTextBox1.TabIndex = 38;
            this.RichTextBox1.Text = "";
            //
            // DlgSviFiskali
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = Properties.Resources.wine031;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(673, 510);
            this.Controls.Add(this.RichTextBox1);
            this.Controls.Add(this.Panel1);
            this.Controls.Add(this.btnNE);
            this.Controls.Add(this.Label1);
            this.DoubleBuffered = true;
            this.Name = "DlgSviFiskali";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Svi Fiskali";
            this.Load += new System.EventHandler(this.dlgSviFiskali_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnNE;
        private System.Windows.Forms.Label Label1;
        private System.Windows.Forms.FlowLayoutPanel Panel1;
        private System.Windows.Forms.RichTextBox RichTextBox1;
    }
}
