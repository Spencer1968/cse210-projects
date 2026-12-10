class Cycling : Activity
{
    private double _speed;

    public Cycling(string date, double minutes, double speed)
    : base(date, minutes)
    {
        _speed = speed;
    }

    protected override string GetActivityName()
    {
        return "Cycling";
    }

    public override double GetSpeed()
    {
        return _speed;
    }

    public override double GetDistance()
    {
        return GetSpeed() * (GetMinutes() / 60);
    }

    public override double GetPace()
    {
        return 60 / GetSpeed();
    }
}