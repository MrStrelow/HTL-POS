public class ZahlenAuswerten
{
    static void Main(string[] args)
    {
        // Deklarationen
        int anzahl, gelesen, zahl, zehner, hunderter, dritteszahl, anzahlvierstellig, anzahldreistellig, summevierfach;
        bool vielfaches;

        // Initialisierungen
        gelesen = 0;
        dritteszahl = 0;
        anzahlvierstellig = 0;
        anzahldreistellig = 0;
        summevierfach = 0;

        // Lies die Anzahl
        Console.Write("Wie viele Zahlen wollen Sie eingeben? ");
        anzahl = int.Parse(Console.ReadLine());

        if (anzahl > 2)
        {
            // Wiederhole, bis alle Zahlen eingelesen sind
            while (gelesen < anzahl)
            {
                Console.Write("Bitte geben Sie eine Zahl ein: ");
                zahl = int.Parse(Console.ReadLine());
                gelesen = gelesen + 1;

                // 4-stellig und Zehnerstelle ist ein Vielfaches der Hunderterstelle
                if (zahl >= 1000 && zahl <= 9999)
                {
                    zehner = zahl / 10 % 10;
                    hunderter = zahl / 100 % 10;
                    if (hunderter == 0)
                    {
                        // Von 0 ist nur die 0 selbst ein Vielfaches
                        vielfaches = zehner == 0;
                    }
                    else
                    {
                        vielfaches = zehner % hunderter == 0;
                    }
                    if (vielfaches)
                    {
                        Console.WriteLine($"  -> {zahl}");
                        anzahlvierstellig = anzahlvierstellig + 1;
                    }
                }

                // Die dritte Zahl extra speichern
                if (gelesen == 3)
                {
                    dritteszahl = zahl;
                }

                // 3-stellig und nicht durch 3 teilbar
                if (zahl >= 100 && zahl <= 999 && zahl % 3 != 0)
                {
                    anzahldreistellig = anzahldreistellig + 1;
                }

                // 4-facher Wert mindestens 3-stellig und höchstens 5-stellig
                if (zahl * 4 >= 100 && zahl * 4 <= 99999)
                {
                    summevierfach = summevierfach + zahl;
                }
            }

            Console.WriteLine($"Anzahl 4-stellig (Zehner Vielfaches der Hunderter): {anzahlvierstellig}");
            Console.WriteLine($"Dritte Zahl: {dritteszahl}");
            Console.WriteLine($"Anzahl 3-stellig und nicht durch 3 teilbar: {anzahldreistellig}");
            Console.WriteLine($"Summe (4-facher Wert 3- bis 5-stellig): {summevierfach}");
        }
        else
        {
            Console.WriteLine("ungültige Anzahl");
        }
    }
}
