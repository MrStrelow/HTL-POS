// Schreibt einen Kassabon in eine Datei.
// Die Datei ist eine RESSOURCE: Solange sie offen ist, darf sie kein anderer öffnen.
public class Kassabon : IDisposable
{
    private StreamWriter _writer;
    private double _summe;

    public Kassabon(string pfad)
    {
        _writer = new StreamWriter(pfad);
        _summe = 0;
        Console.WriteLine($"  [{pfad} geöffnet]");
    }

    public void Buchen(string artikel, double preis)
    {
        if (preis <= 0)
        {
            throw new PreisUngueltigException(artikel, preis);
        }
        _writer.WriteLine($"{artikel,-10} {preis,6:F2}");
        _summe += preis;
    }

    public void Abschliessen()
    {
        _writer.WriteLine($"{"SUMME",-10} {_summe,6:F2}");
    }

    // Aufräumen: Datei schließen (Puffer auf die Platte schreiben, Datei freigeben)
    public void Dispose()
    {
        _writer.Dispose();
        Console.WriteLine("  [Datei geschlossen]");
    }
}
