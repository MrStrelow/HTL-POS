// Ein Thermostat passt auf, dass die Temperatur gültig bleibt.
class Thermostat
{
    // #################### Zustand ####################
    // Zustand -> umgesetzt mit Feldern
    private int _min;
    private int _max;

    // Zustand -> umgesetzt mit Eigenschaften (von außen wie ein Feld, drinnen get/set)
    public string Raum { get; set; }                  // Variante 2: alle dürfen ändern
    public string Modus { get; private set; }         // Variante 3: ändern nur die Klasse

    public int Temperatur                             // Variante 1: field, value und Guard
    {
        get
        {
            return field;
        }
        set
        {
            // Guard ❌: außerhalb von _min bis _max
            if (value < _min || value > _max)
            {
                return;
            }

            // gewünschter Zustand ✅
            field = value;
            AktualisiereModus();
        }
    }

    // hat-Beziehung -> umgesetzt mit Feldern oder Eigenschaften, deren Typ eine eigene Klasse ist (Linie im Klassendiagramm)
    // (keine)

    // #################### Verhalten ####################
    // Startzustand -> umgesetzt mit dem Konstruktor
    public Thermostat(int temperatur, int min = 5, int max = 30)
    {
        _min = min;               // zuerst: das set von Temperatur braucht _min und _max
        _max = max;
        Raum = "Wohnzimmer";
        Temperatur = temperatur;  // auch hier passt das set auf
    }

    // Verhalten -> umgesetzt mit Methoden
    public void Waermer(int schritt = 1)
    {
        Temperatur += schritt;    // geht über das set -> der Guard passt auf
    }

    public void Anzeigen()
    {
        Console.WriteLine($"🌡️ {Raum}: {Temperatur} °C, {Modus}");
    }

    // Verhalten nur für die Klasse selbst -> umgesetzt mit private Methoden
    private void AktualisiereModus()
    {
        if (Temperatur >= 22)
        {
            Modus = "🔥 Komfort";
        }
        else
        {
            Modus = "🌙 Sparen";
        }
    }
}
