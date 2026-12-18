**Lösung Zettelübung: Die Türklingel 🔔**

1. Ausgabe (echter Lauf):
```
Ding-Dong (Post)
Ding-Dong (Oma)
Hund bellt
Tür öffnen für Oma
Ding-Dong (Max)
Tür öffnen für Max
```
   Bei „Post“ hat noch niemand abonniert. Bei „Oma“ reagieren beide Handler in der Reihenfolge der Anmeldung. Vor „Max“ wird `Hund` abbestellt.

2. * **Event:** `public event Action<string>? Gelaeutet;`
   * **Handler:** die Methode `Hund` und die Lambda `name => Console.WriteLine(...)`
   * **Auslösen:** `Gelaeutet?.Invoke(name);` in `Druecken`

3. Ohne Abonnenten ist `Gelaeutet` noch `null`. Der Operator `?.` ruft `Invoke` nur auf, wenn das Event nicht `null` ist. Ohne `?.` gäbe es eine `NullReferenceException`.

4. Fehler **CS0070**: Ein Event darf von außen nur links von `+=` oder `-=` stehen. Mit `=` würden **alle** anderen Anmeldungen gelöscht, und von außen könnte man das Event sogar selbst auslösen. `event` sorgt dafür: abonnieren und abbestellen darf jeder, **auslösen nur die Klingel selbst**.

5. `public void Druecken(string name, Action<string> danach)`
   Unterschiede (einer genügt):
   * Ein **Callback** wird bei **jedem Aufruf** mitgegeben und gilt nur für diesen Aufruf. Ein **Event** abonniert man **einmal** mit `+=`, es gilt bis `-=`.
   * Ein Callback ist meist **eine** Funktion, ein Event kann **viele** Abonnenten haben.
