// Alarmanlage OHNE Dependency Injection
// Problem: Die Alarmanlage erzeugt ihren Sensor selbst mit new.
// Für den Keller mit Wassermelder müssten wir eine zweite Klasse schreiben.

Alarmanlage kueche = new Alarmanlage();
Console.WriteLine($"Küche Alarm? {kueche.Pruefen()}");

// Keller? Geht nicht – die Alarmanlage kennt nur den Rauchmelder.
KellerAlarmanlage keller = new KellerAlarmanlage();
Console.WriteLine($"Keller Alarm? {keller.Pruefen()}");

public class Rauchmelder
{
    public string Name { get; } = "Rauchmelder";

    public double Messen()
    {
        return 80;
    }
}

public class Wassermelder
{
    public string Name { get; } = "Wassermelder";

    public double Messen()
    {
        return 10;
    }
}

public class Alarmanlage
{
    // ❌ wolen wir nicht...
    private Wassermelder _sensorWasser = new Wassermelder(); // fest verdrahtet
    private Rauchmelder _sensorRauch = new Rauchmelder();   // fest verdrahtet

    public bool Pruefen(double grenze = 50)
    {
        if (_sensorWasser != null && _sensorRauch == null)
        {
            return _sensorWasser.Messen() > grenze;
        }
        else if (_sensorWasser == null && _sensorRauch != null)
        {
            return _sensorRauch.Messen() > grenze;
        }
        else
        {
            throw new Exception("Both sensors are null.");
        }
    }
}

// ❌ wolen wir auch nicht...
// Kopie der ganzen Klasse, nur wegen eines anderen Sensors
public class KellerAlarmanlage
{
    private Wassermelder _sensor = new Wassermelder();  // fest verdrahtet

    public bool Pruefen(double grenze = 50)
    {
        return _sensor.Messen() > grenze;
    }
}
