// Das Spielfeld kennt alle Hamster und alle Seedlings.
class Plane
{
    // Felder: der Zustand
    private Seedling[] _seedlings;    // hat-Beziehung

    // Properties: Zustand und Verhalten
    public Hamster[] Hamsters { get; }  // Variante 5: nur lesen, gesetzt im Konstruktor (hat-Beziehung)
    public int Size { get; } = 10;      // Variante 5: die Größe des Spielfelds, nur lesen

    // Konstruktor: der Startzustand
    public Plane(Hamster[] hamsters, Seedling[] seedlings)
    {
        Hamsters = hamsters;
        _seedlings = seedlings;
    }

    // Methoden: das Verhalten
    public void Simulate()
    {
        foreach (Hamster hamster in Hamsters)
        {
            hamster.Move();

            // steht der Hamster auf einem Seedling? -> tauschen: ab jetzt trägt er diesen herum
            foreach (Seedling seedling in _seedlings)
            {
                if (seedling.Position == hamster.Position)
                {
                    hamster.Take(seedling);
                }
            }
        }
        Print();
    }

    public void Print()
    {
        foreach (Hamster hamster in Hamsters)
        {
            Seedling seedling = hamster.Mouth;
            Console.WriteLine($"{hamster.Representation} {hamster.GetHashCode()} auf {hamster.Position} trägt {seedling.Representation} {seedling.GetHashCode()} herum");
        }
        Console.WriteLine();
    }
}
