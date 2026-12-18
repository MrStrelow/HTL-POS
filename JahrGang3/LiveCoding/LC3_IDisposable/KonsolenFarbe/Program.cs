Dictionary<string, int> noten = new Dictionary<string, int>();
noten.Add("Anna", 5);
noten.Add("Ben", 7);     // ungültig -> NoteUngueltigException
noten.Add("Cem", 5);

Notenliste.RotAusgeben(noten);
Console.WriteLine("Diese Zeile sollte weiß sein.");
