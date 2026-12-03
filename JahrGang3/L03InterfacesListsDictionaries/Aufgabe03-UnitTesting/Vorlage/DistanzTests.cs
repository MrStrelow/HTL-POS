public class DistanzTests
{
    // Beispiel: so sieht ein Test aus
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

    // TODO Teil 1: Kabelkanal als [Theory] mit drei [InlineData]
}
