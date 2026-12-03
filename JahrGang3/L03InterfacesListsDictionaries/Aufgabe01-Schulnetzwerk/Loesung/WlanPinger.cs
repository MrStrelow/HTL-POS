// WLAN: langsamer, im Keller noch langsamer
public class WlanPinger : IPinger
{
    private int _ms;

    public WlanPinger(int ms = 40)
    {
        _ms = ms;
    }

    public string Name { get { return "WLAN"; } }

    public int Messen(Geraet geraet)
    {
        if (geraet.Raum == "Keller")
        {
            return _ms * 2;
        }
        return _ms;
    }
}
