public class Binaerumwandlung
{
    static void Main(string[] args)
    {
        // Deklarationen
        int ganzzahl, rest, bit, maxstellen, stellen;
        double zahl, nachkomma;
        string binaerganz, binaerkomma;

        // Initialisierungen
        binaerganz = "";
        binaerkomma = "";
        stellen = 0;

        // Lies
        Console.Write("Bitte geben Sie eine positive Zahl ein: ");
        zahl = double.Parse(Console.ReadLine());
        Console.Write("Wie viele Nachkommastellen höchstens? ");
        maxstellen = int.Parse(Console.ReadLine());

        if (zahl >= 0)
        {
            // Zahl in Vorkomma- und Nachkommateil zerlegen
            ganzzahl = (int)zahl;
            nachkomma = zahl - ganzzahl;

            // Teil 1: Vorkommastellen
            // Wiederhole, bis die Zahl 0 ist: durch 2 teilen, der Rest ist das Bit
            if (ganzzahl == 0)
            {
                binaerganz = "0";
            }
            while (ganzzahl > 0)
            {
                rest = ganzzahl % 2;
                Console.WriteLine($"{ganzzahl} : 2 = {ganzzahl / 2} Rest {rest}");
                binaerganz = rest + binaerganz;
                ganzzahl = ganzzahl / 2;
            }

            // Teil 2: Nachkommastellen
            // Wiederhole, bis nichts mehr übrig ist oder genug Stellen berechnet sind:
            // mal 2 nehmen, die Einerstelle ist das Bit
            while (nachkomma > 0 && stellen < maxstellen)
            {
                Console.Write($"{nachkomma} * 2 = ");
                nachkomma = nachkomma * 2;
                bit = (int)nachkomma;
                Console.WriteLine($"{nachkomma} -> Bit {bit}");
                binaerkomma = binaerkomma + bit;
                nachkomma = nachkomma - bit;
                stellen = stellen + 1;
            }

            if (binaerkomma == "")
            {
                Console.WriteLine($"{zahl} = {binaerganz} (binär)");
            }
            else
            {
                Console.WriteLine($"{zahl} = {binaerganz},{binaerkomma} (binär)");
            }
            if (nachkomma > 0)
            {
                Console.WriteLine($"Nach {maxstellen} Nachkommastellen abgebrochen - das Ergebnis ist nicht exakt.");
            }
        }
        else
        {
            Console.WriteLine("Bitte nur positive Zahlen eingeben.");
        }
    }
}
