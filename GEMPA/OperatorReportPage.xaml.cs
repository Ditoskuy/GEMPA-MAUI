using System;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

namespace GEMPA
{
    public partial class OperatorReportPage : ContentPage
    {
        private readonly GeminiService _geminiService = new GeminiService();

        public OperatorReportPage()
        {
            InitializeComponent();
            string currentOperator = Preferences.Get("current_logged_user", "Operator");
            LabelOperatorInfo.Text = $"Operator Aktif: {currentOperator}";
            LoadChatHistory();
        }

        // PRIORITAS 3: Handler aksi pengiriman pesan langsung dari operator ke warga via DB SQLite
        private async void OnKirimPesanKeWargaClicked(object sender, EventArgs e)
        {
            string pesanTaktis = EntryPesanWarga.Text?.Trim();
            string currentOperator = Preferences.Get("current_logged_user", "Operator");

            if (string.IsNullOrWhiteSpace(pesanTaktis))
            {
                await DisplayAlert("Peringatan", "Pesan maklumat warga tidak boleh kosong!", "OK");
                return;
            }

            var broadcastReport = new DisasterReport
            {
                Sender = currentOperator,
                RawMessage = pesanTaktis,
                Temperature = 0,
                SoilMoisture = 0,
                Vibration = 0,
                SmokeLevel = 0,
                NeuralResult = "INSTRUKSI OPERATOR",
                FuzzyResult = "PERINTAH EVAKUASI",
                AnalysisResult = "Warga Diminta Mengikuti Instruksi Ini"
            };

            App.Database.SaveReport(broadcastReport);
            EntryPesanWarga.Text = string.Empty;
            await DisplayAlert("Sukses", "Pesan instruksi darurat sukses disiarkan ke seluruh Warga!", "OK");
        }

        private async void OnSendChatOperatorClicked(object sender, EventArgs e)
        {
            string operatorPrompt = EntryChatOperator.Text?.Trim();
            string currentOperator = Preferences.Get("current_logged_user", "Operator");

            if (string.IsNullOrWhiteSpace(operatorPrompt))
            {
                await DisplayAlert("Peringatan", "Instruksi tidak boleh kosong!", "OK");
                return;
            }

            LabelAiOperator.Text = "Gemini AI: Menganalisis strategi...";
            EntryChatOperator.Text = string.Empty;

            try
            {
                string jawabanStrategis = await _geminiService.TanyaGeminiManualAsync(operatorPrompt);
                App.Database.SaveChat(currentOperator, operatorPrompt, jawabanStrategis);
                LoadChatHistory();
            }
            catch (Exception ex)
            {
                LabelAiOperator.Text = $"Gemini AI: Gagal memproses data. {ex.Message}";
            }
        }

        private void LoadChatHistory()
        {
            string currentOperator = Preferences.Get("current_logged_user", "Operator");
            var history = App.Database.GetChatHistory(currentOperator);
            if (history.Count > 0)
            {
                LabelAiOperator.Text = string.Join("\n\n", history);
            }
        }

        private void OnProcessAnalysisClicked(object sender, EventArgs e)
        {
            string temp = EntryTemp.Text;
            LabelNeuralPreview.Text = $"Terdeteksi Gempa Skala Kecil (Temp: {temp}°C)";
            LabelFuzzyPreview.Text = "Rekomendasi: Kirim Tim Siaga!";
        }

        private async void OnPublishReportClicked(object sender, EventArgs e)
        {
            var newReport = new DisasterReport
            {
                Sender = Preferences.Get("current_logged_user", "Operator"),
                RawMessage = "Laporan Publikasi Darurat Sensor",
                Temperature = Convert.ToDouble(EntryTemp.Text),
                SoilMoisture = Convert.ToDouble(EntrySoil.Text),
                Vibration = Convert.ToDouble(EntryVib.Text),
                SmokeLevel = Convert.ToDouble(EntrySmoke.Text),
                NeuralResult = LabelNeuralPreview.Text,
                FuzzyResult = LabelFuzzyPreview.Text,
                AnalysisResult = "Aksi Cepat Tanggap Terpublikasi"
            };

            App.Database.SaveReport(newReport);
            await DisplayAlert("Sukses", "Laporan status bencana berhasil disimpan ke database dan dipublikasikan!", "OK");
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            bool konfirmasi = await DisplayAlert("Logout", "Keluar dari Panel Kontrol Operator?", "Ya", "Tidak");

            // KUNCI PERBAIKAN: Huruf 'c' diganti menjadi 'k' agar sinkron dengan deklarasi di atas
            if (konfirmasi)
            {
                Preferences.Clear();
                Application.Current.MainPage = new MainPage();
            }
        }
    }
}