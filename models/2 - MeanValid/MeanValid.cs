    public class MeanValid
    {

    // 2 - C# — Corrigir bugs: WeightedAverage
    // O método deve lançar ArgumentException para argumentos inválidos (null, tamanhos diferentes, etc.).
    // Exemplo: numbers={3,6}, weights={4,2} → (3×4 + 6×2) / (4+2) = 4.0
    // Código original (com bugs):
    public static double Mean(IList<int> numbers, IList<int> weights)
    {
        int total = 0;
        int totalWeights = 0;

        for (int i = 0; i < numbers.Count; i++)
        {
            total += numbers[i] * weights[i];
            totalWeights += weights[i];
        }
        return (double)total / totalWeights;
    }

    //Código com validações
    public static double MeanValidated(IList<int> numbers, IList<int> weights)
    {
        if (numbers == null || weights == null)
            throw new ArgumentException("Os argumentos não podem ser nulos.");
        
        if (numbers.Count != weights.Count)
            throw new ArgumentException("Os argumentos devem ter o mesmo tamanho.");

        if (numbers.Count == 0)
            throw new ArgumentException("Os argumentos não podem estar vazios.");

        long total = 0;
        long totalWeights = 0;

        for (int i = 0; i < numbers.Count; i++)
        {
            if (weights[i] < 0)
                throw new ArgumentException("Os pesos não podem ser negativos.");

            total += (long)numbers[i] * weights[i];
            totalWeights += weights[i];
        }

        var result = (double)total / totalWeights;

        Console.WriteLine(total + " / " + totalWeights + " = " + result);

        return result;
    }      
    }