using System.Text;

Console.OutputEncoding = Encoding.UTF8;

// Seedlings haben keinen Konstruktor -> Position über die Property setzen
Seedling s1 = new Seedling();
s1.Position = (1, 5);
Seedling s2 = new Seedling();
s2.Position = (1, 2);
Seedling s3 = new Seedling();
s3.Position = (4, 2);
Seedling s4 = new Seedling();
s4.Position = (4, 7);
Seedling s5 = new Seedling();
s5.Position = (4, 0);
Seedling s6 = new Seedling();
s6.Position = (7, 8);
Seedling s7 = new Seedling();
s7.Position = (7, 3);
Seedling s8 = new Seedling();
s8.Position = (9, 9);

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
