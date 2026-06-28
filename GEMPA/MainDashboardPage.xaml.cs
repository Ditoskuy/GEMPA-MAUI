using System;
using System.Linq;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

namespace GEMPA
{
    public partial class MainDashboardPage : ContentPage
    {
        private readonly GeminiService _geminiService = new GeminiService();

        public MainDashboardPage()
        {
            InitializeComponent();
            string currentUser = Preferences.Get("current_logged_user", "Warga");
            LabelWelcome.Text = $"Selamat Datang, {currentUser}";
            LoadChatHistory();
        }

        private async void OnSendChatWargaClicked(object sender, EventArgs e)
        {
            string wargaPrompt = EntryChatWarga.Text?.Trim();
            string currentUser = Preferences.Get("current_logged_user", "Warga");

            if (string.IsNullOrWhiteSpace(wargaPrompt))
            {
                await DisplayAlert("Peringatan", "Pertanyaan tidak boleh kosong!", "OK");
                return;
            }

            LabelAi.Text = "Gemini AI: Sedang mengetik tanggapan...";
            EntryChatWarga.Text = string.Empty;

            try
            {
                string jawabanAi = await _geminiService.TanyaGeminiManualAsync(wargaPrompt);
                App.Database.SaveChat(currentUser, wargaPrompt, jawabanAi);
                LoadChatHistory();
            }
            catch (Exception ex)
            {
                LabelAi.Text = $"Gemini AI: Gagal membuat jawaban. {ex.Message}";
            }
        }

        private void LoadChatHistory()
        {
            string currentUser = Preferences.Get("current_logged_user", "Warga");
            var history = App.Database.GetChatHistory(currentUser);
            if (history.Count > 0)
            {
                LabelAi.Text = string.Join("\n\n", history);
            }
        }

        // MENERIMA UPDATE PESAN DAN MAKLUMAT OPERATOR SECARA REAL-TIME
        private void OnRefreshClicked(object sender, EventArgs e)
        {
            LabelTemp.Text = "35°C";
            LabelSoil.Text = "45%";
            LabelVib.Text = "12 Hz";
            LabelSmoke.Text = "150 ppm";
            LabelNeural.Text = "Aman/Normal";
            LabelFuzzy.Text = "Siaga Rendah";

            // Mengambil data laporan/instruksi paling update dari SQLite
            var lastReports = App.Database.GetReports();
            var operatorInstruction = lastReports.FirstOrDefault(r => r.NeuralResult == "INSTRUKSI OPERATOR");

            if (operatorInstruction != null)
            {
                // Menampilkan pengumuman dari operator ke layar warga via alert
                DisplayAlert($"PENGUMUMAN DARI {operatorInstruction.Sender}", operatorInstruction.RawMessage, "Paham");
            }
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            bool konfirmasi = await DisplayAlert("Logout", "Apakah Anda yakin ingin keluar?", "Ya", "Tidak");
            if (konfirmasi)
            {
                Preferences.Clear();
                Application.Current.MainPage = new MainPage();
            }
        }
    }
}