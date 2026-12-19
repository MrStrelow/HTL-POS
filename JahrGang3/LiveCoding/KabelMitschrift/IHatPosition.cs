// Schritt 1: Vertrag "Ich HABE einen Namen und eine Position."
// Ein Interface kann kein Feld vorschreiben – aber eine Property.
public interface IHatPosition
{
    string Name { get; }
    Position Position { get; }
}
