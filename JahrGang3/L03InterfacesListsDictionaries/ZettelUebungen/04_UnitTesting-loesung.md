**Lösung Zettelübung: Unit Tests für die Kasse 🧪**

```csharp
[Fact]
public void Rabatt_Ueber100_LiefertZehnProzent()
{
    // Arrange: vorbereiten
    Kasse kasse = new Kasse();

    // Act: genau EIN Aufruf
    double rabatt = kasse.Rabatt(150);

    // Assert: prüfen
    Assert.Equal(15, rabatt);
}
```

1. Die **Klasse** ist falsch. Der Text sagt „**ab** 100 €“ – also auch bei genau 100. ``betrag > grenze`` schließt 100 aus. Korrektur: ``if (betrag >= grenze)``. Danach ist der Test grün (10 % von 100 = 10).
2. Zum Beispiel:
   ```csharp
   [Fact]
   public void Rabatt_MitGrenze50_LiefertSechs()
   {
       Kasse kasse = new Kasse();

       double rabatt = kasse.Rabatt(60, 50);

       Assert.Equal(6, rabatt);
   }
   ```
   So prüfen wir, ob die Grenze wirklich verwendet wird. Ohne diesen Test würde auch eine Klasse grün sein, die immer 100 nimmt.
3. 100 ist der **Grenzfall**: Genau dort entscheidet ``>`` oder ``>=``. An Grenzen passieren die meisten Fehler – 150 und 50 hätten den Fehler nicht gefunden.
