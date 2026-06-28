using Microsoft.Maui.Controls;
using GEMPA.Database;

namespace GEMPA
{
    public partial class App : Application
    {
        // Mendefinisikan properti database static yang benar
        public static DatabaseService Database { get; private set; } = null!;

        public App()
        {
            InitializeComponent();

            // Inisialisasi layanan database SQLite tunggal secara global
            Database = new DatabaseService();

            MainPage = new MainPage();
        }
    }
}