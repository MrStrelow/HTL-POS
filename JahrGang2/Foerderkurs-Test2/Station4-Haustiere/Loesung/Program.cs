using System.Text;

Console.OutputEncoding = Encoding.UTF8;

// drei Objekte der Klasse Haustier – jedes hat seine eigenen Felder
Haustier[] tiere =
{
    new Haustier("Luna", "🐱"),
    new Haustier("Rex", "🐶"),
    new Haustier("Kiwi", "🐦")
};

foreach (Haustier tier in tiere)
{
    tier.Zeige();
}
Console.WriteLine();

tiere[0].Fuettern();
tiere[0].Fuettern();
tiere[0].Fuettern();
tiere[1].Spielen();
tiere[1].Spielen();

// keine neue Katze: lieblingstier zeigt auf dasselbe Objekt wie tiere[0]
Haustier lieblingstier = tiere[0];
lieblingstier.Spielen();
Console.WriteLine();

foreach (Haustier tier in tiere)
{
    tier.Zeige();
}
lieblingstier.Zeige();
