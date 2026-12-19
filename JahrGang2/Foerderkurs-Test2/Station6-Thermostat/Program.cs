using System.Text;

Console.OutputEncoding = Encoding.UTF8;

// Nimm den Block eines Schritts heraus (/* und */ löschen), sobald deine Klassen so weit sind.

// ---------- Schritt 2 ----------
/*
Thermostat thermostat = new Thermostat(20);
Console.WriteLine($"Start: {thermostat.Temperatur} °C");

thermostat.Temperatur = 50;     // Guard ❌ -> bleibt 20
Console.WriteLine($"nach = 50: {thermostat.Temperatur} °C");
*/

// ---------- Schritt 3 ----------
/*
thermostat.Raum = "Küche";      // Variante 2: von außen erlaubt
Console.WriteLine($"Raum: {thermostat.Raum}");
*/

// ---------- Schritt 4 ----------
/*
thermostat.Anzeigen();
thermostat.Waermer(3);
thermostat.Anzeigen();
thermostat.Waermer(10);         // 33 °C -> Guard ❌ -> bleibt 23
thermostat.Anzeigen();
*/
