// Eigene Exception: ein Preis ist kleiner oder gleich 0.
public class PreisUngueltigException : Exception
{
    public string Artikel { get; }

    public PreisUngueltigException(string artikel, double preis)
        : base($"Preis {preis} für {artikel} ist ungültig")
    {
        Artikel = artikel;
    }
}
