// Das Spielfeld kennt alle Hamster und alle Seedlings.
class Plane
{
    // #################### Zustand ####################
    // Zustand -> umgesetzt mit Feldern
    // (keine)

    // Zustand -> umgesetzt mit Eigenschaften (von außen wie ein Feld, drinnen get/set)
    public int Size { get; }                // Variante 5: die Größe des Spielfelds, nur lesen

    // hat-Beziehung -> umgesetzt mit Feldern oder Eigenschaften, deren Typ eine eigene Klasse ist (Linie im Klassendiagramm)
    public Hamster[] Hamsters { get; }      // Variante 5: nur lesen, gesetzt im Konstruktor
    public Seedling[] Seedlings { get; }    // Variante 5: nur lesen, gesetzt im Konstruktor

    // #################### Verhalten ####################
    // Startzustand -> umgesetzt mit dem Konstruktor
    public Plane(Hamster[] hamsters, Seedling[] seedlings, int size = 10)
    {
        Size = size;
        Hamsters = hamsters;
        Seedlings = seedlings;
    }

    // Verhalten -> umgesetzt mit Methoden
    public void Simulate()
    {
        foreach (Hamster hamster in Hamsters)
        {
            hamster.Move();
        }
        Print();
    }

    public void Print()
    {
        foreach (Hamster hamster in Hamsters)
        {
            Seedling seedling = hamster.CarriedSeedling;
            Console.WriteLine($"{hamster.Representation} {hamster.GetHashCode()} auf {hamster.Position} trägt {seedling.Representation} {seedling.GetHashCode()} herum");
        }
        Console.WriteLine();
    }

    // Verhalten nur für die Klasse selbst -> umgesetzt mit private Methoden
    // (keine)
}
