Wetterstation station = new Wetterstation();
station.Hinzufuegen(new Messung("Innsbruck", 24.5, 0));
station.Hinzufuegen(new Messung("Wien", 18.0, 3.2));
station.Hinzufuegen(new Messung("Graz", 21.0, 0.5));
station.Hinzufuegen(new Messung("Bregenz", 15.5, 7.0));

// 1) Methode als Wert übergeben (Methodengruppe)
Console.WriteLine("--- warm (ab 20 °C) ---");
station.FuerAlle(IstWarm, Ausgeben);

// 2) Lambda statt eigener Klasse
Console.WriteLine("--- Regen ---");
station.FuerAlle(m => m.RegenMm > 0, Ausgeben);

// 3) "warm UND Regen" – keine neue Klasse nötig
Console.WriteLine("--- warm und Regen ---");
station.FuerAlle(m => IstWarm(m) && m.RegenMm > 0, Ausgeben);

// 4) Funktion in einer Variable speichern
Func<Messung, bool> frostig = m => m.Temperatur < 0;
Console.WriteLine($"Frost-Messungen: {station.Filtern(frostig).Count}");

// 5) andere Aktion: nur den Ort ausgeben
Console.WriteLine("--- Orte mit Regen ---");
station.FuerAlle(m => m.RegenMm > 0, m => Console.WriteLine(m.Ort));

static bool IstWarm(Messung m)
{
    return m.Temperatur >= 20;
}

static void Ausgeben(Messung m)
{
    Console.WriteLine(m);
}
