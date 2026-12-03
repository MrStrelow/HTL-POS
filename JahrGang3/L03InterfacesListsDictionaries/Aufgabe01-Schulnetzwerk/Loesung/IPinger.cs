// Vertrag: "Ich kann messen, wie schnell ein Gerät antwortet."
// WIE gemessen wird (Kabel, WLAN, ...), entscheidet die Klasse, die den Vertrag umsetzt.
public interface IPinger
{
    string Name { get; }
    int Messen(Geraet geraet);
}
