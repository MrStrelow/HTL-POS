// Alarmanlage MIT Dependency Injection
// 1. gegen ein Interface programmieren - Command Pattern: Die Alarmanlage kennt nur ISensor.
// 2. Dependency Injection - DI: Der Sensor kommt über den Konstruktor herein.
// 3. Inversion of Control - IoC: Das Hauptprogramm (Composition Root) entscheidet, welcher Sensor verwendet wird.

Alarmanlage kueche = new Alarmanlage(new Rauchmelder());
Alarmanlage keller = new Alarmanlage(new Wassermelder());
Console.WriteLine($"Küche Alarm? {kueche.Pruefen()}");
Console.WriteLine($"Keller Alarm? {keller.Pruefen()}");

public interface ISensor
{
    string Name { get; }
    double Messen();
}

public class Rauchmelder : ISensor
{
    public string Name { get; } = "Rauchmelder"; // Verzichten auf Konstruktor und initialisieren hier gleich.

    public double Messen()
    {
        return 80;
    }
}

public class Wassermelder : ISensor
{
    public string Name { get; } = "Wassermelder"; // Verzichten auf Konstruktor und initialisieren hier gleich.

    public double Messen()
    {
        return 10;
    }
}

// Nur noch EINE Klasse für alle Sensoren
public class Alarmanlage
{
    private ISensor _sensor;

    public Alarmanlage(ISensor sensor)
    {
        _sensor = sensor;
    }

    public bool Pruefen(double grenze = 50)
    {
        return _sensor.Messen() > grenze;
    }
}
