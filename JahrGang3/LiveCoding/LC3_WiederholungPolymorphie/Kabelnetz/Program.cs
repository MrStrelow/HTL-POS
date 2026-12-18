using System.Text;

Console.OutputEncoding = Encoding.UTF8;

// Heute bauen wir nur die STRUKTUR (das Klassendiagramm). Die Methoden werfen noch NotImplementedException.
// Darum ruft dieses Programm nur Konstruktoren und Properties auf.
// Kompiliert es, passen die Typen zusammen – genau das prüft der Compiler für uns.

// ---------- Schritt 1: Position und IHatPosition ----------
Console.WriteLine("--- Schritt 1 ---");
Position ost = new Position(30, 40);
Console.WriteLine(ost == new Position(30, 40));                       // record: gleiche Werte -> gleich

// ---------- Schritt 2: Netzgeraet (abstrakt), Switch, Laptop ----------
Console.WriteLine("--- Schritt 2 ---");
List<Netzgeraet> geraete = new List<Netzgeraet>
{
    new Switch("Server", "00:1A:2B:00:00:01", new Position(0, 0)),
    new Laptop("Laptop Anna", "3C:22:FB:00:00:07", new Position(25, 35))
};
foreach (Netzgeraet g in geraete)
{
    Console.WriteLine($"{g.Name} ist ein {g.Art} (MAC {g.Mac})");      // jedes Objekt antwortet auf seine Art
}
// Netzgeraet irgendwas = new Netzgeraet("X", "00:00:00:00:00:00", ost); // CS0144: abstrakt -> kein new

// ---------- Schritt 3: IDistanz und Dependency Injection ----------
Console.WriteLine("--- Schritt 3 ---");
List<IDistanz> messarten = new List<IDistanz> { new Luftlinie(), new Kabelkanal(), new Hops() };
foreach (IDistanz messart in messarten)
{
    Kabelnetz n = new Kabelnetz(messart);                              // Composition Root: HIER wird entschieden
    Console.WriteLine($"Kabelnetz misst mit {messart.Name}");
}
Kabelnetz netz = new Kabelnetz(new Luftlinie());

// ---------- Schritt 4: Verzeichnis<T> ----------
Console.WriteLine("--- Schritt 4 ---");
Verzeichnis<Netzgeraet> alle = netz.Geraete;                          // Switch, Laptop, Drucker … alle in EINEM Verzeichnis
Verzeichnis<Switch> nurSwitchVerzeichnis = new Verzeichnis<Switch>();  // derselbe Bauplan, anderer Typ
Console.WriteLine("Verzeichnis<Netzgeraet> und Verzeichnis<Switch>: ein Bauplan, viele Typen");
// Verzeichnis<Position> falsch = new Verzeichnis<Position>();         // CS0311: Position ist kein IHatPosition

// ---------- Schritt 5a: IComparer ----------
Console.WriteLine("--- Schritt 5a ---");
IComparer<Switch> nachKabel = new NachAnzahlKabel();
IComparer<IHatPosition> nachDistanz = new NachDistanzZu(ost, new Luftlinie());
Console.WriteLine("Zwei Vergleicher: NachAnzahlKabel und NachDistanzZu");

// ---------- Schritt 5b: IComparable ----------
Console.WriteLine("--- Schritt 5b ---");
IComparable<Netzgeraet> vergleichbar = geraete[0];                    // Switch und Laptop sind über Netzgeraet vergleichbar
Console.WriteLine("Switch und Laptop vergleichbar nach Mac: geraete.Sort() ginge");

// ---------- Schritt 6: generische Methode ----------
Console.WriteLine("--- Schritt 6 ---");
IComparable<Switch> alsSwitch = new Switch("Labor", "00:1A:2B:00:00:02", new Position(30, 0));   // IComparable<Netzgeraet> passt als IComparable<Switch> (in T)
IComparable<Laptop> alsLaptop = new Laptop("Laptop Ben", "3C:22:FB:00:00:08", new Position(10, 10));
Console.WriteLine("Switch und Laptop erfüllen: class, IHatPosition, IComparable<T>");
// netz.NaechstesVon(new List<Position> { ost }, geraete[0]);         // CS0311: Position erfüllt das where nicht
// offene Frage aus Schritt 5a: passt NachDistanzZu in Sortiert(IComparer<Switch>)? Ja – IComparer<in T>
List<IComparer<Switch>> vergleicher = new List<IComparer<Switch>>
{
    nachKabel,
    nachDistanz                                                        // IComparer<IHatPosition> passt als IComparer<Switch> (in T)
};
Console.WriteLine($"{vergleicher.Count} Vergleicher für netz.Sortiert(...)");

// ---------- Schritt 7: Kovarianz ----------
Console.WriteLine("--- Schritt 7 ---");
List<Switch> nurSwitches = new List<Switch> { new Switch("West", "00:1A:2B:00:00:03", new Position(0, 20)) };
IEnumerable<Netzgeraet> alsGeraete = nurSwitches;                     // IEnumerable<out T>: Switch -> Netzgeraet erlaubt
Console.WriteLine("List<Switch> passt in Steckbriefe(IEnumerable<Netzgeraet>)");
// List<Netzgeraet> alsListe = nurSwitches;                            // CS0029: List<T> ist invariant

// ---------- Schritt 8: eigene Exceptions ----------
Console.WriteLine("--- Schritt 8 ---");
List<KabelnetzException> fehler = new List<KabelnetzException>
{
    new SwitchNichtGefundenException("Keller"),
    new KeinKabelException("West", "Ost")
};
foreach (KabelnetzException ex in fehler)
{
    Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
}

// ---------- Schritt 9: IDisposable ----------
Console.WriteLine("--- Schritt 9 ---");
Console.WriteLine("Protokoll ist ein IDisposable -> passt in using (...)");
// läuft erst, wenn Schreiben, Exportieren und Dispose ausprogrammiert sind:
// using (Protokoll protokoll = new Protokoll("kabelnetz.txt"))
// {
//     netz.Exportieren(protokoll);
// }

// ---------- Schritt 10: FakeDistanz für Tests ----------
Console.WriteLine("--- Schritt 10 ---");
FakeDistanz fake = new FakeDistanz(10);
Kabelnetz testNetz = new Kabelnetz(fake);
Console.WriteLine($"Testnetz misst mit {fake.Name}, bisher {fake.Aufrufe} Aufrufe");
