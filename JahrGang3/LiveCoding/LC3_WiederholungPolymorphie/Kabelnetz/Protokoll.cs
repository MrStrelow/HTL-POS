// Schritt 9: IDisposable -> using ruft Dispose() IMMER auf, auch bei einer Exception.
// using kennt nur den Vertrag IDisposable – nicht die Klasse Protokoll.
public class Protokoll : IDisposable
{
    private StreamWriter _writer;

    public int Zeilen { get; private set; }

    public Protokoll(string pfad)
    {
        _writer = new StreamWriter(pfad);
        Zeilen = 0;
    }

    public void Schreiben(string zeile)
    {
        throw new NotImplementedException();
    }

    public void Dispose()
    {
        throw new NotImplementedException();
    }
}
