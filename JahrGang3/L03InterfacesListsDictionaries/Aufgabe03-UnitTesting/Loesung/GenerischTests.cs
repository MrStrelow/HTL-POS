public class GenerischTests
{
    [Fact]
    public void NaechstesVon_ZielInDerListe_UeberspringtZiel()
    {
        Kabelnetz netz = new Kabelnetz(new Luftlinie());
        Switch a = new Switch("A", new Position(0, 0));
        Switch b = new Switch("B", new Position(5, 0));
        List<Switch> alle = new List<Switch> { a, b };

        Switch? naechster = netz.NaechstesVon(alle, a);

        Assert.Equal(b, naechster);
    }

    [Fact]
    public void NaechstesVon_GleicheDistanz_EntscheidetName()
    {
        Kabelnetz netz = new Kabelnetz(new Luftlinie());
        Laptop ziel = new Laptop("Ziel", new Position(0, 0));
        List<Laptop> laptops = new List<Laptop>
        {
            new Laptop("Zoe", new Position(3, 4)),
            new Laptop("Anna", new Position(4, 3))
        };

        Laptop? naechster = netz.NaechstesVon(laptops, ziel);

        Assert.Equal("Anna", naechster?.Name);
    }

    [Fact]
    public void NaechstesVon_LeereListe_LiefertNull()
    {
        Kabelnetz netz = new Kabelnetz(new Luftlinie());
        Laptop ziel = new Laptop("Ziel", new Position(0, 0));

        Laptop? naechster = netz.NaechstesVon(new List<Laptop>(), ziel);

        Assert.Null(naechster);
    }
}
