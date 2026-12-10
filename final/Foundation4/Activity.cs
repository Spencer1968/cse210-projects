class Activity
{
    private string _date;
    private double _minutes;

    public Activity(string date, double minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    protected string GetDate()
    {
        return _date;
    }

    protected double GetMinutes()
    {
        return _minutes;
    }

    public virtual double GetDistance()
    {
        return 0;
    }

    public virtual double GetSpeed()
    {
        return 0;
    }

    public virtual double GetPace()
    {
        return 0;
    }

    protected virtual string GetActivityName()
    {
        return "Activity";
    }

    public virtual string GetSummary()
    {
        return $"{GetDate()} {GetActivityName()} ({GetMinutes()} min) - Distance {GetDistance():0.0} miles, Speed {GetSpeed():0.0} mph, Pace: {GetPace():0.0} min per mile";
    }
}