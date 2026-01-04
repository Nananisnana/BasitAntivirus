using System;
using System.IO;
using System.Windows.Forms;

namespace BasitAntivirüs
{
    public partial class Form1 : Form
    {
        // Testlerimizi "Belgelerim" klasöründe güvenli bir alanda yapacağız.
        string hedefKlasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "AntivirusTest");

        // Antivirüsün arayacağı "Yasaklı İmza"
        string virüsImzasi = "BU_DOSYA_ZARARLI_KOD_ICERIYOR_X99";

        public Form1()
        {
            InitializeComponent();
            // Test klasörü yoksa oluşturalım
            if (!Directory.Exists(hedefKlasor))
            {
                Directory.CreateDirectory(hedefKlasor);
            }
        }

        // 1. ZARARLI DOSYA SİMÜLASYONU
        // Bu buton, sanki virüslü bir dosya inmiş gibi davranır.
        private void btnVirüsluDosyaOlustur_Click(object sender, EventArgs e)
        {
            string dosyaYolu = Path.Combine(hedefKlasor, "tehlikeli_dosya.txt");

            // İçine "Yasaklı İmza"yı yazıyoruz.
            File.WriteAllText(dosyaYolu, "Bu normal bir metin...\n" + virüsImzasi + "\nKod devam ediyor...");

            lstLog.Items.Add("⚠️ Zararlı imzayı taşıyan dosya oluşturuldu.");
            lstLog.Items.Add("Konum: " + dosyaYolu);
        }

        // 2. ANTİVİRÜS MANTIĞI (Tara ve Temizle)
        private void btnTaraVeTemizle_Click(object sender, EventArgs e)
        {
            lstLog.Items.Add("🔍 Tarama başlatılıyor...");

            // Klasördeki tüm .txt dosyalarını bul
            string[] dosyalar = Directory.GetFiles(hedefKlasor, "*.txt");
            int bulunanVirusSayisi = 0;

            foreach (string dosya in dosyalar)
            {
                // Dosyanın içeriğini oku
                string icerik = File.ReadAllText(dosya);

                // İmzayı kontrol et (Pattern Matching)
                if (icerik.Contains(virüsImzasi))
                {
                    bulunanVirusSayisi++;
                    lstLog.Items.Add("🚨 VİRÜS TESPİT EDİLDİ: " + Path.GetFileName(dosya));

                    // Temizleme İşlemi (Dosyayı siliyoruz)
                    try
                    {
                        File.Delete(dosya);
                        lstLog.Items.Add("✅ Dosya başarıyla silindi/temizlendi.");
                    }
                    catch (Exception ex)
                    {
                        lstLog.Items.Add("❌ Hata: Dosya silinemedi. " + ex.Message);
                    }
                }
                else
                {
                    lstLog.Items.Add("güvenli: " + Path.GetFileName(dosya));
                }
            }

            if (bulunanVirusSayisi == 0)
            {
                lblDurum.Text = "Durum: Sistem Temiz";
                MessageBox.Show("Tehdit bulunamadı.");
            }
            else
            {
                lblDurum.Text = "Durum: " + bulunanVirusSayisi + " tehdit engellendi!";
                MessageBox.Show("Tarama tamamlandı. Zararlı dosyalar temizlendi.");
            }
        }
    }
}