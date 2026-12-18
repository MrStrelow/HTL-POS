public class Notenliste
{
    // Gibt eine Note aus. Ungültige Noten -> Exception.
    public static void Ausgeben(string name, int note)
    {
        if (note < 1 || note > 5)
        {
            throw new NoteUngueltigException(name, note);
        }
        Console.WriteLine($"{name,-6} {note}");
    }

    // Gibt alle Noten rot aus.
    // Immer nur EINE Variante ist aktiv. Zum Herzeigen die aktive auskommentieren
    // und eine andere einkommentieren.
    public static void RotAusgeben(Dictionary<string, int> noten)
    {
        // ========== 1) ohne using: die Exception überspringt Dispose() ==========
        /*
        try
        {
            KonsolenFarbe rot = new KonsolenFarbe(ConsoleColor.Red);
            foreach (KeyValuePair<string, int> eintrag in noten)
            {
                Ausgeben(eintrag.Key, eintrag.Value);   // Ben 7 -> Exception
            }
            rot.Dispose();                              // wird übersprungen -> bleibt rot!
        }
        catch (NoteUngueltigException e)
        {
            Console.WriteLine("Fehler: " + e.Message);
        }
        */

        // ========== 2) try / catch / finally: Dispose() läuft IMMER ==========
        /*
        KonsolenFarbe rot = new KonsolenFarbe(ConsoleColor.Red);
        try
        {
            foreach (KeyValuePair<string, int> eintrag in noten)
            {
                Ausgeben(eintrag.Key, eintrag.Value);
            }
        }
        catch (NoteUngueltigException e)
        {
            Console.WriteLine("Fehler: " + e.Message);  // noch ROT – finally kommt danach
        }
        finally
        {
            rot.Dispose();                              // läuft IMMER
        }
        */

        // ========== 3) using ohne catch: räumt auf, Exception fliegt weiter ==========
        /*
        using (KonsolenFarbe rot = new KonsolenFarbe(ConsoleColor.Red))
        {
            foreach (KeyValuePair<string, int> eintrag in noten)
            {
                Ausgeben(eintrag.Key, eintrag.Value);
            }
        }                                               // rot.Dispose() – dann Absturz im Program
        */

        // ========== 4) verschachtelt: jedes Objekt merkt sich SEINE alte Farbe ==========
        /*
        try
        {
            using (KonsolenFarbe rot = new KonsolenFarbe(ConsoleColor.Red))
            {
                foreach (KeyValuePair<string, int> eintrag in noten)
                {
                    if (eintrag.Value == 5)
                    {
                        using (KonsolenFarbe gelb = new KonsolenFarbe(ConsoleColor.Yellow))
                        {
                            Ausgeben(eintrag.Key, eintrag.Value);
                        }                                   // gelb.Dispose() -> wieder ROT, nicht weiß
                    }
                    else
                    {
                        Ausgeben(eintrag.Key, eintrag.Value);
                    }
                }
            }
        }
        catch (NoteUngueltigException e)
        {
            Console.WriteLine("Fehler: " + e.Message);
        }
        */

        // ========== 5) try / catch außen, using innen: so machen wir es ==========
        try
        {
            using (KonsolenFarbe rot = new KonsolenFarbe(ConsoleColor.Red))
            {
                foreach (KeyValuePair<string, int> eintrag in noten)
                {
                    Ausgeben(eintrag.Key, eintrag.Value);
                }
            }                                           // rot.Dispose() – auch bei einer Exception
        }
        catch (NoteUngueltigException e)
        {
            Console.WriteLine("Fehler: " + e.Message);  // schon weiß
        }
    }
}
