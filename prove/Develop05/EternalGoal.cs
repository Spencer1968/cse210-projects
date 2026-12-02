class EternalGoal : BaseGoal
{
    private int _numberOfCompletions;

    public EternalGoal(string name, string description, int points, int completions)
    {
    }

    public EternalGoal() : base("EternalGoal")
    {
    }

    public override int RecordEvent()
    {
        return 0;
    }
}