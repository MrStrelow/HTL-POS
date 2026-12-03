public class Thermometer : ISensor
{
    public string Name { get { return "Thermometer"; } }
    public double Messen() { return 21.5; }
}
