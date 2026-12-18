// Schritt 2: abstrakte Klasse = gemeinsamer Zustand und gemeinsamer Code.
// Switch und Laptop SIND Netzgeräte (ist-ein-Beziehung).
// new Netzgeraet(...) geht nicht (CS0144) – es gibt nur Switches und Laptops.
// Schritt 5b: IComparable<Netzgeraet> -> natürliche Ordnung nach MAC-Adresse,
//             EINMAL geschrieben, gilt für Switch UND Laptop (und jedes neue Gerät).
public abstract class Netzgeraet : IHatPosition, IComparable<Netzgeraet>
{
    public string Name { get; }
    // jedes Netzgerät hat immer eine MAC-Adresse -> Pflicht im Konstruktor
    public string Mac { get; }
    public Position Position { get; }

    // jede Unterklasse MUSS sagen, was sie ist -> override
    public abstract string Art { get; }

    // protected: nur Unterklassen rufen ihn mit base(...) auf
    protected Netzgeraet(string name, string mac, Position position)
    {
        Name = name;
        Mac = mac;
        Position = position;
    }

    // einmal geschrieben, gilt für alle Unterklassen
    public string Steckbrief()
    {
        throw new NotImplementedException();
    }

    // Schritt 5b: vergleicht nach Mac – ein Switch kann mit einem Laptop verglichen werden
    public int CompareTo(Netzgeraet? other)
    {
        throw new NotImplementedException();
    }
}
