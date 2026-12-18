public class Notenliste
{
    public static void Ausgabe(string name, int note)
    {
        // Guard: Schutz
        if (note < 1 || note > 5)
        {
            throw new NoteUngeueltigException(name, note);
        }

        Console.WriteLine($"{name, -6} {note}");
    }

    public static void RotAusgeben(Dictionary<string, int> noten)
    {
        using KonsolenFarbe rot = new KonsolenFarbe(ConsoleColor.Red);
        try
        {
            //foreach (var item in noten)
            foreach (KeyValuePair<string, int> item in noten)
            {
                Ausgabe(item.Key, item.Value);
            }
        }
        catch (NoteUngeueltigException ex)
        {
            Console.WriteLine($"RotAusgeben(): {ex.Message}");
        }
        // das ist using!
        //finally
        //{
        //    rot.Dispose();
        //}

    }
}
