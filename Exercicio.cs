static class Exercicio
{
    public static void Executar()
    {
        // 1 - Herança e Polimorfismo
        //a) new NauticalMilesToKmConverter().MilesToKm(1) → retornará 1.852
        //b) ((NauticalMilesToKmConverter)new MilesToKmConverter()).MilesToKm(1) → retornará 1.852
        //c) new MilesToKmConverter().MilesToKm(1) → retornará 1.60

        var a = new NauticalMilesToKmConverter().MilesToKm(1);
        
        // var b = ((NauticalMilesToKmConverter)new MilesToKmConverter()).MilesToKm(1);
        //Cast Proibido em tempo de execução
        //Isso viola a regra fundamental de downcasting: um objeto só pode ser convertido para um tipo mais específico se ele realmente for aquele tipo em tempo de execução

        var c = new MilesToKmConverter().MilesToKm(1);

        Console.WriteLine("verdadeiro: " + a);
        // Console.WriteLine("falso' + b);
        Console.WriteLine("verdadeiro: " + c);

        // 2 - C# — Corrigir bugs: WeightedAverage
        var mean = MeanValid.Mean([3, 6], [4, 2]);
        var meanValidated = MeanValid.MeanValidated([6, 3], [2, 4]);

        Console.WriteLine("Mean: " + mean);
        Console.WriteLine("Mean Validated: " + meanValidated);

        // 3 - C# — Languages
        var teacher = new LanguageTeacher();

        teacher.AddLanguageStudent("Inglês");
        teacher.AddLanguageStudent("Espanhol");
        teacher.AddLanguageTeacher("Francês");

        teacher.Teach("Francês");
    }
}