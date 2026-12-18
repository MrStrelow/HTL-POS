// Schritt 8: eigener Typ mit Zusatzdaten (Von, Nach)
public class KeinKabelException : KabelnetzException
{
    public string Von { get; }
    public string Nach { get; }

    public KeinKabelException(string von, string nach) : base($"Kein Kabel zwischen {von} und {nach}")
    {
        Von = von;
        Nach = nach;
    }
}
