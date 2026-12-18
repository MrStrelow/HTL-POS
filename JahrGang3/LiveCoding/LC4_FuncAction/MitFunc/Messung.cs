public class Messung
{
    private string _ort;
    private double _temperatur;
    private double _regenMm;

    public string Ort { get { return _ort; } }
    public double Temperatur { get { return _temperatur; } }
    public double RegenMm { get { return _regenMm; } }

    public Messung(string ort, double temperatur, double regenMm)
    {
        _ort = ort;
        _temperatur = temperatur;
        _regenMm = regenMm;
    }

    public override string ToString()
    {
        return $"{_ort,-10} {_temperatur,5:F1} °C {_regenMm,5:F1} mm";
    }
}
