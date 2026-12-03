public class DistanzTests
{
    [Fact]
    public void Luftlinie_Berechnen_DreiVier_LiefertFuenf()
    {
        // Arrange
        IDistanz luft = new Luftlinie();

        // Act
        double ergebnis = luft.Berechnen(new Position(0, 0), new Position(3, 4));

        // Assert
        Assert.Equal(5, ergebnis);
    }

    [Theory]
    [InlineData(0, 0, 3, 4, 7)]
    [InlineData(30, 0, 0, 40, 70)]
    [InlineData(5, 5, 5, 5, 0)]
    public void Kabelkanal_Berechnen(int x1, int y1, int x2, int y2, double erwartet)
    {
        IDistanz kanal = new Kabelkanal();

        double ergebnis = kanal.Berechnen(new Position(x1, y1), new Position(x2, y2));

        Assert.Equal(erwartet, ergebnis);
    }
}
