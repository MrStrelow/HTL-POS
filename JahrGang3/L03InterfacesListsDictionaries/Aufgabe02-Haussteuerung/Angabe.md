# Aufgabe: Die Haussteuerung 🏠 – Dependency Injection
Programmierübung am PC · Arbeitszeit ca. 45 Minuten · Lösung im Ordner ``Loesung``

Welche ``Konzepte`` üben wir hier?
- **gegen ein Interface programmieren**: Die ``Heizung`` kennt nur ``ISensor`` – nicht ``Thermometer``.
- **Dependency Injection**: Die ``Heizung`` bekommt ihren Sensor über den **Konstruktor** von außen.
- **Inversion of Control**: Nicht die ``Heizung`` entscheidet, welcher Sensor verwendet wird, sondern ``Program`` (Composition Root).
- **Testen mit einem Fake**: Ein ``FakeSensor`` liefert genau den Wert, den wir prüfen wollen.

Hilfe: [Folien Gegen ein Interface, DI und IoC](../Skripten/L03.3_DependencyInjection.html)

## Die Geschichte
Die ``Heizung`` heizt, wenn es kälter als 20 °C ist. Im Wohnzimmer misst ein ``Thermometer`` (21,5 °C). Jetzt soll auch der **Keller** eine Heizung bekommen – dort hängt aber ein ``Funkthermometer`` (17 °C). Und wir wollen **testen**, ob die Heizung bei 15 °C wirklich heizt, ohne auf einen kalten Tag zu warten.

## So arbeitest du
* Kopiere die ``.cs``-Dateien aus ``Vorlage`` in ein neues Projekt ``Haussteuerung``. Der Code **läuft schon** – aber ohne Dependency Injection.
* Du programmierst **keine neue Logik**. Du baust den vorhandenen Code nur **um**.
* Starte nach jedem Teil und vergleiche mit dem **erwarteten Output**. Hinter ``←`` steht, welcher Aufruf die Zeile erzeugt.

### Klassendiagramm – vorher und nachher
```plantuml {align="center"}
@startuml
!theme crt-amber
skinparam backgroundColor transparent

package "vorher (Vorlage)" {
  class Heizung1 as "Heizung" {
    - _sensor : Thermometer = new Thermometer()
    + SollHeizen(grenze : double = 20) : bool
  }
  class Thermometer1 as "Thermometer" {
    + Name : string {get}
    + Messen() : double
  }
  Heizung1 --> "1" Thermometer1 : erzeugt selbst
}

package "nachher (Lösung)" {
  interface ISensor {
    + Name : string {get}
    + Messen() : double
  }
  class Heizung {
    - _sensor : ISensor
    + Heizung(sensor : ISensor)
    + SollHeizen(grenze : double = 20) : bool
  }
  class Thermometer
  class Funkthermometer
  class FakeSensor {
    + Wert : double {get; set}
  }
  ISensor <|.. Thermometer
  ISensor <|.. Funkthermometer
  ISensor <|.. FakeSensor
  Heizung --> "1" ISensor : bekommt von außen
}
@enduml
```

### Teil 1 - level: 🙂 - Das Problem - ~10 min
Starte die Vorlage und lies ``Heizung.cs``.

**Fragen:**
1. Wo wird das ``Thermometer`` erzeugt? Wer entscheidet also, welcher Sensor verwendet wird?
2. Versuche **im Kopf**, eine Heizung für den Keller mit ``Funkthermometer`` zu bauen. Was müsstest du in ``Heizung`` ändern – und was passiert dann mit dem Wohnzimmer?
3. Wie könntest du prüfen, ob die Heizung bei **15 °C** heizt?

Erwarteter Output:
```
--- Teil 1: ohne Dependency Injection ---
Wohnzimmer heizen? False                  ← new Heizung().SollHeizen()   (21,5 < 20? nein)
```

### Teil 2 - level: 🙂 - Gegen ein Interface - ~10 min
1. Schreibe ein Interface ``ISensor`` mit allem, was ``Thermometer`` und ``Funkthermometer`` **gemeinsam** haben.
2. Lass ``Thermometer`` und ``Funkthermometer`` das Interface umsetzen.
3. Ändere in ``Heizung`` den Typ des Felds auf ``ISensor``.

**Frage:**

4. ``_sensor`` ist jetzt ein ``ISensor`` – aber es steht immer noch ``new Thermometer()`` in der Heizung. Ist das Problem aus Teil 1 damit schon gelöst?

### Teil 3 - level: 🤔 - Dependency Injection - ~10 min
1. Entferne ``new Thermometer()`` aus der ``Heizung``. Sie bekommt den Sensor stattdessen über einen **Konstruktor** ``Heizung(ISensor sensor)``.
2. Ersetze in ``Program.cs`` Teil 1 durch: eine Heizung ``wohnzimmer`` mit ``Thermometer`` und eine Heizung ``keller`` mit ``Funkthermometer``.

**Fragen:**

5. Wie viele Zeilen in ``Heizung`` musst du ändern, wenn morgen ein dritter Sensor dazukommt?
6. Wer hat jetzt die **Kontrolle** darüber, welcher Sensor verwendet wird – ``Heizung`` oder ``Program``? Wie heißt dieses Prinzip, und wie heißt die Technik, mit der wir es umsetzen?

Erwarteter Output:
```
--- Teil 3: mit Dependency Injection ---
Wohnzimmer heizen? False                  ← new Heizung(new Thermometer()).SollHeizen()      (21,5 < 20? nein)
Keller heizen? True                       ← new Heizung(new Funkthermometer()).SollHeizen()  (17 < 20? ja)
```

### Teil 4 - level: 🤔 - Testen mit einem Fake - ~10 min
1. Schreibe eine Klasse ``FakeSensor : ISensor`` mit einer Property ``Wert { get; set; }``. ``Messen()`` liefert einfach ``Wert``.
2. Erzeuge **einen** ``FakeSensor fake`` und **eine** Heizung ``test`` damit. Setze ``fake.Wert`` auf 15, 25 und 22 und rufe jedes Mal ``SollHeizen`` auf (bei 22 mit Grenze 23).

**Fragen:**

7. Wir ändern ``fake.Wert`` **nach** ``new Heizung(fake)``. Warum merkt die Heizung das trotzdem?
8. Warum ging dieser Test in der Vorlage nicht?

Erwarteter Output:
```
--- Teil 4: Test mit FakeSensor ---
15 Grad heizen? True  (erwartet: True)    ← fake.Wert = 15;  test.SollHeizen()
25 Grad heizen? False  (erwartet: False)  ← fake.Wert = 25;  test.SollHeizen()
22 Grad, Grenze 23, heizen? True  (erwartet: True)   ← fake.Wert = 22;  test.SollHeizen(23)
```

### Zusatzaufgabe ⭐
* ⭐ Schreibe einen ``Raumfuehler : ISensor`` (19 °C) und baue damit eine Heizung für das Bad. Ändere dafür **nur** ``Program.cs`` und die neue Klasse – ``Heizung`` bleibt unverändert.
