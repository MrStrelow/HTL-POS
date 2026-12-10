// Abstrakte Klasse: gemeinsamer ZUSTAND und gemeinsamer CODE für alle Geräte im Netz.
// Von Netzgeraet selbst gibt es keine Objekte – nur von den Unterklassen Switch und Laptop.
public abstract class Netzgeraet : IHatPosition
{
    public string Name { get; }
    public Position Position { get; }

    // protected: nur die Unterklassen rufen ihn auf (mit base(...))
    protected Netzgeraet(string name, Position position)
    {
        Name = name;
        Position = position;
    }

    // jede Unterklasse MUSS sagen, was sie ist
    public abstract string Art { get; }

    // gemeinsamer Code: einmal geschrieben, gilt für alle Unterklassen
    public string Steckbrief()
    {
        return $"{Art,-7} {Name,-12} ({Position.X,3}|{Position.Y,3})";
    }
}
