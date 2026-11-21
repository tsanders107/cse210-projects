public class Eternal_goal : Goals
{
    public Eternal_goal(string title, string description, int points)
    : base(title, description, points)
    {

    }

    public override void Display()
    {
        Console.WriteLine($"[ ] {GetTitle()} ({GetDescription()})");
    }

    public override int RecordEvent()
    {
        return GetPoints();
    }

    public override string GetSave()
    {
        return $"EternalGoal|{GetTitle()}|{GetDescription()}|{GetPoints()}";
    }

}