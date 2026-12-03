// Eigene Exception: zwei Switches einer Route sind nicht verbunden.
public class KeinKabelException : Exception
{
    public string Von { get; }
    public string Nach { get; }

    public KeinKabelException(string von, string nach) : base($"Kein Kabel zwischen {von} und {nach}")
    {
        Von = von;
        Nach = nach;
    }
}
