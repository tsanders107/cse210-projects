public abstract class Goals
{
    private string _title;
    private string _description;
    private int _points;

    public Goals(string title, string description, int points)
    {
        _title = title;
        _description = description;
        _points = points;
    }

     public string GetTitle()
    {
        return _title;
    }

    public string GetDescription()
{
    return _description;
}

    public int GetPoints()
    {
        return _points;
    }

    public abstract void Display();

    public abstract int RecordEvent();

    public abstract string GetSave();
}