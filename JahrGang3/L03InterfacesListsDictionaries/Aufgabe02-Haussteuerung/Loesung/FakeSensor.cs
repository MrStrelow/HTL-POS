public class FakeSensor : ISensor            // nur zum Testen: wir bestimmen den Messwert selbst
{
    public double Wert { get; set; }
    public string Name { get { return "Fake"; } }
    public double Messen() { return Wert; }
}
