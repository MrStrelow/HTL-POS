// Schritt 1: Ein Punkt auf dem Gebäudeplan (in Metern).
// record = Referenztyp mit WERTsemantik und unveränderlich
//  -> eine neue Position(30, 40) ist gleich einer anderen Position(30, 40)
//  -> darum ein guter Key für ein Dictionary (Verzeichnis, Schritt 4)
public record Position(int X, int Y);
