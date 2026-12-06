using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private const int PointsPerLevel = 1000;

    private List<Goal> _goals;
    private int _score;
    private string[] _levelTitles;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
        _levelTitles = new string[]
        {
            "Novice Quester",
            "Faithful Apprentice",
            "Steady Adventurer",
            "Valiant Champion",
            "Eternal Legend"
        };
    }

    public void Start()
    {
        Console.WriteLine("Welcome to the Eternal Quest!");
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoalDetails();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                    running = false;
                    Console.WriteLine("Keep going on your quest. Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid option. Please choose a number from 1 to 6.");
                    break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        int level = GetLevel();
        int pointsToNextLevel = level * PointsPerLevel - _score;

        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Level {level}: {GetLevelTitle(level)} ({pointsToNextLevel} points to the next level)");
    }

    public void ListGoalNames()
    {
        Console.WriteLine("The goals are:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet.");
            return;
        }

        Console.WriteLine("The goals are:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (bad habit)");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine();

        if (type != "1" && type != "2" && type != "3" && type != "4")
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.Write("What is the name of your goal? ");
        string name = Clean(Console.ReadLine());
        Console.Write("What is a short description of it? ");
        string description = Clean(Console.ReadLine());
        int points = AskForNumber("What is the amount of points associated with this goal? ");

        switch (type)
        {
            case "1":
                _goals.Add(new SimpleGoal(name, description, points));
                break;
            case "2":
                _goals.Add(new EternalGoal(name, description, points));
                break;
            case "3":
                int target = AskForNumber("How many times does this goal need to be accomplished for a bonus? ");
                int bonus = AskForNumber("What is the bonus for accomplishing it that many times? ");
                _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
                break;
            case "4":
                _goals.Add(new NegativeGoal(name, description, points));
                break;
        }

        Console.WriteLine("Goal created!");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet. Create one first.");
            return;
        }

        ListGoalNames();
        int number = AskForNumber("Which goal did you accomplish? ");

        if (number < 1 || number > _goals.Count)
        {
            Console.WriteLine("That goal does not exist.");
            return;
        }

        Goal goal = _goals[number - 1];
        int oldLevel = GetLevel();
        int points = goal.RecordEvent();

        if (points == 0)
        {
            Console.WriteLine("That goal is already complete. No points earned.");
            return;
        }

        _score = Math.Max(0, _score + points);

        if (points > 0)
        {
            Console.WriteLine($"Congratulations! You have earned {points} points!");
        }
        else
        {
            Console.WriteLine($"Oh no! You lost {-points} points. Tomorrow is a new day!");
        }

        Console.WriteLine($"You now have {_score} points.");

        if (GetLevel() > oldLevel)
        {
            Console.WriteLine($"*** LEVEL UP! You are now Level {GetLevel()}: {GetLevelTitle(GetLevel())} ***");
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string file = Console.ReadLine();

        try
        {
            using (StreamWriter outputFile = new StreamWriter(file))
            {
                outputFile.WriteLine(_score);

                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(goal.GetStringRepresentation());
                }
            }

            Console.WriteLine("Goals saved.");
        }
        catch (Exception exception)
        {
            Console.WriteLine($"The goals could not be saved: {exception.Message}");
        }
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string file = Console.ReadLine();

        try
        {
            string[] lines = File.ReadAllLines(file);
            int loadedScore = int.Parse(lines[0]);
            List<Goal> loadedGoals = new List<Goal>();

            for (int i = 1; i < lines.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(lines[i]))
                {
                    loadedGoals.Add(CreateGoalFromString(lines[i]));
                }
            }

            _score = loadedScore;
            _goals = loadedGoals;
            Console.WriteLine("Goals loaded.");
        }
        catch (Exception exception)
        {
            Console.WriteLine($"The goals could not be loaded: {exception.Message}");
        }
    }

    private Goal CreateGoalFromString(string line)
    {
        string[] parts = line.Split(':', 2);
        string type = parts[0];
        string[] details = parts[1].Split('|');

        switch (type)
        {
            case "SimpleGoal":
                return new SimpleGoal(details[0], details[1], int.Parse(details[2]), bool.Parse(details[3]));
            case "EternalGoal":
                return new EternalGoal(details[0], details[1], int.Parse(details[2]));
            case "ChecklistGoal":
                return new ChecklistGoal(details[0], details[1], int.Parse(details[2]),
                    int.Parse(details[4]), int.Parse(details[3]), int.Parse(details[5]));
            case "NegativeGoal":
                return new NegativeGoal(details[0], details[1], int.Parse(details[2]));
            default:
                throw new FormatException($"Unknown goal type: {type}");
        }
    }

    private int GetLevel()
    {
        return _score / PointsPerLevel + 1;
    }

    private string GetLevelTitle(int level)
    {
        int index = Math.Min(level - 1, _levelTitles.Length - 1);

        return _levelTitles[index];
    }

    private int AskForNumber(string question)
    {
        while (true)
        {
            Console.Write(question);

            if (int.TryParse(Console.ReadLine(), out int number) && number >= 0)
            {
                return number;
            }

            Console.WriteLine("Please enter a valid whole number.");
        }
    }

    // The separator used in the save file must not appear inside the text.
    private string Clean(string text)
    {
        return text.Replace("|", "/");
    }
}
