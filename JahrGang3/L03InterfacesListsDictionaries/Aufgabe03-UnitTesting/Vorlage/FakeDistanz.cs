// Fake: liefert immer denselben Wert – so wissen wir genau, was herauskommen muss
public class FakeDistanz : IDistanz
{
    public double Wert { get; set; }
    public string Name { get { return "Fake"; } }

    public double Berechnen(Position a, Position b)
    {
        // TODO Teil 1: einfach Wert liefern
        return 0;
    }
}
