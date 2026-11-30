using System.Globalization;
using System.Speech.Recognition;
using System.Speech.Synthesis;

namespace SpeechApp
{
    public partial class Form1 : Form
    {
        private SpeechSynthesizer? _sentezleyici;

        private SpeechRecognitionEngine? _taniyici;
        private bool _dinliyor = false;
        private int _sesSeviyesi = 0;
        private string _sonTahmin = "";

        public Form1()
        {
            InitializeComponent();

            try
            {
                _sentezleyici = new SpeechSynthesizer();
                _sentezleyici.SetOutputToDefaultAudioDevice();
                _sentezleyici.SpeakCompleted += Sentezleyici_SpeakCompleted;

                var turkceSes = _sentezleyici.GetInstalledVoices()
                    .FirstOrDefault(v => v.Enabled &&
                        v.VoiceInfo.Culture.TwoLetterISOLanguageName == "tr");
                if (turkceSes != null)
                {
                    _sentezleyici.SelectVoice(turkceSes.VoiceInfo.Name);
                }
            }
            catch (Exception ex)
            {
                _sentezleyici = null;
                lblTTSDurum.Text = "Durum: Ses sistemi başlatılamadı";
                MessageBox.Show("Ses sistemi başlatılamadı:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            btnDinleDurdur.Enabled = false;
            FormClosing += Form1_FormClosing;
        }



        private void btnOkut_Click(object sender, EventArgs e)
        {
            if (_sentezleyici == null)
            {
                MessageBox.Show("Ses sistemi kullanılamıyor.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtOkunacakMetin.Text))
            {
                MessageBox.Show("Lütfen okunacak bir metin yazın.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _sentezleyici.SpeakAsyncCancelAll();
                _sentezleyici.SpeakAsync(txtOkunacakMetin.Text);
                lblTTSDurum.Text = "Durum: Okunuyor...";
                btnOkut.Enabled = false;
            }
            catch (Exception ex)
            {
                lblTTSDurum.Text = "Durum: Hata oluştu";
                btnOkut.Enabled = true;
                MessageBox.Show("Okuma sırasında hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            _sentezleyici?.SpeakAsyncCancelAll();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            _sentezleyici?.SpeakAsyncCancelAll();
            txtOkunacakMetin.Clear();
            lblTTSDurum.Text = "Durum: Hazır";
            btnOkut.Enabled = true;
        }

        private void Sentezleyici_SpeakCompleted(object? sender, SpeakCompletedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke(() => Sentezleyici_SpeakCompleted(sender, e));
                return;
            }

            btnOkut.Enabled = true;
            lblTTSDurum.Text = e.Cancelled ? "Durum: Durduruldu" : "Durum: Okuma bitti";
        }



        private void btnDinle_Click(object sender, EventArgs e)
        {
            btnDinle.Enabled = false;
            lblSTTDurum.Text = "Durum: Hazırlanıyor...";

            try
            {
                if (_taniyici == null)
                {
                    _taniyici = TaniyiciOlustur();
                }

                _sonTahmin = "";
                _sesSeviyesi = 0;

                _taniyici.RecognizeAsync(RecognizeMode.Multiple);

                _dinliyor = true;
                btnDinleDurdur.Enabled = true;
                DurumGuncelle();
            }
            catch (Exception ex)
            {
                _dinliyor = false;
                try { _taniyici?.Dispose(); } catch { }
                _taniyici = null;
                btnDinle.Enabled = true;
                btnDinleDurdur.Enabled = false;
                lblSTTDurum.Text = "Durum: Konuşma tanıma başlatılamadı";

                string aciklama;
                if (ex is InvalidOperationException &&
                    ex.Message.Contains("audio", StringComparison.OrdinalIgnoreCase))
                {
                    aciklama = "Mikrofon bulunamadı veya kullanılamıyor.\n" +
                               "Mikrofonun takılı olduğundan ve\n" +
                               "Ayarlar > Gizlilik ve güvenlik > Mikrofon izninin açık olduğundan emin olun.";
                }
                else if (ex is UnauthorizedAccessException)
                {
                    aciklama = "Mikrofon erişimine izin verilmemiş.\n" +
                               "Ayarlar > Gizlilik ve güvenlik > Mikrofon bölümünden izin verin.";
                }
                else
                {
                    aciklama = "Mikrofona veya konuşma tanıma motoruna erişilemedi.\n" +
                               "Mikrofonun takılı olduğundan emin olun.";
                }

                MessageBox.Show(aciklama + "\n\nAyrıntı: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private SpeechRecognitionEngine TaniyiciOlustur()
        {
            var bilgi = SpeechRecognitionEngine.InstalledRecognizers()
                .FirstOrDefault(r => r.Culture.Name == "en-US");

            bilgi ??= SpeechRecognitionEngine.InstalledRecognizers()
                .FirstOrDefault(r => r.Culture.TwoLetterISOLanguageName == "en");

            if (bilgi == null)
            {
                throw new InvalidOperationException(
                    "Bu bilgisayarda İngilizce konuşma tanıma motoru yüklü değil.");
            }

            var motor = new SpeechRecognitionEngine(bilgi);
            motor.LoadGrammar(new DictationGrammar());   
            motor.SetInputToDefaultAudioDevice();        

            motor.SpeechRecognized += Taniyici_SonucGeldi;
            motor.SpeechHypothesized += Taniyici_Tahmin;
            motor.AudioLevelUpdated += Taniyici_SesSeviyesi;
            motor.RecognizeCompleted += Taniyici_Tamamlandi;

            return motor;
        }

        private void btnDinleDurdur_Click(object sender, EventArgs e)
        {
            try
            {
                if (_taniyici != null && _dinliyor)
                {
                    _taniyici.RecognizeAsyncStop();
                }
            }
            catch { /* durdururken oluşan hatayı yok say */ }

            ArayuzuDinlemeyeHazirla();
            lblSTTDurum.Text = "Durum: Durduruldu";
        }

        private void btnSTTTemizle_Click(object sender, EventArgs e)
        {
            txtTaninanMetin.Clear();
        }

        private void Taniyici_SonucGeldi(object? sender, SpeechRecognizedEventArgs e)
        {
            string metin = e.Result.Text;
            if (string.IsNullOrWhiteSpace(metin)) return;

            BeginInvoke(() =>
            {
                string saat = DateTime.Now.ToString("HH:mm:ss");
                txtTaninanMetin.AppendText($"[{saat}] {metin}{Environment.NewLine}");
                _sonTahmin = "";
            });
        }

        private void Taniyici_Tahmin(object? sender, SpeechHypothesizedEventArgs e)
        {
            _sonTahmin = e.Result.Text;
            BeginInvoke(DurumGuncelle);
        }

        private void Taniyici_SesSeviyesi(object? sender, AudioLevelUpdatedEventArgs e)
        {
            _sesSeviyesi = e.AudioLevel;
            if (_dinliyor)
            {
                BeginInvoke(DurumGuncelle);
            }
        }

        private void Taniyici_Tamamlandi(object? sender, RecognizeCompletedEventArgs e)
        {
            BeginInvoke(() =>
            {
                ArayuzuDinlemeyeHazirla();
                lblSTTDurum.Text = e.Error != null
                    ? "Durum: Dinleme hata ile sona erdi"
                    : "Durum: Durduruldu";
            });
        }

        private void DurumGuncelle()
        {
            if (!_dinliyor) return;
            string tahmin = string.IsNullOrEmpty(_sonTahmin) ? "" : " | " + _sonTahmin;
            lblSTTDurum.Text = $"Durum: Dinleniyor (en-US) ses:{_sesSeviyesi}{tahmin}";
        }

        private void ArayuzuDinlemeyeHazirla()
        {
            _dinliyor = false;
            btnDinle.Enabled = true;
            btnDinleDurdur.Enabled = false;
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _sentezleyici?.SpeakAsyncCancelAll();
            _sentezleyici?.Dispose();

            try { _taniyici?.RecognizeAsyncCancel(); } catch { }
            try { _taniyici?.Dispose(); } catch { }
        }
    }
}