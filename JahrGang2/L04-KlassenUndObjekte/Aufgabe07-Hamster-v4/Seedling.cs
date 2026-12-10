namespace Hamster;

public class Seedling
{
    // #################### Zustand ####################
    // Zustand -> umgesetzt mit Feldern
    // (keine)

    // Zustand -> umgesetzt mit Eigenschaften (von außen wie ein Feld, drinnen get/set)
    public (int x, int y) Position { get; private set; }

    // hat-Beziehung -> umgesetzt mit Feldern oder Eigenschaften, deren Typ eine eigene Klasse ist (Linie im Klassendiagramm)
    public Plane Plane { get; private set; }

    // #################### Verhalten ####################
    // Startzustand -> umgesetzt mit dem Konstruktor
    public Seedling(____)
    {
        // TODO:
        // 1. Lasse den Seedling entscheiden wo er hin möchte. (wir sagen zufällig)
        // 2. Delegiere die Berechnung ob wir auf einem freien Feld sind, an die Plane
        //      mithilfe der Methode AssignInitialPosition(Seedling seedling, (int x, int y) position).
        // 3. Falls die Plane mit "Nein, gewünschtes Feld war nicht frei." antwortet,
        //      ziehe eine neue zufällige Position und wiederhole die anfrage an AssignInitialPosition.
        // 4. Falls die Plane mit "Ja, gewünschtes Feld ist frei." antwortet, weise der Position des Seedlings diese zu.
    }

    // Verhalten -> umgesetzt mit Methoden
    // (keine)

    // Verhalten nur für die Klasse selbst -> umgesetzt mit private Methoden
    // (keine)
}
