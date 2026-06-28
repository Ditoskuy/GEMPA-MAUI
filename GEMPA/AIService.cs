using GEMPA.Services;

namespace GEMPA.Services;

public class AIService
{
    private readonly NeuralNetwork _nn;
    private readonly FuzzyLogic _fuzzy;

    public AIService()
    {
        _nn = new NeuralNetwork();
        _fuzzy = new FuzzyLogic();
    }

    public string Analisis(
        double gempa,
        double api,
        double suhu)
    {
        double risiko =
            _nn.FeedForward(
                gempa,
                api,
                suhu);

        string status =
            _fuzzy.EvaluasiRisiko(
                risiko,
                suhu);

        string rekomendasi =
            _fuzzy.Rekomendasi(status);

        return
            $"RISIKO : {risiko:F2}\n" +
            $"STATUS : {status}\n\n" +
            $"REKOMENDASI:\n{rekomendasi}";
    }
}