class Seedling
{
    // Zustand: Felder
    public string _representation;
    public (int x, int y) _position;

    // Zustand: Felder -> hat-Beziehung
    // Verhalten: Methoden -> Konstruktoren
    public Seedling()
    {
        _representation = "🌱";
        _position = (3, 4);
    }
    // Verhalten: Methoden
}