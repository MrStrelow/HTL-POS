// Das Kabelnetz kennt nur Verträge (IDistanz, IComparer, IDisposable) und Baupläne (Verzeichnis<T>).
// Neue Messart, neuer Vergleicher, neues Gerät -> Kabelnetz bleibt, wie es ist.
public class Kabelnetz
{
    // Schritt 3: hat-Beziehung zu einem Interface -> die Messart kommt von außen (DI)
    private IDistanz _distanz;

    // Schritt 4: EIN Verzeichnis für ALLE Geräte – Switch, Laptop, Drucker …
    // Neues Gerät -> nur class Drucker : Netzgeraet, das Kabelnetz bleibt gleich.
    public Verzeichnis<Netzgeraet> Geraete { get; }

    public Kabelnetz(IDistanz distanz)
    {
        _distanz = distanz;
        Geraete = new Verzeichnis<Netzgeraet>();
    }

    // Schritt 3: das Kabelnetz fragt nicht WELCHE Messart – es sagt nur: Berechnen!
    public double Kabellaenge(Switch a, Switch b)
    {
        throw new NotImplementedException();
    }

    // Schritt 5a: EINE Methode, beliebig viele Ordnungen (IComparer)
    // Schritt 5b: Vergleicher optional – null -> CompareTo von Netzgeraet (nach Mac)
    // ⚠️ Nur Switches haben Kabel: aus Geraete die Switches heraussuchen -> braucht if (g is Switch s).
    //    Ohne if: später mit LINQ (OfType<Switch>()) oder dem Visitor-Muster.
    public List<Switch> Sortiert(IComparer<Switch>? vergleicher = null)
    {
        throw new NotImplementedException();
    }

    // Schritt 6: generische Methode für Switches UND Laptops
    // IComparable<T> ist erfüllt: Switch ist IComparable<Netzgeraet> und IComparable<in T> ist kontravariant
    public T? NaechstesVon<T>(IEnumerable<T> kandidaten, IHatPosition ziel) where T : class, IHatPosition, IComparable<T>
    {
        throw new NotImplementedException();
    }

    // Schritt 7: IEnumerable<out T> ist kovariant -> List<Switch> und List<Laptop> passen hinein
    public List<string> Steckbriefe(IEnumerable<Netzgeraet> geraete)
    {
        throw new NotImplementedException();
    }

    // Schritt 8: wirft SwitchNichtGefundenException oder KeinKabelException
    // ⚠️ Finde liefert ein Netzgeraet – ist es ein Switch? -> braucht if (g is Switch s).
    //    Ohne if: später mit LINQ oder dem Visitor-Muster.
    public double Routenlaenge(List<string> route)
    {
        throw new NotImplementedException();
    }

    // Schritt 9: das Protokoll gibt seine Datei mit Dispose() frei (using)
    public void Exportieren(Protokoll protokoll)
    {
        throw new NotImplementedException();
    }
}
