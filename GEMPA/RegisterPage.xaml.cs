using System;
using System.IO;
using System.Linq;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using GEMPA.Database;

namespace GEMPA
{
    public partial class RegisterPage : ContentPage
    {
        private bool _isPhotoTaken = false;
        private string _photoPath = "";

        public RegisterPage()
        {
            InitializeComponent();
        }

        private async void OnCaptureFaceClicked(object sender, EventArgs e)
        {
            try
            {
                var photo = await MediaPicker.Default.CapturePhotoAsync();

                if (photo == null)
                    return;

                // Menentukan lokasi penyimpanan foto
                string filePath = Path.Combine(
                    FileSystem.AppDataDirectory,
                    photo.FileName);

                // Menyalin foto ke folder aplikasi
                using (var sourceStream = await photo.OpenReadAsync())
                using (var destinationStream = File.Create(filePath))
                {
                    await sourceStream.CopyToAsync(destinationStream);
                }

                // Simpan path foto
                _photoPath = filePath;

                // Preview foto
                ImagePreviewWajah.Source = ImageSource.FromFile(filePath);

                // Status berhasil
                _isPhotoTaken = true;

                // Update ProgressBar
                FaceProgress.Progress = 1.0;

                // Update status wajah
                LabelFaceStatus.Text = "✅ Foto wajah berhasil diambil";
                LabelFaceStatus.TextColor = Colors.Green;
            }
            catch (Exception ex)
            {
                _isPhotoTaken = false;
                FaceProgress.Progress = 0;

                LabelFaceStatus.Text = "❌ Gagal mengambil foto";
                LabelFaceStatus.TextColor = Colors.Red;

                await DisplayAlert(
                    "Error",
                    ex.Message,
                    "OK");
            }
        }

        private async void OnRegisterUserClicked(object sender, EventArgs e)
        {
            string inputUsername = EntryUsername.Text?.Trim();
            string inputPassword = EntryPassword.Text;

            if (string.IsNullOrWhiteSpace(inputUsername) || string.IsNullOrWhiteSpace(inputPassword) || PickerRole.SelectedIndex == -1)
            {
                await DisplayAlertAsync("Peringatan", "Lengkapi seluruh form input data & Role!", "OK");
                return;
            }

            if (!_isPhotoTaken)
            {
                await DisplayAlertAsync("Peringatan", "Ambil foto wajah terlebih dahulu!", "OK");
                return;
            }

            string selectedRole = PickerRole.Items[PickerRole.SelectedIndex];

            if (GlobalReportStore.RegisteredUsers.Any(u => u.Username.Equals(inputUsername, StringComparison.OrdinalIgnoreCase)))
            {
                await DisplayAlertAsync("Gagal", "Username sudah digunakan!", "OK");
                return;
            }

            GlobalReportStore.RegisteredUsers.Add(new UserAccount
            {
                Username = inputUsername,
                Password = inputPassword,
                Role = selectedRole
            });

            GlobalReportStore.SaveUsersToStorage(); // Menyimpan permanen ke hardware penyimpanan HP

            await DisplayAlertAsync("Sukses", $"User {inputUsername} [{selectedRole}] Berhasil disimpan permanen!", "OK");
            Application.Current.MainPage = new MainPage();
        }

        private void OnBackClicked(object sender, EventArgs e)
        {
            Application.Current.MainPage = new MainPage();
        }
    }
}