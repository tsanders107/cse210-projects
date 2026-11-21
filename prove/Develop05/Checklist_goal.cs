public class Checklist_goal : Goals
{
    private int _timesCompleted;
    private int _target;
    private int _bonus;

    public Checklist_goal(string title, string description, int points, int target, int bonus)
    : base(title, description, points)
    {
        _timesCompleted = 0;
        _target = target;
        _bonus = bonus;
    }

    public override void Display()
    {
        string status = _timesCompleted >= _target ? "[X]" : "[ ]";

        Console.WriteLine($"{status} {GetTitle()} ({GetDescription()}) -- Completed {_timesCompleted}/{_target} times");
    }

    public override int RecordEvent()
    {
        if (_timesCompleted < _target)
        {
            _timesCompleted++;

            if (_timesCompleted == _target)
            {
                return GetPoints() + _bonus;
            }

            return GetPoints();
        }

        return 0;
    }

    public override string GetSave()
    {
        return $"ChecklistGoal|{GetTitle()}|{GetDescription()}|{GetPoints()}|{_timesCompleted}|{_target}|{_bonus}";
    }

}