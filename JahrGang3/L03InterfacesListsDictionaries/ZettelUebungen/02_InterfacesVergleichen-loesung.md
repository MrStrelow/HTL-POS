**Lösung Zettelübung: Verschiedene Fahrzeuge vergleichen 🚗🏍️**

```csharp
List<IFahrzeug> fuhrpark = new List<IFahrzeug>();
...
fuhrpark.Sort();
...
public interface IFahrzeug : IComparable<IFahrzeug>
{
    string Name { get; }
    int Ps { get; }
}

public class Auto : IFahrzeug
{
    ...
    public int CompareTo(IFahrzeug? other)
    {
        if (other == null) { return 1; }
        return Ps.CompareTo(other.Ps);
    }
}
```

1. ``Roller 15 | Tourer 110 | Kombi 150 | Sportwagen 420 |``
2. ``-1`` (``15.CompareTo(150)``). Eine Zahl **< 0** heißt: der Roller kommt **vor** dem Kombi. 0 hieße gleich, > 0 danach. ``Sort`` fragt immer zwei Elemente so und ordnet sie danach.
3. ``Sort`` wirft eine ``InvalidOperationException`` („Failed to compare two elements in the array“). Die Liste ist eine ``List<IFahrzeug>`` – ``Sort`` sieht nur den Typ ``IFahrzeug``, und **der** verspricht keine Vergleichbarkeit. Dass ``Auto`` und ``Motorrad`` es können, weiß ``Sort`` nicht. Darum erbt das **Interface** den Vertrag: ``interface IFahrzeug : IComparable<IFahrzeug>``. Das ``IFahrzeug`` in ``IComparable<IFahrzeug>`` sorgt dafür, dass ``CompareTo`` **jedes** Fahrzeug bekommt – ein Auto kann sich mit einem Motorrad vergleichen.
