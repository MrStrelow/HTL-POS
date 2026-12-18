// Schritt 3: Hops – jedes Kabel zählt gleich viel (Standard: 1 Sprung)
public class Hops : IDistanz
{
    private double _wert;

    public string Name { get { return "Hops"; } }

    public Hops(double wert = 1)
    {
        _wert = wert;
    }

    public double Berechnen(Position a, Position b)
    {
        throw new NotImplementedException();
    }
}
