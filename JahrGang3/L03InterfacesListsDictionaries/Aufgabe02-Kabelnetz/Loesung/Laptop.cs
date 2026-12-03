// Ein Laptop ist kein Switch – hat aber auch eine Position.
public class Laptop : IHatPosition, IComparable<Laptop>
{
    public string Name { get; }
    public Position Position { get; }

    public Laptop(string name, Position position)
    {
        Name = name;
        Position = position;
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
