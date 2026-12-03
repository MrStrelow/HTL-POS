// Ein Gerät im Schulnetzwerk.
// TODO Teil 1: Geraet soll sich vergleichen können (IComparable<Geraet>)
//              und gleich sein, wenn die Mac gleich ist (Equals, GetHashCode).
public class Geraet
{
    public string Mac { get; }                  // eindeutig, unveränderlich -> Key
    public string Name { get; }
    public string Raum { get; }
    public int PingMs { get; set; }             // ändert sich -> nie Key, nie in Equals

    public Geraet(string mac, string name, string raum, int pingMs)
    {
        Mac = mac;
        Name = name;
        Raum = raum;
        PingMs = pingMs;
    }

    public override string ToString()
    {
        return $"{Name,-8} {Mac} {Raum,-6} {PingMs,4} ms";
    }
}
