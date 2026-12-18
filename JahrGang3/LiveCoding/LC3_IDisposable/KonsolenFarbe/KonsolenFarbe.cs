// Färbt die Konsole für einen Bereich ein und stellt danach die alte Farbe wieder her.
// Hier ruft Dispose() KEIN fremdes Dispose() auf – wir räumen selbst auf.
public class KonsolenFarbe : IDisposable
{
    private ConsoleColor _alteFarbe;

    public KonsolenFarbe(ConsoleColor neueFarbe)
    {
        _alteFarbe = Console.ForegroundColor;   // merken, wie es vorher war
        Console.ForegroundColor = neueFarbe;    // verändern
    }

    public void Dispose()
    {
        Console.ForegroundColor = _alteFarbe;   // zurücksetzen
    }
}
