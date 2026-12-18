// Schritt 5a: Vergleicher MIT Zustand (Ziel und Messart kommen über den Konstruktor).
// IComparer<IHatPosition>: IComparer<in T> ist kontravariant
//  -> derselbe Vergleicher sortiert List<Switch> UND List<Laptop> (Schritt 7)
public class NachDistanzZu : IComparer<IHatPosition>
{
    private Position _ziel;
    private IDistanz _distanz;

    public NachDistanzZu(Position ziel, IDistanz distanz)
    {
        _ziel = ziel;
        _distanz = distanz;
    }

    public int Compare(IHatPosition? a, IHatPosition? b)
    {
        throw new NotImplementedException();
    }
}
