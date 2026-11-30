using System.Speech.Synthesis;

namespace SpeechApp
{
    public partial class Form1 : Form
    {
        private SpeechSynthesizer? _sentezleyici;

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

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _sentezleyici?.SpeakAsyncCancelAll();
            _sentezleyici?.Dispose();
        }
    }
}