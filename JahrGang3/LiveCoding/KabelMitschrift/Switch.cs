// Schritt 2: Ein Switch IST ein Netzgeraet und HAT Kabel zu anderen Switches.
// Vergleichbar ist er schon über Netzgeraet (IComparable<Netzgeraet>, Schritt 5b).
public class Switch : Netzgeraet
{
    private List<Switch> _nachbarn;

    // nach außen nur lesbar: niemand kann an Verbinden vorbei ein Kabel eintragen
    public IReadOnlyList<Switch> Nachbarn { get { return _nachbarn; } }

    public override string Art { get { return "Switch"; } }

    public Switch(string name, string mac, Position position) : base(name, mac, position)
    {
        _nachbarn = new List<Switch>();
    }

    public bool Verbinden(Switch anderer)
    {
        throw new NotImplementedException();
    }
}
