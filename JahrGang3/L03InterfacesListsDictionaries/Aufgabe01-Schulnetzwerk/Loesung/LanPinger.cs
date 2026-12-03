// Kabel: jedes Gerät antwortet schnell
public class LanPinger : IPinger
{
    public string Name { get { return "LAN"; } }

    public int Messen(Geraet geraet)
    {
        return 2;
    }
}
