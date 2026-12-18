// Schritt 8: eigener Typ statt Fehler-Code -> catch wählt nach dem Typ
public class SwitchNichtGefundenException : KabelnetzException
{
    public string Name { get; }

    public SwitchNichtGefundenException(string name) : base($"Switch {name} gibt es nicht")
    {
        Name = name;
    }
}
