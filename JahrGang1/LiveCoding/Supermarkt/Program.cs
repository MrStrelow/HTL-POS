public class Supermarkt
{
    static void Main(string[] args)
    {
        // Deklarationen
        int anzahlkunden, maxkunde, minkunde;
        double kaufbetrag, summeeinkauf, maxeinkauf, mineinkauf, durchschnittlichereinkauf;

        // Initialisierungen
        anzahlkunden = 0;
        summeeinkauf = 0;
        maxeinkauf = int.MinValue;
        mineinkauf = int.MaxValue;
        maxkunde = 0;
        minkunde = 0;

        // Lies
        Console.Write("Bitte geben Sie den Kaufbetrag ein: ");
        kaufbetrag = double.Parse(Console.ReadLine());

        // Wiederhole, bis eine negative Zahl eingegeben wird
        while (kaufbetrag >= 0)
        {
            anzahlkunden = anzahlkunden + 1;
            summeeinkauf = summeeinkauf + kaufbetrag;
            if (kaufbetrag > maxeinkauf)
            {
                maxeinkauf = kaufbetrag;
                maxkunde = anzahlkunden;
            }
            if (kaufbetrag < mineinkauf)
            {
                mineinkauf = kaufbetrag;
                minkunde = anzahlkunden;
            }
            Console.Write("Bitte geben Sie den Kaufbetrag ein: ");
            kaufbetrag = double.Parse(Console.ReadLine());
        }

        if (anzahlkunden > 0)
        {
            durchschnittlichereinkauf = summeeinkauf / anzahlkunden;
            Console.WriteLine($"Anzahl: {anzahlkunden}");
            Console.WriteLine($"Summe: {summeeinkauf}");
            Console.WriteLine($"Maximum: {maxeinkauf} von Kunde {maxkunde}");
            Console.WriteLine($"Minimum: {mineinkauf} von Kunde {minkunde}");
            Console.WriteLine($"Durchschnitt: {Math.Round(durchschnittlichereinkauf, 2)}");
        }
        else
        {
            Console.WriteLine("Keine gültige Eingabe.");
        }
    }
}
