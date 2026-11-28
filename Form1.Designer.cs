namespace KeyEventLogger
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnBaslat = new Button();
            btnDurdur = new Button();
            btnKaydet = new Button();
            btnTemizle = new Button();
            txtYazi = new TextBox();
            lstKayitlar = new ListBox();
            lblDurum = new Label();
            lblBilgi = new Label();
            SuspendLayout();
            // 
            // btnBaslat
            // 
            btnBaslat.Location = new Point(50, 50);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(90, 37);
            btnBaslat.TabIndex = 0;
            btnBaslat.Text = "Başlat";
            btnBaslat.UseVisualStyleBackColor = true;
            // 
            // btnDurdur
            // 
            btnDurdur.Location = new Point(146, 50);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(90, 37);
            btnDurdur.TabIndex = 1;
            btnDurdur.Text = "Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(338, 50);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(90, 37);
            btnKaydet.TabIndex = 3;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(242, 50);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(90, 37);
            btnTemizle.TabIndex = 2;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // txtYazi
            // 
            txtYazi.Location = new Point(50, 152);
            txtYazi.Multiline = true;
            txtYazi.Name = "txtYazi";
            txtYazi.Size = new Size(307, 199);
            txtYazi.TabIndex = 4;
            txtYazi.TextChanged += txtYazi_TextChanged;
            // 
            // lstKayitlar
            // 
            lstKayitlar.FormattingEnabled = true;
            lstKayitlar.Location = new Point(395, 152);
            lstKayitlar.Name = "lstKayitlar";
            lstKayitlar.Size = new Size(223, 199);
            lstKayitlar.TabIndex = 5;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(395, 123);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(89, 15);
            lblDurum.TabIndex = 6;
            lblDurum.Text = "● KAYIT KAPALI";
            lblDurum.Click += lblDurum_Click;
            // 
            // lblBilgi
            // 
            lblBilgi.AutoSize = true;
            lblBilgi.Location = new Point(50, 123);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(307, 15);
            lblBilgi.TabIndex = 7;
            lblBilgi.Text = "Test alanı: Buraya yazarken basılan tuşlar sağda kaydedilir";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(743, 380);
            Controls.Add(lblBilgi);
            Controls.Add(lblDurum);
            Controls.Add(lstKayitlar);
            Controls.Add(txtYazi);
            Controls.Add(btnKaydet);
            Controls.Add(btnTemizle);
            Controls.Add(btnDurdur);
            Controls.Add(btnBaslat);
            KeyPreview = true;
            Name = "Form1";
            Text = "Key Event Logger";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBaslat;
        private Button btnDurdur;
        private Button btnKaydet;
        private Button btnTemizle;
        private TextBox txtYazi;
        private ListBox lstKayitlar;
        private Label lblDurum;
        private Label lblBilgi;
    }
}
