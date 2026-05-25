public class MilesToKmConverter
{
    public virtual double MilesToKmFactor { get {return 1.609;} }

    public double MilesToKm(double miles)
    {
        return this.MilesToKmFactor * miles;
    }
}

public class NauticalMilesToKmConverter : MilesToKmConverter
{
    public override double MilesToKmFactor { get { return 1.852; } }
}