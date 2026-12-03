Console.WriteLine("--- Teil 1: ohne Dependency Injection ---");
Heizung wohnzimmer = new Heizung();
Console.WriteLine($"Wohnzimmer heizen? {wohnzimmer.SollHeizen()}");

// TODO Teil 3: Wohnzimmer mit Thermometer, Keller mit Funkthermometer
// TODO Teil 4: Heizung mit FakeSensor testen
