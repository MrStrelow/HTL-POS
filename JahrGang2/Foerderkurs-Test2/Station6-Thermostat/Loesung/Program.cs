using System.Text;

Console.OutputEncoding = Encoding.UTF8;

Thermostat thermostat = new Thermostat(20);
Console.WriteLine($"Start: {thermostat.Temperatur} °C");

thermostat.Temperatur = 50;     // Guard ❌ -> bleibt 20
Console.WriteLine($"nach = 50: {thermostat.Temperatur} °C");

thermostat.Raum = "Küche";      // Variante 2: von außen erlaubt
Console.WriteLine($"Raum: {thermostat.Raum}");

thermostat.Anzeigen();
thermostat.Waermer(3);
thermostat.Anzeigen();
thermostat.Waermer(10);         // 33 °C -> Guard ❌ -> bleibt 23
thermostat.Anzeigen();

// Der Compiler verbietet (probier es aus!):
// thermostat._min = 0;              // CS0122: _min ist private
// thermostat.Modus = "🔥 Komfort";  // CS0272: set ist private
// thermostat.AktualisiereModus();   // CS0122: private Methode
