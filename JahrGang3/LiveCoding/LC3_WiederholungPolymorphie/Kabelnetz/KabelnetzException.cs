// Schritt 8: gemeinsame Basisklasse aller Fehler im Kabelnetz.
// catch (KabelnetzException) fängt JEDE Unterklasse – ein catch-Block passt für alle.
public abstract class KabelnetzException : Exception
{
    protected KabelnetzException(string nachricht) : base(nachricht)
    {
    }
}
