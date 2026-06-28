using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace GEMPA
{
    public class DisasterDataService
    {
        private readonly HttpClient _httpClient;

        public DisasterDataService()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "C# MAUI Disaster Monitoring App");
        }

        // 1. Ambil Data Gempa Terkini dari BMKG
        public async Task<Gempa> GetLatestEarthquakeAsync()
        {
            try
            {
                string url = "https://data.bmkg.go.id/DataMKG/TEWS/autogempa.json";
                string json = await _httpClient.GetStringAsync(url);
                var response = JsonSerializer.Deserialize<BmkgResponse>(json);
                return response?.infogempa?.gempa;
            }
            catch (Exception)
            {
                return null;
            }
        }

        // 2. Ambil Data Sebaran Kebakaran Terkini dari SiPongi KLHK
        public async Task<SiPongiResponse> GetLiveHotspotsAsync()
        {
            try
            {
                string url = "https://sipongi.menlhk.go.id/api/v1/hotspot/get_geojson";
                string json = await _httpClient.GetStringAsync(url);

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var response = JsonSerializer.Deserialize<SiPongiResponse>(json, options);
                return response;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }

    // ==========================================
    // MODEL BMKG (TETAP DI SINI AGAR TIDAK ERROR CS0246)
    // ==========================================
    public class BmkgResponse
    {
        public InfoGempa infogempa { get; set; }
    }

    public class InfoGempa
    {
        public Gempa gempa { get; set; }
    }

    public class Gempa
    {
        public string Tanggal { get; set; } = string.Empty;
        public string Jam { get; set; } = string.Empty;
        public string DateTime { get; set; } = string.Empty;
        public string Magnitude { get; set; } = string.Empty;
        public string Kedalaman { get; set; } = string.Empty;
        public string Koordinat { get; set; } = string.Empty;
        public string Lintang { get; set; } = string.Empty;
        public string Bujur { get; set; } = string.Empty;
        public string Wilayah { get; set; } = string.Empty;
        public string Potensi { get; set; } = string.Empty;
        public string Dirasakan { get; set; } = string.Empty;
        public string Shaking { get; set; } = string.Empty;
    }
}