using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Maui.Storage;

namespace GEMPA.Database
{
    public class DatabaseService
    {
        private readonly string _dbPath;

        public DatabaseService()
        {
            _dbPath = Path.Combine(FileSystem.AppDataDirectory, "gempa.db");
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection($"Data Source={_dbPath}");
            connection.Open();

            var userTable = connection.CreateCommand();
            userTable.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Username TEXT PRIMARY KEY,
                    Password TEXT,
                    Role TEXT,
                    FacePath TEXT
                );";
            userTable.ExecuteNonQuery();

            var reportTable = connection.CreateCommand();
            reportTable.CommandText = @"
                CREATE TABLE IF NOT EXISTS Reports (
                    Id TEXT PRIMARY KEY,
                    Sender TEXT,
                    RawMessage TEXT,
                    Temperature REAL,
                    SoilMoisture REAL,
                    Vibration REAL,
                    SmokeLevel REAL,
                    NeuralResult TEXT,
                    FuzzyResult TEXT,
                    AnalysisResult TEXT,
                    Timestamp TEXT
                );";
            reportTable.ExecuteNonQuery();

            var chatTable = connection.CreateCommand();
            chatTable.CommandText = @"
                CREATE TABLE IF NOT EXISTS ChatHistory (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT,
                    Question TEXT,
                    Answer TEXT,
                    Time TEXT
                );";
            chatTable.ExecuteNonQuery();

            connection.Close();
        }

        public void SaveReport(DisasterReport report)
        {
            using var connection = new SqliteConnection($"Data Source={_dbPath}");
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT OR REPLACE INTO Reports (Id, Sender, RawMessage, Temperature, SoilMoisture, Vibration, SmokeLevel, NeuralResult, FuzzyResult, AnalysisResult, Timestamp)
                VALUES ($id, $sender, $msg, $temp, $soil, $vib, $smoke, $nn, $fuzzy, $analysis, $time);";

            cmd.Parameters.AddWithValue("$id", report.Id);
            cmd.Parameters.AddWithValue("$sender", report.Sender);
            cmd.Parameters.AddWithValue("$msg", report.RawMessage);
            cmd.Parameters.AddWithValue("$temp", report.Temperature);
            cmd.Parameters.AddWithValue("$soil", report.SoilMoisture);
            cmd.Parameters.AddWithValue("$vib", report.Vibration);
            cmd.Parameters.AddWithValue("$smoke", report.SmokeLevel);
            cmd.Parameters.AddWithValue("$nn", report.NeuralResult);
            cmd.Parameters.AddWithValue("$fuzzy", report.FuzzyResult);
            cmd.Parameters.AddWithValue("$analysis", report.AnalysisResult);
            cmd.Parameters.AddWithValue("$time", report.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"));

            cmd.ExecuteNonQuery();
            connection.Close();
        }

        public List<DisasterReport> GetReports()
        {
            List<DisasterReport> reports = new();
            using var connection = new SqliteConnection($"Data Source={_dbPath}");
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM Reports ORDER BY Timestamp DESC";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                reports.Add(new DisasterReport
                {
                    Id = reader["Id"].ToString()!,
                    Sender = reader["Sender"].ToString()!,
                    RawMessage = reader["RawMessage"].ToString()!,
                    Temperature = Convert.ToDouble(reader["Temperature"]),
                    SoilMoisture = Convert.ToDouble(reader["SoilMoisture"]),
                    Vibration = Convert.ToDouble(reader["Vibration"]),
                    SmokeLevel = Convert.ToDouble(reader["SmokeLevel"]),
                    NeuralResult = reader["NeuralResult"].ToString()!,
                    FuzzyResult = reader["FuzzyResult"].ToString()!,
                    AnalysisResult = reader["AnalysisResult"].ToString()!,
                    Timestamp = DateTime.Parse(reader["Timestamp"].ToString()!)
                });
            }
            connection.Close();
            return reports;
        }

        public void SaveChat(string username, string question, string answer)
        {
            using var connection = new SqliteConnection($"Data Source={_dbPath}");
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "INSERT INTO ChatHistory (Username, Question, Answer, Time) VALUES ($user, $q, $a, $t)";
            cmd.Parameters.AddWithValue("$user", username);
            cmd.Parameters.AddWithValue("$q", question);
            cmd.Parameters.AddWithValue("$a", answer);
            cmd.Parameters.AddWithValue("$t", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.ExecuteNonQuery();
            connection.Close();
        }

        // FUNGSI BARU: Mengambil riwayat chat langsung dari Database SQLite (Permasalahan 5)
        public List<string> GetChatHistory(string username)
        {
            List<string> history = new();
            using var connection = new SqliteConnection($"Data Source={_dbPath}");
            connection.Open();
            var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT Question, Answer FROM ChatHistory WHERE Username = $user ORDER BY Id ASC";
            cmd.Parameters.AddWithValue("$user", username);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string q = reader["Question"].ToString()!;
                string a = reader["Answer"].ToString()!;
                history.Add($"[Anda]: {q}\n[AI]: {a}");
            }
            connection.Close();
            return history;
        }
    }
}