namespace BasitAntivirüs
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblDurum = new System.Windows.Forms.Label();
            this.btnVirüsluDosyaOlustur = new System.Windows.Forms.Button();
            this.btnTaraVeTemizle = new System.Windows.Forms.Button();
            this.lstLog = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // lblDurum
            // 
            this.lblDurum.AutoSize = true;
            this.lblDurum.Location = new System.Drawing.Point(327, 75);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(102, 13);
            this.lblDurum.TabIndex = 0;
            this.lblDurum.Text = "Durum: Bekleniyor...";
            // 
            // btnVirüsluDosyaOlustur
            // 
            this.btnVirüsluDosyaOlustur.Location = new System.Drawing.Point(76, 328);
            this.btnVirüsluDosyaOlustur.Name = "btnVirüsluDosyaOlustur";
            this.btnVirüsluDosyaOlustur.Size = new System.Drawing.Size(152, 51);
            this.btnVirüsluDosyaOlustur.TabIndex = 1;
            this.btnVirüsluDosyaOlustur.Text = "Test Dosyası Oluştur";
            this.btnVirüsluDosyaOlustur.UseVisualStyleBackColor = true;
            this.btnVirüsluDosyaOlustur.Click += new System.EventHandler(this.btnVirüsluDosyaOlustur_Click);
            // 
            // btnTaraVeTemizle
            // 
            this.btnTaraVeTemizle.Location = new System.Drawing.Point(330, 328);
            this.btnTaraVeTemizle.Name = "btnTaraVeTemizle";
            this.btnTaraVeTemizle.Size = new System.Drawing.Size(120, 51);
            this.btnTaraVeTemizle.TabIndex = 2;
            this.btnTaraVeTemizle.Text = "Sistemi Tara Ve Temizle";
            this.btnTaraVeTemizle.UseVisualStyleBackColor = true;
            this.btnTaraVeTemizle.Click += new System.EventHandler(this.btnTaraVeTemizle_Click);
            // 
            // lstLog
            // 
            this.lstLog.FormattingEnabled = true;
            this.lstLog.Location = new System.Drawing.Point(557, 160);
            this.lstLog.Name = "lstLog";
            this.lstLog.Size = new System.Drawing.Size(211, 212);
            this.lstLog.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lstLog);
            this.Controls.Add(this.btnTaraVeTemizle);
            this.Controls.Add(this.btnVirüsluDosyaOlustur);
            this.Controls.Add(this.lblDurum);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Button btnVirüsluDosyaOlustur;
        private System.Windows.Forms.Button btnTaraVeTemizle;
        private System.Windows.Forms.ListBox lstLog;
    }
}

