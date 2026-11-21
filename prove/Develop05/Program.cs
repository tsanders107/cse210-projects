using System;


using System;
using System.Collections.Generic;
using System.IO;

// Creativity: Added a leveling system that gives the user a new
// level for every 500 points earned.

class Program
{
    static List<Goals> goals = new List<Goals>();
    static int score = 0;

    static void Main(string[] args)
    {
        int choice = 0;

        while (choice != 6)
        {
            Console.WriteLine();
            Console.WriteLine($"You have {score} points.");
            Console.WriteLine($"Your current level is {score / 500 + 1}.");
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }

            Console.WriteLine($"You selected option {choice}");

            switch (choice)
            {
                case 1:
                    CreateGoal();
                    break;
                case 2:
                    ListGoals();
                    break;
                case 3:
                    SaveGoals();
                    break;
                case 4:
                    LoadGoals();
                    break;
                case 5:
                    RecordEvent();
                    break;
                case 6:
                    Console.WriteLine("Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    static void CreateGoal()
    {
        Console.WriteLine();
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");

        if (!int.TryParse(Console.ReadLine(), out int type)
            || type < 1 || type > 3)
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.Write("What is the name of your goal? ");
        string title = Console.ReadLine() ?? "";

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine() ?? "";

        Console.Write("What is the amount of points associated with this goal? ");
        if (!int.TryParse(Console.ReadLine(), out int points) || points < 0)
        {
            Console.WriteLine("Please enter a valid point amount.");
            return;
        }

        if (type == 1)
        {
            goals.Add(new Simple_goal(title, description, points));
        }
        else if (type == 2)
        {
            goals.Add(new Eternal_goal(title, description, points));
        }
        else if (type == 3)
        {
            Console.Write("How many times does this goal need to be accomplished? ");
            if (!int.TryParse(Console.ReadLine(), out int target) || target <= 0)
            {
                Console.WriteLine("Please enter a valid target.");
                return;
            }

            Console.Write("What is the bonus for accomplishing it that many times? ");
            if (!int.TryParse(Console.ReadLine(), out int bonus) || bonus < 0)
            {
                Console.WriteLine("Please enter a valid bonus.");
                return;
            }

            goals.Add(new Checklist_goal(title, description, points, target, bonus));
        }

        Console.WriteLine("Goal created successfully!");
    }

    static void ListGoals()
    {
        Console.WriteLine();
        Console.WriteLine("The goals are:");

        if (goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet.");
            return;
        }

        for (int i = 0; i < goals.Count; i++)
        {
            Console.Write($"{i + 1}. ");
            goals[i].Display();
        }
    }

    static void RecordEvent()
    {
        if (goals.Count == 0)
        {
            Console.WriteLine("You have no goals to record.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("The goals are:");

        for (int i = 0; i < goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {goals[i].GetTitle()}");
        }

        Console.Write("Which goal did you accomplish? ");

        if (!int.TryParse(Console.ReadLine(), out int number)
            || number < 1 || number > goals.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        int oldLevel = score / 500 + 1;

        int earnedPoints = goals[number - 1].RecordEvent();
        score += earnedPoints;

        Console.WriteLine($"Congratulations! You earned {earnedPoints} points!");
        Console.WriteLine($"You now have {score} points.");

        int newLevel = score / 500 + 1;

        if (newLevel > oldLevel)
        {
            Console.WriteLine($"LEVEL UP! You reached level {newLevel}!");
        }
    }

    static void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Please enter a filename.");
            return;
        }

        try
        {
            using (StreamWriter writer = new StreamWriter(filename))
            {
                writer.WriteLine(score);

                foreach (Goals goal in goals)
                {
                    writer.WriteLine(goal.GetSave());
                }
            }

            Console.WriteLine("Goals saved successfully!");
        }
        catch (IOException)
        {
            Console.WriteLine("Unable to save the file.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("You do not have permission to save this file.");
        }
    }

    static void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine() ?? "";

        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);
            int loadedScore = int.Parse(lines[0]);
            List<Goals> loadedGoals = new List<Goals>();

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');

                string type = parts[0];
                string title = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);

                if (type == "SimpleGoal")
                {
                    bool completed = bool.Parse(parts[4]);

                    Simple_goal goal = new Simple_goal(title, description, points);

                    if (completed)
                    {
                        goal.RecordEvent();
                    }

                    loadedGoals.Add(goal);
                }
                else if (type == "EternalGoal")
                {
                    loadedGoals.Add(new Eternal_goal(title, description, points));
                }
                else if (type == "ChecklistGoal")
                {
                    int timesCompleted = int.Parse(parts[4]);
                    int target = int.Parse(parts[5]);
                    int bonus = int.Parse(parts[6]);

                    Checklist_goal goal = new Checklist_goal(
                        title, description, points, target, bonus);

                    for (int j = 0; j < timesCompleted; j++)
                    {
                        goal.RecordEvent();
                    }

                    loadedGoals.Add(goal);
                }
            }

            goals = loadedGoals;
            score = loadedScore;

            Console.WriteLine("Goals loaded successfully!");
        }
        catch (Exception ex) when (
            ex is IOException ||
            ex is UnauthorizedAccessException ||
            ex is FormatException ||
            ex is IndexOutOfRangeException ||
            ex is ArgumentException)
        {
            Console.WriteLine("Unable to load goals. Check the file format.");
        }
    }
}
