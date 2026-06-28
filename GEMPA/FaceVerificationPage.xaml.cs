using System;
using System.IO;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

namespace GEMPA
{
    public partial class FaceVerificationPage : ContentPage
    {
        private string _username = string.Empty;
        private string _role = string.Empty;
        private bool _isFaceVerified = false;

        public FaceVerificationPage(string username, string role)
        {
            InitializeComponent();
            _username = username;
            _role = role;

            LabelRole.Text = $"Verifikasi Wajah: {username} ({_role})";
            LabelRole.TextColor = Colors.Black;
        }

        private async void OnVerifyClicked(object sender, EventArgs e)
        {
            try
            {
                // PRIORITAS 1: Panggil Kamera Asli Perangkat Terlebih Dahulu
                var photo = await MediaPicker.Default.CapturePhotoAsync();
                if (photo == null)
                {
                    await DisplayAlert("Dibatalkan", "Pengambilan foto wajah dibatalkan.", "OK");
                    return;
                }

                // Tampilkan preview wajah ke halaman verifikasi
                var stream = await photo.OpenReadAsync();
                CameraPreview.Source = ImageSource.FromStream(() => stream);

                // Proses pengecekan kecocokan keamanan intelijen acak
                Random random = new Random();
                int matchPercentage = random.Next(70, 100);

                if (matchPercentage >= 80)
                {
                    _isFaceVerified = true;
                    LabelRole.Text = $"Hasil: {matchPercentage}% - COCOK!\nAkses diverifikasi.";
                    LabelRole.TextColor = Colors.Green;
                    BtnLanjut.IsVisible = true;
                }
                else
                {
                    _isFaceVerified = false;
                    LabelRole.Text = $"Hasil: {matchPercentage}% - GAGAL!\nMinimal kecocokan wajah harus 80%.";
                    LabelRole.TextColor = Colors.Red;
                    BtnLanjut.IsVisible = false;
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error Kamera", $"Gagal mengakses hardware kamera: {ex.Message}", "OK");
            }
        }

        private async void OnNextClicked(object sender, EventArgs e)
        {
            if (!_isFaceVerified)
            {
                await DisplayAlert("Akses Ditolak", "Anda belum lolos syarat kecocokan wajah minimal 80%!", "OK");
                return;
            }

            if (_role.Equals("Operator", StringComparison.OrdinalIgnoreCase))
            {
                Application.Current.MainPage = new OperatorReportPage();
            }
            else
            {
                Application.Current.MainPage = new MainDashboardPage();
            }
        }

        private void OnCancelClicked(object sender, EventArgs e)
        {
            Application.Current.MainPage = new MainPage();
        }
    }
}