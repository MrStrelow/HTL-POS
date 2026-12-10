// Ein Laptop IST ein Netzgeraet – aber kein Switch.
public class Laptop : Netzgeraet, IComparable<Laptop>
{
    public override string Art { get { return "Laptop"; } }

    public Laptop(string name, Position position) : base(name, position)
    {
    }

    // natürliche Ordnung: nach Name
    public int CompareTo(Laptop? other)
    {
        if (other == null)
        {
            return 1;
        }
        return string.Compare(Name, other.Name);
    }
}
