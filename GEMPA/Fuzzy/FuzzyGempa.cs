namespace GEMPA.Services;

public class FuzzyLogic
{
    public string EvaluasiRisiko(
        double risiko,
        double suhu)
    {
        if (risiko < 0.4 &&
            suhu < 40)
        {
            return "AMAN";
        }

        if (risiko < 0.7)
        {
            return "WASPADA";
        }

        return "BAHAYA";
    }

    public string Rekomendasi(
        string status)
    {
        return status switch
        {
            "AMAN" =>
                "Kondisi stabil. Monitoring rutin.",

            "WASPADA" =>
                "Siapkan tim pemadam dan periksa sumber panas.",

            "BAHAYA" =>
                "Aktifkan sistem pemadam dan evakuasi area.",

            _ =>
                "Data tidak valid."
        };
    }
}