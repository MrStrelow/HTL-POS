public class Heizung
{
    private ISensor _sensor;                              // kennt nur den Vertrag

    public Heizung(ISensor sensor) { _sensor = sensor; }  // Sensor kommt von AUSSEN

    public bool SollHeizen(double grenze = 20)
    {
        return _sensor.Messen() < grenze;
    }
}
