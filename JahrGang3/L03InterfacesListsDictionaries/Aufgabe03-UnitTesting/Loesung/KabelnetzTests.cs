public class KabelnetzTests
{
    [Fact]
    public void Hinzufuegen_GleicherName_LiefertFalse()
    {
        Kabelnetz netz = new Kabelnetz(new FakeDistanz());
        netz.Hinzufuegen(new Switch("Server", new Position(0, 0)));

        bool ergebnis = netz.Hinzufuegen(new Switch("Server", new Position(9, 9)));

        Assert.False(ergebnis);
    }

    [Fact]
    public void An_NeuePositionMitGleichenWerten_FindetSwitch()
    {
        Kabelnetz netz = new Kabelnetz(new FakeDistanz());
        netz.Hinzufuegen(new Switch("Labor", new Position(30, 0)));

        Switch? gefunden = netz.An(new Position(30, 0));

        Assert.NotNull(gefunden);
    }

    [Fact]
    public void GesamtKabel_ZweiKabel_ZaehltJedesKabelEinmal()
    {
        // Arrange: jedes Kabel ist genau 10 m lang
        FakeDistanz fake = new FakeDistanz();
        fake.Wert = 10;
        Kabelnetz netz = new Kabelnetz(fake);
        netz.Hinzufuegen(new Switch("A", new Position(0, 0)));
        netz.Hinzufuegen(new Switch("B", new Position(1, 0)));
        netz.Hinzufuegen(new Switch("C", new Position(2, 0)));
        netz.Verbinden("A", "B");
        netz.Verbinden("B", "C");

        // Act
        double gesamt = netz.GesamtKabel();

        // Assert: 2 Kabel · 10 m – nicht 40 m
        Assert.Equal(20, gesamt);
    }

    [Fact]
    public void Entfernen_Unbekannt_LiefertFalse()
    {
        Kabelnetz netz = new Kabelnetz(new FakeDistanz());

        Assert.False(netz.Entfernen("Ost"));
    }
}
