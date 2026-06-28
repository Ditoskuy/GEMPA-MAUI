using System;
using System.Linq;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

namespace GEMPA
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string username = EntryUsername.Text?.Trim();
            string password = EntryPassword.Text?.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("Peringatan", "Username dan Password tidak boleh kosong!", "OK");
                return;
            }

            try
            {
                // Mengambil data user yang terdaftar di GlobalReportStore (dari reportmodel.cs)
                UserAccount user = GlobalReportStore.RegisteredUsers.FirstOrDefault(u =>
                    u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                    u.Password == password);

                if (user != null)
                {
                    // Simpan session user dan role secara real-time ke Preferences device
                    Preferences.Set("current_logged_user", user.Username);
                    Preferences.Set("current_logged_role", user.Role);

                    await DisplayAlert("Langkah Berikutnya", "Silakan lakukan verifikasi wajah untuk melanjutkan.", "OK");

                    // Alihkan ke FaceVerificationPage dengan aman membawa 2 parameter
                    Application.Current.MainPage = new FaceVerificationPage(user.Username, user.Role);
                }
                else
                {
                    await DisplayAlert("Gagal Login", "Username atau Password salah!", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error Login", $"Terjadi kesalahan: {ex.Message}", "OK");
            }
        }

        // PERBAIKAN NAVIGASI: Mengarahkan langsung membuka halaman RegisterPage asli proyekmu
        private async void OnGoToRegisterClicked(object sender, EventArgs e)
        {
            // Mengubah MainPage aplikasi secara langsung ke halaman pendaftaran akun baru
            Application.Current.MainPage = new RegisterPage();
        }
    }
}