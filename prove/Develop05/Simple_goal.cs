public class Simple_goal : Goals
{
    private bool _isComplete; // Add this ABOVE the constructor

    public Simple_goal(string title, string description, int points)
        : base(title, description, points)
    {
        _isComplete = false; // Add this INSIDE the constructor
    }

    public override void Display()
    {
        string status = _isComplete ? "[X]" : "[ ]";

        Console.WriteLine($"{status} {GetTitle()} ({GetDescription()})");
    }

    public override int RecordEvent()
    {
        if (!_isComplete)
        {
            _isComplete = true;
            return GetPoints();
        }

        return 0;
    }

    public override string GetSave()
    {
        return $"SimpleGoal|{GetTitle()}|{GetDescription()}|{GetPoints()}|{_isComplete}";
    }
}