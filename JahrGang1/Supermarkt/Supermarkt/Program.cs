public class Supermarkt
{
    static void Main(string[] args)
    {
        // Deklarationen
        int anzahlkunden, kaufbetrag;
        double summeeinkauf, mineinkauf, minkunde, maxeinkauf, maxkunde, durchschnittlichereinkauf;
        
        // Initialisierungen
        mineinkauf = int.MaxValue;
        maxeinkauf = int.MinValue;
        anzahlkunden = 0;
        summeeinkauf = 0;
        minkunde = 0;
        maxkunde = 0;
        
        // Lies
        Console.Write("Bitte geben Sie den Kaufbetrag ein: ");
        kaufbetrag = int.Parse(Console.ReadLine());
        
        // Wiederhole, bis eine negative zahl eingegeben wird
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
            kaufbetrag = int.Parse(Console.ReadLine());
        }

        if (anzahlkunden > 0)
        {
            durchschnittlichereinkauf = summeeinkauf / anzahlkunden;
            Console.WriteLine($"Summe: {summeeinkauf}");
            Console.WriteLine($"Minimum: {mineinkauf} von Kunde {minkunde}");
            Console.WriteLine($"Maximum: {maxeinkauf} von Kunde {maxkunde}");
            Console.WriteLine($"Anzahl: {anzahlkunden}");
            Console.WriteLine($"Durchschnitt: {durchschnittlichereinkauf}");
        } 
        else
        {
            Console.WriteLine("Keine gültige Eingabe.");
        }
    }
}