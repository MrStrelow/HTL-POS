using System.Text;

Console.OutputEncoding = Encoding.UTF8;

// Die Drohne fliegt in einem Gitter von start nach ziel. (0|0) ist oben links.
(int x, int y) start = (1, 2);
(int x, int y) ziel = (10, 5);

double distanz = Distanz(start, ziel);
Console.WriteLine($"Luftlinie: {distanz:F2} Felder");

Console.WriteLine($"ohne Cast: {(ziel.y - start.y) / (ziel.x - start.x)}");
double k = Steigung(start, ziel);
Console.WriteLine($"Steigung k: {k}");

Console.Write("Wegpunkte:");
for (int x = start.x; x <= ziel.x; x++)
{
    Console.Write($" ({x}|{Fx(x, start, k)})");
}
Console.WriteLine();

(int x, int y) landung = Verschiebe(ziel);
Console.WriteLine($"ziel: {ziel}, landung: {landung}");

(int x, int y) parkplatz = Verschiebe(ziel, dy: 2);
var (px, py) = parkplatz;
Console.WriteLine($"Parkplatz: x = {px}, y = {py}");
Console.WriteLine($"Landung == Parkplatz? {landung == parkplatz}");

// Luftlinie nach Pythagoras
double Distanz((int x, int y) a, (int x, int y) b)
{
    int dx = b.x - a.x;
    int dy = b.y - a.y;
    return Math.Sqrt(dx * dx + dy * dy);
}

// k = dy / dx – mit Typecast, sonst Ganzzahldivision
double Steigung((int x, int y) start, (int x, int y) ziel)
{
    int dx = ziel.x - start.x;
    int dy = ziel.y - start.y;

    // Guard ❌: senkrecht -> Division durch 0
    if (dx == 0)
    {
        return 0;
    }

    // gewünschter Zustand ✅
    return (double)dy / dx;
}

// f(x) = k · x, verschoben nach rechts um start.x und nach unten um start.y
int Fx(int x, (int x, int y) start, double k)
{
    int xVerschoben = x - start.x;
    int fx = start.y + (int)Math.Round(k * xVerschoben);
    return fx;
}

// Tuple ist ein Werttyp: p ist eine Kopie -> wir geben ein neues Tuple zurück
(int x, int y) Verschiebe((int x, int y) p, int dx = 1, int dy = 0)
{
    p.x += dx;
    p.y += dy;
    return p;
}
