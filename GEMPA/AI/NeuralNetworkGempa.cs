namespace GEMPA.Services;

public class NeuralNetwork
{
    private double wGempa = 0.4;
    private double wApi = 0.5;
    private double wSuhu = 0.3;

    public double FeedForward(
        double gempa,
        double api,
        double suhu)
    {
        double sum =
            (gempa * wGempa) +
            (api * wApi) +
            (suhu * wSuhu);

        return 1.0 /
               (1.0 + Math.Exp(-sum));
    }

    public void BackPropagation(
        double output,
        double target,
        double learningRate = 0.1)
    {
        double error = target - output;

        wGempa += learningRate * error;
        wApi += learningRate * error;
        wSuhu += learningRate * error;
    }
}