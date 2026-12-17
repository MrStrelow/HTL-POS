// Das Spielfeld kennt alle Hamster und alle Seedlings.
class Plane
{
    // #################### Zustand ####################
    // Zustand -> umgesetzt mit Feldern
    // (keine)

    // Zustand -> umgesetzt mit Eigenschaften (von außen wie ein Feld, drinnen get/set)
    public int Size { get; private set; }               // Variante 3: die Größe des Spielfelds, ändern nur die Klasse

    // hat-Beziehung -> umgesetzt mit Feldern oder Eigenschaften, deren Typ eine eigene Klasse ist (Linie im Klassendiagramm)
    public Hamster[] Hamsters { get; private set; }     // Variante 3: ändern nur die Klasse
    public Seedling[] Seedlings { get; private set; }   // Variante 3: ändern nur die Klasse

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
