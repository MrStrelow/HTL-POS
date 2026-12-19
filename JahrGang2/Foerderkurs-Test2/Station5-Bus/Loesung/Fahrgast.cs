// Ein Fahrgast will zu einer Haltestelle.
class Fahrgast
{
    // #################### Zustand ####################
    // Zustand -> umgesetzt mit Feldern
    // (keine)

    // Zustand -> umgesetzt mit Eigenschaften (von außen wie ein Feld, drinnen get/set)
    public string Name { get; private set; }
    public string Ziel { get; private set; }

    // hat-Beziehung -> umgesetzt mit Feldern oder Eigenschaften, deren Typ eine eigene Klasse ist (Linie im Klassendiagramm)
    // (keine)

    // #################### Verhalten ####################
    // Startzustand -> umgesetzt mit dem Konstruktor
    public Fahrgast(string name, string ziel)
    {
        Name = name;
        Ziel = ziel;
    }

    // Verhalten -> umgesetzt mit Methoden
    // (keine)

    // Verhalten nur für die Klasse selbst -> umgesetzt mit private Methoden
    // (keine)
}
