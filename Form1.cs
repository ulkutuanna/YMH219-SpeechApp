using System.Speech.Synthesis;
using Windows.Globalization;
using Windows.Media.SpeechRecognition;

namespace SpeechApp
{
    public partial class Form1 : Form
    {
        private SpeechSynthesizer? _sentezleyici;

        private SpeechRecognizer? _taniyici;
        private bool _dinliyor = false;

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


        private async void btnDinle_Click(object sender, EventArgs e)
        {
            btnDinle.Enabled = false;
            lblSTTDurum.Text = "Durum: Hazırlanıyor...";

            try
            {
                if (_taniyici == null)
                {
                    _taniyici = new SpeechRecognizer(new Language("tr-TR"));

                    var derleme = await _taniyici.CompileConstraintsAsync();
                    if (derleme.Status != SpeechRecognitionResultStatus.Success)
                    {
                        throw new Exception("Konuşma tanıma hazırlanamadı: " + derleme.Status);
                    }

                    _taniyici.ContinuousRecognitionSession.ResultGenerated += Oturum_SonucGeldi;
                    _taniyici.ContinuousRecognitionSession.Completed += Oturum_Tamamlandi;
                }

                await _taniyici.ContinuousRecognitionSession.StartAsync();

                _dinliyor = true;
                btnDinleDurdur.Enabled = true;
                lblSTTDurum.Text = "Durum: Dinleniyor... (tr-TR)";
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
                if (ex.HResult == unchecked((int)0x80045509))
                {
                    aciklama = "Çevrimiçi konuşma tanıma kapalı.\n" +
                               "Ayarlar > Gizlilik ve güvenlik > Konuşma bölümünden açın.";
                }
                else if (ex is UnauthorizedAccessException)
                {
                    aciklama = "Mikrofon erişimine izin verilmemiş.\n" +
                               "Ayarlar > Gizlilik ve güvenlik > Mikrofon bölümünden izin verin.";
                }
                else
                {
                    aciklama = "Mikrofona veya konuşma servisine erişilemedi.\n" +
                               "Mikrofonun takılı ve internetin açık olduğundan emin olun.";
                }

                MessageBox.Show(aciklama + "\n\nAyrıntı: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDinleDurdur_Click(object sender, EventArgs e)
        {
            try
            {
                if (_taniyici != null && _dinliyor)
                {
                    await _taniyici.ContinuousRecognitionSession.StopAsync();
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

        private void Oturum_SonucGeldi(SpeechContinuousRecognitionSession sender,
            SpeechContinuousRecognitionResultGeneratedEventArgs args)
        {
            if (args.Result.Confidence == SpeechRecognitionConfidence.Rejected ||
                string.IsNullOrWhiteSpace(args.Result.Text))
            {
                return;
            }

            string metin = args.Result.Text;
            BeginInvoke(() =>
            {
                string saat = DateTime.Now.ToString("HH:mm:ss");
                txtTaninanMetin.AppendText($"[{saat}] {metin}{Environment.NewLine}");
            });
        }

        private void Oturum_Tamamlandi(SpeechContinuousRecognitionSession sender,
            SpeechContinuousRecognitionCompletedEventArgs args)
        {
            BeginInvoke(() =>
            {
                ArayuzuDinlemeyeHazirla();
                lblSTTDurum.Text = args.Status == SpeechRecognitionResultStatus.Success ||
                                   args.Status == SpeechRecognitionResultStatus.UserCanceled
                    ? "Durum: Durduruldu"
                    : "Durum: Dinleme sona erdi (" + args.Status + ")";
            });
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

            try { _taniyici?.Dispose(); } catch { }
        }
    }
}