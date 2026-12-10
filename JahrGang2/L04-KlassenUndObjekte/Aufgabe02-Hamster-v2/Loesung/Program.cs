using System.Text;

Console.OutputEncoding = Encoding.UTF8;

// Seedlings: die Position kommt über den Konstruktor
Seedling s1 = new Seedling((1, 5));
Seedling s2 = new Seedling((1, 2));
Seedling s3 = new Seedling((4, 2));
Seedling s4 = new Seedling((4, 7));
Seedling s5 = new Seedling((4, 0));
Seedling s6 = new Seedling((7, 8));
Seedling s7 = new Seedling((7, 3));
Seedling s8 = new Seedling((9, 9));

// Data Hiding: eine ungültige Position wird vom set ignoriert
s8.Position = (20, 20);
Console.WriteLine($"s8 liegt auf {s8.Position}");
Console.WriteLine();

Seedling[] seedlings = { s1, s2, s3, s4, s5, s6, s7, s8 };

// Jeder Hamster startet auf einem Seedling und trägt ihn schon herum
Hamster[] hamsters =
{
    new Hamster((1, 5), s1),
    new Hamster((4, 2), s3),
    new Hamster((7, 8), s6)
};

Plane plane = new Plane(hamsters, seedlings);

// Jeder Hamster bekommt sein Spielfeld (hat-Beziehung)
foreach (Hamster hamster in hamsters)
{
    hamster.Plane = plane;
}

// Hash-IDs zum Vergleichen
Console.WriteLine($"s2 hat die Hash-ID {s2.GetHashCode()}");
Console.WriteLine($"hamsters hat die Hash-ID {hamsters.GetHashCode()}");
Console.WriteLine($"plane.Hamsters hat die Hash-ID {plane.Hamsters.GetHashCode()}");
Console.WriteLine();

while (true)
{
    plane.Simulate();
    Thread.Sleep(1000);
}
