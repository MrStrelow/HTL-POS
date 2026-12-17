
// Ein Hamster trägt immer einen Seedling herum (hat-Beziehung).
class Hamster
{
    // Zustand: Felder
    public string Representation { get; private set; }
    public (int x, int y) _position;
        
    // Zustand: Felder -> hat-Beziehung
    public Seedling _mouth;           // hat-Beziehung
    public Plane _plane;              // hat-Beziehung: der Hamster kennt sein Spielfeld

    // Verhalten: Methoden -> Konstruktoren
    public Hamster((int x, int y) position, Seedling mouth)
    {
        Representation = "🐹";
        _position = position;
        _mouth = mouth;
    }


    public void Move()
    {
        Representation = "hello";
        // position verändern von hamster
         // grenzen des plane (spielfeldes) einhalten
        if (_position.y > 0)
        {
            _position.y--;
             // position des seedlings ändern
             _mouth._position = _position;
        }
    }
}
