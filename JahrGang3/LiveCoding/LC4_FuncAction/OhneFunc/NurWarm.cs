public class NurWarm : IMessungFilter
{
    private double _grenze;

    public NurWarm(double grenze = 20)
    {
        _grenze = grenze;
    }

    public bool Passt(Messung m)
    {
        return m.Temperatur >= _grenze;
    }
}
