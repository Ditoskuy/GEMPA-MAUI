using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GEMPA
{
    public class SiPongiResponse
    {
        [JsonPropertyName("features")]
        public List<HotspotFeature> Features { get; set; } = new List<HotspotFeature>();
    }

    public class HotspotFeature
    {
        [JsonPropertyName("properties")]
        public HotspotProperties Properties { get; set; } = new HotspotProperties();
    }

    public class HotspotProperties
    {
        [JsonPropertyName("satelit")]
        public string Satelit { get; set; } = "-";

        [JsonPropertyName("kawasan")]
        public string Kawasan { get; set; } = "Tidak Diketahui";

        [JsonPropertyName("kecamatan")]
        public string Kecamatan { get; set; } = "-";

        [JsonPropertyName("kabupaten")]
        public string Kabupaten { get; set; } = "-";

        [JsonPropertyName("provinsi")]
        public string Provinsi { get; set; } = "-";

        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }

        [JsonPropertyName("confidence")]
        public string Confidence { get; set; } = "LOW"; // Tingkat akurasi/kepercayaan hotspot
    }
}