// ================= 1) Ohne Aufräumen: die Exception überspringt Dispose =================
Console.WriteLine("--- 1) ohne using ---");
try
{
    Kassabon bon = new Kassabon("bon1.txt");
    bon.Buchen("Semmel", 0.60);
    bon.Buchen("Milch", -1.29);      // wirft PreisUngueltigException
    bon.Abschliessen();              // wird übersprungen
    bon.Dispose();                   // wird übersprungen -> Datei bleibt offen!
}
catch (PreisUngueltigException e)
{
    Console.WriteLine("Fehler: " + e.Message);
}

try
{
    File.WriteAllText("bon1.txt", "neu");
    Console.WriteLine("bon1.txt überschrieben");
}
catch (IOException)
{
    Console.WriteLine("bon1.txt ist noch gesperrt – niemand hat sie geschlossen");
}

Console.WriteLine("Zeigen: bon1.txt im Explorer löschen oder umbenennen -> geht nicht.");
Console.WriteLine("        Im Editor öffnen -> leer, die Semmel steckt noch im Puffer.");
Console.WriteLine($"        Ordner: {Directory.GetCurrentDirectory()}");
Console.WriteLine("Enter drücken, um weiterzumachen ...");
Console.ReadLine();

// ================= 2) try / finally: Dispose läuft IMMER =================
Console.WriteLine("--- 2) try / finally ---");
try
{
    Kassabon bon = new Kassabon("bon2.txt");
    try
    {
        bon.Buchen("Semmel", 0.60);
        bon.Buchen("Milch", -1.29);
        bon.Abschliessen();
    }
    finally
    {
        bon.Dispose();               // läuft auch bei einer Exception
    }
}
catch (PreisUngueltigException e)
{
    Console.WriteLine("Fehler: " + e.Message);
}
Console.WriteLine("bon2.txt: " + File.ReadAllText("bon2.txt").Trim());

// ================= 3) using: dasselbe, kürzer =================
Console.WriteLine("--- 3) using ---");
try
{
    using (Kassabon bon = new Kassabon("bon3.txt"))
    {
        bon.Buchen("Semmel", 0.60);
        bon.Buchen("Milch", -1.29);
        bon.Abschliessen();
    }                                // hier ruft C# bon.Dispose() auf – auch bei einer Exception
}
catch (PreisUngueltigException e)
{
    Console.WriteLine("Fehler: " + e.Message + " (Artikel: " + e.Artikel + ")");
}
Console.WriteLine("bon3.txt: " + File.ReadAllText("bon3.txt").Trim());

// ================= 4) using ohne Fehler =================
Console.WriteLine("--- 4) using, alles gut ---");
using (Kassabon bon = new Kassabon("bon4.txt"))
{
    bon.Buchen("Semmel", 0.60);
    bon.Buchen("Milch", 1.29);
    bon.Abschliessen();
}
foreach (string zeile in File.ReadAllLines("bon4.txt"))
{
    Console.WriteLine("  " + zeile);
}
