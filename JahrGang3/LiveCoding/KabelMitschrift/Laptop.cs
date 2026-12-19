// Schritt 2: Ein Laptop IST ein Netzgeraet – aber kein Switch.
// Vergleichbar ist er schon über Netzgeraet (IComparable<Netzgeraet>, Schritt 5b).
public class Laptop : Netzgeraet
{
    public override string Art { get { return "Laptop"; } }

    public Laptop(string name, string mac, Position position) : base(name, mac, position)
    {
    }
}
