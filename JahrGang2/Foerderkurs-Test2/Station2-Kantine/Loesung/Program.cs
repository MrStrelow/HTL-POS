using System.Text;

Console.OutputEncoding = Encoding.UTF8;

string eingabePfad = "../../../bestellungen.txt";
string ausgabePfad = "../../../rechnung.txt";

// Guard ❌: ohne Datei können wir nichts tun
if (!File.Exists(eingabePfad))
{
    Console.WriteLine("❌ bestellungen.txt nicht gefunden.");
    return;
}

string[] zeilen = File.ReadAllLines(eingabePfad);

// Wir wissen noch nicht, wie viele Zeilen gültig sind -> groß genug anlegen und mitzählen
string[] ausgabe = new string[zeilen.Length];
int anzahl = 0;
int gesamt = 0;

int zeilenNummer = 0;
foreach (string rohZeile in zeilen)
{
    zeilenNummer++;
    string zeile = rohZeile.Trim();

    // Guard ❌: Leerzeilen und Kommentare überspringen
    if (zeile.Length == 0 || zeile.StartsWith("#"))
    {
        continue;
    }

    string[] teile = zeile.Split(';');

    // Guard ❌: es müssen genau 4 Teile sein
    if (teile.Length != 4)
    {
        Console.WriteLine($"⚠️ Zeile {zeilenNummer}: {teile.Length} statt 4 Teile");
        continue;
    }

    string name = FormatiereName(teile[0]);
    int summe = BerechneSumme(teile[2], teile[3]);

    // Guard ❌: Anzahl oder Preis ist keine Zahl
    if (summe < 0)
    {
        Console.WriteLine($"⚠️ Zeile {zeilenNummer}: ungültige Zahl bei {name}");
        continue;
    }

    // gewünschter Zustand ✅
    ausgabe[anzahl] = FormatiereZeile(name, teile[1], summe);
    anzahl++;
    gesamt += summe;
}

// Nur die befüllten Zeilen + Gesamtsumme in ein neues Array (for: zwei Arrays mit demselben Index)
string[] rechnung = new string[anzahl + 1];
for (int i = 0; i < anzahl; i++)
{
    rechnung[i] = ausgabe[i];
}
rechnung[anzahl] = FormatiereZeile("Gesamt", "", gesamt);

File.WriteAllLines(ausgabePfad, rechnung);

Console.WriteLine();
foreach (string z in rechnung)
{
    Console.WriteLine(z);
}

// "  anna " -> "Anna"
string FormatiereName(string name)
{
    string sauber = name.Trim();

    // Guard ❌: leerer Name -> Substring(0, 1) würde abstürzen
    if (sauber.Length == 0)
    {
        return "";
    }

    // gewünschter Zustand ✅
    string erster = sauber.Substring(0, 1).ToUpper();
    string rest = sauber.Substring(1).ToLower();
    return erster + rest;
}

// " 2 ", " 8 " -> 16, bei einem Fehler -1
int BerechneSumme(string anzahlText, string preisText)
{
    // Guard ❌: Anzahl ist keine Zahl
    if (!int.TryParse(anzahlText.Trim(), out int stueck))
    {
        return -1;
    }

    // Guard ❌: Preis ist keine Zahl
    if (!int.TryParse(preisText.Trim(), out int preis))
    {
        return -1;
    }

    // gewünschter Zustand ✅
    return stueck * preis;
}

// "Anna", " Schnitzel ", 16 -> "Anna      Schnitzel    16 €"
string FormatiereZeile(string name, string gericht, int summe, int breite = 10)
{
    string nameSpalte = name.PadRight(breite);
    string gerichtSpalte = gericht.Trim().PadRight(breite);
    string summeSpalte = summe.ToString().PadLeft(4);
    return nameSpalte + gerichtSpalte + summeSpalte + " €";
}
