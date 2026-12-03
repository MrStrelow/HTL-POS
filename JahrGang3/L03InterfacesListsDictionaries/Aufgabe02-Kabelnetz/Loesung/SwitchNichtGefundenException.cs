// Eigene Exception: Sie merkt sich, WELCHER Name gefehlt hat.
public class SwitchNichtGefundenException : Exception
{
    public string Name { get; }

    public SwitchNichtGefundenException(string name) : base($"Switch {name} gibt es nicht")
    {
        Name = name;
    }
}
