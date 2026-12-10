class Swimming : Activity
{
    private int _laps;

    public Swimming(string date, double minutes, int laps)
    : base(date, minutes)
    {
        _laps = laps;
    }

    protected override string GetActivityName()
    {
        return "Swimming";
    }

    public override double GetDistance()
    {
        return _laps * 50.0 / 1000 * 0.62;
    }

    public override double GetSpeed()
    {
        return (GetDistance() / GetMinutes()) * 60;
    }

    public override double GetPace()
    {
        return GetMinutes() / GetDistance();
    }
}