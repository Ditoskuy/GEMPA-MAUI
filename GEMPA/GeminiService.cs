using System;
using System.Net.Http;
using System.Text;
using System.Text.Json.Nodes; // Menggunakan library node agar parsing fleksibel
using System.Threading.Tasks;

namespace GEMPA
{
    public class GeminiService
    {
        private readonly HttpClient _httpClient;

        // API Key bawaan proyekmu yang sudah aktif
        private const string ApiKey = "YOUR_API_KEY";

        // Menggunakan model gemini-1.5-flash (Gratis, Cepat, dan Paling Stabil)
        private const string ApiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent";

        public GeminiService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<string> TanyaGeminiManualAsync(string promptKustom)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(promptKustom))
                    return "Pesan input kosong.";

                // KUNCI UTAMA: Menyusun struktur dokumen JSON secara dinamis agar aman dari karakter aneh/enter
                var partsArray = new JsonArray { new JsonObject { ["text"] = promptKustom } };
                var contentObject = new JsonObject { ["parts"] = partsArray };
                var contentsArray = new JsonArray { contentObject };
                var rootRequest = new JsonObject { ["contents"] = contentsArray };

                // Mengubah dokumen objek menjadi string JSON yang dijamin 100% valid secara otomatis
                string jsonBody = rootRequest.ToJsonString();

                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                string urlTujuan = $"{ApiUrl}?key={ApiKey}";

                // Kirim data ke Google
                HttpResponseMessage response = await _httpClient.PostAsync(urlTujuan, content);

                if (response.IsSuccessStatusCode)
                {
                    string jsonResponse = await response.Content.ReadAsStringAsync();

                    // Membaca balasan teks dari Google secara aman
                    using System.Text.Json.JsonDocument doc = System.Text.Json.JsonDocument.Parse(jsonResponse);
                    if (doc.RootElement.TryGetProperty("candidates", out var candidates) && candidates.GetArrayLength() > 0)
                    {
                        var firstCandidate = candidates[0];
                        if (firstCandidate.TryGetProperty("content", out var contentProp))
                        {
                            if (contentProp.TryGetProperty("parts", out var parts) && parts.GetArrayLength() > 0)
                            {
                                string textResponse = parts[0].GetProperty("text").GetString();
                                return textResponse ?? "Tidak ada tanggapan dari AI.";
                            }
                        }
                    }
                    return "Error: Struktur format respon dari Google berubah.";
                }

                // Menampilkan log response jika diblokir/salah parameter
                string errorDetail = await response.Content.ReadAsStringAsync();
                return $"Error: {response.StatusCode} - Google menolak request. Detail: {errorDetail}";
            }
            catch (Exception ex)
            {
                return $"Terjadi kesalahan sistem internal: {ex.Message}";
            }
        }
    }
}