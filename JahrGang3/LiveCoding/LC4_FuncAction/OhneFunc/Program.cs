Wetterstation station = new Wetterstation();
station.Hinzufuegen(new Messung("Innsbruck", 24.5, 0));
station.Hinzufuegen(new Messung("Wien", 18.0, 3.2));
station.Hinzufuegen(new Messung("Graz", 21.0, 0.5));
station.Hinzufuegen(new Messung("Bregenz", 15.5, 7.0));

Console.WriteLine("--- warm (ab 20 °C) ---");
foreach (Messung m in station.Filtern(new NurWarm()))
{
    Console.WriteLine(m);
}

Console.WriteLine("--- Regen ---");
foreach (Messung m in station.Filtern(new NurRegen()))
{
    Console.WriteLine(m);
}

// Wunsch: "warm UND Regen" → schon wieder eine neue Klasse ...
