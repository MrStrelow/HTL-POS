// Schritt 4: generische Klasse = statische Polymorphie.
// EIN Bauplan für jeden Typ: Verzeichnis<Netzgeraet>, Verzeichnis<Switch> …
// where T : class        -> Finde darf null liefern
// where T : IHatPosition -> wir kennen Name und Position jedes Elements
public class Verzeichnis<T> where T : class, IHatPosition
{
    private Dictionary<string, T> _nachName;
    private Dictionary<Position, T> _nachPosition;

    public Verzeichnis(int kapazitaet = 16)
    {
        _nachName = new Dictionary<string, T>(kapazitaet);
        _nachPosition = new Dictionary<Position, T>(kapazitaet);
    }

    public bool Hinzufuegen(T neu)
    {
        throw new NotImplementedException();
    }

    public T? Finde(string name)
    {
        throw new NotImplementedException();
    }

    public T? An(Position position)
    {
        throw new NotImplementedException();
    }

    public bool Entfernen(string name)
    {
        throw new NotImplementedException();
    }

    public List<T> Alle()
    {
        throw new NotImplementedException();
    }
}
