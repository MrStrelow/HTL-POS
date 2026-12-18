// Schritt 10: ein Fake für Unit Tests.
// Weil das Kabelnetz nur IDistanz kennt, kann ein Test DIESE Klasse hineingeben:
// jede Distanz ist _wert, und Aufrufe zählt mit, wie oft gemessen wurde.
public class FakeDistanz : IDistanz
{
    private double _wert;

    public string Name { get { return "Fake"; } }
    public int Aufrufe { get; private set; }

    public FakeDistanz(double wert)
    {
        _wert = wert;
        Aufrufe = 0;
    }

    public double Berechnen(Position a, Position b)
    {
        throw new NotImplementedException();
    }
}
