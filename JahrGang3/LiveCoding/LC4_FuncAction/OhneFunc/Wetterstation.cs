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

    // Für jeden neuen Filter brauchen wir eine neue Klasse.
    public List<Messung> Filtern(IMessungFilter filter)
    {
        List<Messung> ergebnis = new List<Messung>();
        foreach (Messung m in _messungen)
        {
            if (filter.Passt(m))
            {
                ergebnis.Add(m);
            }
        }
        return ergebnis;
    }
}
