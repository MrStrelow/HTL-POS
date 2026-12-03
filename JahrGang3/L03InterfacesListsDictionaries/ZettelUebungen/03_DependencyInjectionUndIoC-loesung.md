**Lösung Zettelübung: Zwei Bestellungen – DI und IoC 🛒**

1. In **Stück B**. Erkennbar am **Konstruktor** ``public Bestellung(INachrichtenVersand versand)``: Die Abhängigkeit (der Versand) wird von **außen hineingegeben** (Konstruktor-Injection). In Stück A erzeugt die Klasse sie selbst: ``= new EmailVersand();``.
2. **A:** Die Klasse ``Bestellung`` entscheidet selbst – immer E-Mail. Das Hauptprogramm hat keine Wahl. **B:** Das **Hauptprogramm** entscheidet (``new EmailVersand()`` oder ``new SmsVersand()``) und steckt alles zusammen (Composition Root). In B ist die Kontrolle **umgedreht** → Inversion of Control; DI ist die Technik dafür.
3. **A:** Die Klasse ``Bestellung`` muss umgeschrieben werden (Feldtyp und ``new`` ändern) – und danach kann sie keine E-Mails mehr schicken. **B:** Nur eine neue Klasse ``PushVersand : INachrichtenVersand`` schreiben und im Hauptprogramm ``new Bestellung(new PushVersand())`` – ``Bestellung`` bleibt unverändert. Gegen ein Interface programmiert ist **Stück B**: ``Bestellung`` kennt nur ``INachrichtenVersand`` (das *Was*), in A die konkrete Klasse ``EmailVersand`` (das *Wie*).
4. **Stück B (DI):** umgedreht ist, **wer erzeugt** – ``Program`` wählt und erzeugt den Versand. Den **Ablauf** bestimmt aber weiter ``Bestellung``: Sie ruft ``Senden`` selbst auf. **Sort:** umgedreht ist, **wer wann aufruft** – wir rufen nur ``Sort()``, und ``Sort`` entscheidet, wann und wie oft **unser** ``CompareTo`` läuft (Rückruf, „Don't call us, we call you“). Beides ist IoC, aber nur das erste ist DI.
5. **Stück B** ist besser:
   * **austauschbar:** neuer Versandweg ohne Änderung an ``Bestellung``,
   * **testbar:** ein Fake statt echter E-Mails (siehe Unit Testing),
   * **sichtbar:** Am Konstruktor sieht man sofort, was ``Bestellung`` braucht,
   * **gegen ein Interface programmiert:** ``Bestellung`` hängt nur vom Vertrag ab, nicht von einer konkreten Klasse.

   Stück A ist kürzer – das ist aber nur bei einem winzigen Programm ein Vorteil, das sich nie ändert.
