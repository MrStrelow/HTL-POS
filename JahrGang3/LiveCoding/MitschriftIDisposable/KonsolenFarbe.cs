public class KonsolenFarbe : IDisposable
{

    private ConsoleColor _alteFarbe;
    
    public KonsolenFarbe(ConsoleColor neueFarbe)
    {
        _alteFarbe = Console.ForegroundColor;
        Console.ForegroundColor = neueFarbe;
    }

    public void Dispose()
    {
        Console.ForegroundColor = _alteFarbe;
    }
}
