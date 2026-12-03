public class Heizung
{
    private Thermometer _sensor = new Thermometer();   // die Heizung erzeugt ihren Sensor SELBST

    public bool SollHeizen(double grenze = 20)
    {
        return _sensor.Messen() < grenze;
    }
}
