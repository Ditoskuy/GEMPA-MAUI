using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.Maui.Storage;

namespace GEMPA
{
    // SINKRON DENGAN TABEL REPORTS SQLITE
    public class DisasterReport
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Sender { get; set; } = string.Empty;
        public string RawMessage { get; set; } = string.Empty;
        public double Temperature { get; set; } = 0;
        public double SoilMoisture { get; set; } = 0;
        public double Vibration { get; set; } = 0;
        public double SmokeLevel { get; set; } = 0;
        public string NeuralResult { get; set; } = string.Empty;
        public string FuzzyResult { get; set; } = string.Empty;
        public string AnalysisResult { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }

    public class UserAccount
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // "Operator" atau "Warga"
    }

    public static class GlobalReportStore
    {
        private const string UsersPreferenceKey = "permanen_user_list";
        private static List<UserAccount> _registeredUsers;

        public static List<UserAccount> RegisteredUsers
        {
            get
            {
                if (_registeredUsers == null)
                {
                    LoadUsersFromStorage();
                }
                return _registeredUsers;
            }
            set
            {
                _registeredUsers = value;
                SaveUsersToStorage();
            }
        }

        public static void LoadUsersFromStorage()
        {
            try
            {
                string json = Preferences.Get(UsersPreferenceKey, string.Empty);
                if (!string.IsNullOrEmpty(json))
                {
                    _registeredUsers = JsonSerializer.Deserialize<List<UserAccount>>(json);
                }
            }
            catch { }

            // FORCE RESET LOGIC: Jika memori kosong ATAU user utama (Dito/Nap) belum terdaftar di memori HP, isi ulang paksa
            if (_registeredUsers == null ||
                _registeredUsers.Count == 0 ||
                !_registeredUsers.Any(u => u.Username.Equals("Dito", StringComparison.OrdinalIgnoreCase)))
            {
                _registeredUsers = new List<UserAccount>()
                {
                    new UserAccount { Username = "admin", Password = "123", Role = "Operator" },
                    new UserAccount { Username = "warga", Password = "123", Role = "Warga" },
                    
                    // AKUN UTAMA YANG KAMU MINTA (SINKRON HINGGA CASE INSENSITIVE)
                    new UserAccount { Username = "Dito", Password = "D", Role = "Operator" },
                    new UserAccount { Username = "Nap", Password = "N", Role = "Warga" }
                };
                SaveUsersToStorage();
            }
        }

        public static void SaveUsersToStorage()
        {
            try
            {
                if (_registeredUsers != null)
                {
                    string json = JsonSerializer.Serialize(_registeredUsers);
                    Preferences.Set(UsersPreferenceKey, json);
                }
            }
            catch { }
        }
    }
}