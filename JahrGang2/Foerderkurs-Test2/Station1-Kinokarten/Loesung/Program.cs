using System.Text;

Console.OutputEncoding = Encoding.UTF8;

// Kinokarten-Codes, so wie sie an der Kassa eingetippt wurden
string[] codes = { " r05-p12 ", "R1-P3", "r7p4", "rx-p2", "  R10-p08" };

int kartenNummer = 0;
foreach (string code in codes)
{
    kartenNummer++;
    string sauber = Saeubere(code);
    string[] teile = sauber.Split('-');

    // Guard ❌: ohne '-' gibt es keine zwei Teile
    if (teile.Length != 2)
    {
        Console.WriteLine($"⚠️ Karte {kartenNummer}: \"{sauber}\" hat kein '-'");
        continue;
    }

    int reihe = LeseZahl(teile[0], 'R');
    int platz = LeseZahl(teile[1], 'P');

    // Guard ❌: LeseZahl meldet einen Fehler mit -1
    if (reihe < 0 || platz < 0)
    {
        Console.WriteLine($"⚠️ Karte {kartenNummer}: \"{sauber}\" ist ungültig");
        continue;
    }

    // gewünschter Zustand ✅
    Console.WriteLine($"Karte {kartenNummer}: {FormatiereKarte(reihe, platz)}");
}

// " r05-p12 " -> "R05-P12"
string Saeubere(string code)
{
    string sauber = code.Trim();
    sauber = sauber.ToUpper();
    return sauber;
}

// "R05" mit buchstabe 'R' -> 5, bei einem Fehler -1
int LeseZahl(string teil, char buchstabe)
{
    // Guard ❌: falscher Buchstabe am Anfang
    if (!teil.StartsWith(buchstabe))
    {
        return -1;
    }

    string zahlText = teil.Substring(1);

    // Guard ❌: nach dem Buchstaben steht keine Zahl
    if (!int.TryParse(zahlText, out int zahl))
    {
        return -1;
    }

    // gewünschter Zustand ✅
    return zahl;
}

// 5, 12 -> "Reihe  5 | Platz 12"
string FormatiereKarte(int reihe, int platz, int breite = 2)
{
    string reiheText = reihe.ToString().PadLeft(breite);
    string platzText = platz.ToString().PadLeft(breite);
    return $"Reihe {reiheText} | Platz {platzText}";
}
