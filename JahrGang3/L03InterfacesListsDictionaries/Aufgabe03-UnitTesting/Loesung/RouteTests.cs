public class RouteTests
{
    // A – B – C, jedes Kabel 10 m (Fake)
    private Kabelnetz Aufbauen(double meter = 10)
    {
        FakeDistanz fake = new FakeDistanz();
        fake.Wert = meter;
        Kabelnetz netz = new Kabelnetz(fake);
        netz.Hinzufuegen(new Switch("A", new Position(0, 0)));
        netz.Hinzufuegen(new Switch("B", new Position(1, 0)));
        netz.Hinzufuegen(new Switch("C", new Position(2, 0)));
        netz.Verbinden("A", "B");
        netz.Verbinden("B", "C");
        return netz;
    }

    [Fact]
    public void Routenlaenge_DreiSwitches_SummiertZweiKabel()
    {
        Kabelnetz netz = Aufbauen();

        double laenge = netz.Routenlaenge(new List<string> { "A", "B", "C" });

        Assert.Equal(20, laenge);
    }

    [Fact]
    public void Routenlaenge_UnbekannterSwitch_WirftExceptionMitName()
    {
        Kabelnetz netz = Aufbauen();
        string? fehlt = null;

        try
        {
            netz.Routenlaenge(new List<string> { "A", "Keller" });
        }
        catch (SwitchNichtGefundenException ex)
        {
            fehlt = ex.Name;
        }

        Assert.Equal("Keller", fehlt);
    }

    [Fact]
    public void Routenlaenge_NichtVerbunden_WirftKeinKabelException()
    {
        Kabelnetz netz = Aufbauen();
        bool geworfen = false;

        try
        {
            netz.Routenlaenge(new List<string> { "A", "C" });
        }
        catch (KeinKabelException ex)
        {
            geworfen = ex.Von == "A" && ex.Nach == "C";
        }

        Assert.True(geworfen);
    }
}
