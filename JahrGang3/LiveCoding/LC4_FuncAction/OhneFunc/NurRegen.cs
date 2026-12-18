public class NurRegen : IMessungFilter
{
    public bool Passt(Messung m)
    {
        return m.RegenMm > 0;
    }
}
