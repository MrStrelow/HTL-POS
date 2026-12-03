// Composition Root: HIER wird entschieden, welche Heizung welchen Sensor bekommt
Console.WriteLine("--- Teil 3: mit Dependency Injection ---");
Heizung wohnzimmer = new Heizung(new Thermometer());
Heizung keller = new Heizung(new Funkthermometer());
Console.WriteLine($"Wohnzimmer heizen? {wohnzimmer.SollHeizen()}");
Console.WriteLine($"Keller heizen? {keller.SollHeizen()}");

Console.WriteLine("--- Teil 4: Test mit FakeSensor ---");
FakeSensor fake = new FakeSensor();
Heizung test = new Heizung(fake);
fake.Wert = 15;
Console.WriteLine($"15 Grad heizen? {test.SollHeizen()}  (erwartet: True)");
fake.Wert = 25;
Console.WriteLine($"25 Grad heizen? {test.SollHeizen()}  (erwartet: False)");
fake.Wert = 22;
Console.WriteLine($"22 Grad, Grenze 23, heizen? {test.SollHeizen(23)}  (erwartet: True)");
