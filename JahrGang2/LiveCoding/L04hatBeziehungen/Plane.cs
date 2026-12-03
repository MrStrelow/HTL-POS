class Plane
{
    // Zustand: Felder
    public int _groesse;

    // Zustand: Felder -> hat-Beziehung
    public Hamster[] _hamsters;
    public Seedling[] _seedlings;

    // Verhalten: Methoden -> Konstruktoren
    public Plane(Hamster[] hamsters, Seedling[] seedlings)
    {
        _hamsters = hamsters;
        _seedlings = seedlings;
        _groesse = 10;
    }
    
    // Verhalten: Methoden
    public void Print()
    {

    }

    public void Simulate()
    {

    }
}