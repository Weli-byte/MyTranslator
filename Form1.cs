using System;
using System.Windows.Forms;
using System.Threading.Tasks;
// Çeviri Kütüphanesi
using GTranslate.Translators;
// Ses Kütüphanesi
using System.Speech.Synthesis;

namespace MyTranslator
{
    public partial class Form1 : Form
    {
        // Çevirmen nesnesi
        AggregateTranslator translator;

        // Okuyucu (Konuşmacı) nesnesi
        SpeechSynthesizer reader;

        public Form1()
        {
            InitializeComponent();

            // Nesneleri başlat
            translator = new AggregateTranslator();
            reader = new SpeechSynthesizer();
        }

        // FORM YÜKLENİRKEN
        private void Form1_Load(object sender, EventArgs e)
        {
            string[] languages = { "Türkçe", "İngilizce", "Almanca", "Fransızca", "İspanyolca", "Rusça", "Japonca", "İtalyanca" };

            // Kutuları temizle ve doldur
            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();

            cmbFrom.Items.AddRange(languages);
            cmbTo.Items.AddRange(languages);

            // Varsayılan seçimler
            cmbFrom.SelectedItem = "Türkçe";
            cmbTo.SelectedItem = "İngilizce";
        }

        // ÇEVİR BUTONU
        private async void btnTranslate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSource.Text))
            {
                MessageBox.Show("Lütfen çevrilecek bir metin yazın.");
                return;
            }

            try
            {
                btnTranslate.Text = "Çevriliyor...";
                btnTranslate.Enabled = false;

                // Seçilen dilleri koda çevir
                string fromLang = GetLanguageCode(cmbFrom.SelectedItem?.ToString() ?? "Türkçe");
                string toLang = GetLanguageCode(cmbTo.SelectedItem?.ToString() ?? "İngilizce");

                // Çeviriyi yap
                var result = await translator.TranslateAsync(txtSource.Text, toLang, fromLang);

                // Sonucu yaz
                txtTarget.Text = result.Translation;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Çeviri Hatası: " + ex.Message);
            }
            finally
            {
                btnTranslate.Text = "Çevir";
                btnTranslate.Enabled = true;
            }
        }

        // OKU BUTONU (Bağlantısını aşağıda anlatacağım şekilde yapmalısın)
        private void btnSpeak_Click(object sender, EventArgs e)
        {
            // Metin kutusu boşsa uyarı ver
            if (string.IsNullOrWhiteSpace(txtTarget.Text))
            {
                MessageBox.Show("Okunacak bir metin yok! Lütfen önce çeviri yapın.");
                return;
            }

            try
            {
                // Okuma işlemini başlat
                reader.Volume = 100; // Ses seviyesi (0-100)
                reader.Rate = 0;     // Hız (-10 ile 10 arası)

                // Asenkron okuma (Program donmasın diye)
                reader.SpeakAsync(txtTarget.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ses Hatası: " + ex.Message);
            }
        }

        // DİL KODLARI
        private string GetLanguageCode(string languageName)
        {
            switch (languageName)
            {
                case "Türkçe": return "tr";
                case "İngilizce": return "en";
                case "Almanca": return "de";
                case "Fransızca": return "fr";
                case "İspanyolca": return "es";
                case "Rusça": return "ru";
                case "Japonca": return "ja";
                case "İtalyanca": return "it";
                default: return "en";
            }
        }

    
    }
}