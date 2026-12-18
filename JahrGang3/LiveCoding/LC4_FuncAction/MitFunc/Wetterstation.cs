public class Wetterstation
{
    private List<Messung> _messungen;

    public Wetterstation()
    {
        _messungen = new List<Messung>();
    }

    public void Hinzufuegen(Messung m)
    {
        _messungen.Add(m);
    }

    // Func<Messung, bool>: bekommt eine Messung, liefert true/false.
    public List<Messung> Filtern(Func<Messung, bool> filter)
    {
        List<Messung> ergebnis = new List<Messung>();
        foreach (Messung m in _messungen)
        {
            if (filter(m))
            {
                ergebnis.Add(m);
            }
        }
        return ergebnis;
    }

    // Action<Messung>: bekommt eine Messung, liefert nichts (void).
    public void FuerAlle(Func<Messung, bool> filter, Action<Messung> aktion)
    {
        foreach (Messung m in Filtern(filter))
        {
            aktion(m);
        }
    }
}
