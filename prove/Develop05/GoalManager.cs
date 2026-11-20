
using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        int choice = 0;

        while (choice != 6)
        {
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

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }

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
                    Console.WriteLine("Thanks for playing Eternal Quest!");
                    break;

                default:
                    Console.WriteLine("Please choose a number from 1 to 6.");
                    break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        // Creativity: Leveling system based on total points.
        int level = (_score / 500) + 1;

        Console.WriteLine();
        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Your current level is: {level}");

        int pointsToNextLevel = 500 - (_score % 500);

        Console.WriteLine(
            $"Points needed for next level: {pointsToNextLevel}"
        );
    }

    public void CreateGoal()
    {
        Console.WriteLine();
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");

        Console.Write("Which type of goal would you like to create? ");

        if (!int.TryParse(Console.ReadLine(), out int goalType) ||
            goalType < 1 || goalType > 3)
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine() ?? "";

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Goal name cannot be empty.");
            return;
        }

        Console.Write("What is the amount of points? ");

        if (!int.TryParse(Console.ReadLine(), out int points) ||
            points < 0)
        {
            Console.WriteLine("Please enter a valid point value.");
            return;
        }

        Goal newGoal;

        if (goalType == 1)
        {
            newGoal = new SimpleGoal(name, description, points);
        }
        else if (goalType == 2)
        {
            newGoal = new EternalGoal(name, description, points);
        }
        else
        {
            Console.Write("How many times must this goal be completed? ");

            if (!int.TryParse(Console.ReadLine(), out int target) ||
                target <= 0)
            {
                Console.WriteLine("Target must be greater than zero.");
                return;
            }

            Console.Write("What is the bonus for completing the goal? ");

            if (!int.TryParse(Console.ReadLine(), out int bonus) ||
                bonus < 0)
            {
                Console.WriteLine("Invalid bonus amount.");
                return;
            }

            newGoal = new ChecklistGoal(
                name,
                description,
                points,
                target,
                bonus
            );
        }

        _goals.Add(newGoal);

        Console.WriteLine("Goal created successfully!");
    }

    public void ListGoals()
    {
        Console.WriteLine();
        Console.WriteLine("The goals are:");

        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {_goals[i].GetDetailsString()}"
            );
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You need to create a goal first.");
            return;
        }

        ListGoals();

        Console.Write("Which goal did you accomplish? ");

        if (!int.TryParse(Console.ReadLine(), out int goalNumber))
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        if (goalNumber < 1 || goalNumber > _goals.Count)
        {
            Console.WriteLine("That goal does not exist.");
            return;
        }

        Goal selectedGoal = _goals[goalNumber - 1];

        if (selectedGoal.IsComplete())
        {
            Console.WriteLine("This goal is already completed!");
            return;
        }

        int earnedPoints = selectedGoal.RecordEvent();

        _score += earnedPoints;

        Console.WriteLine(
            $"Congratulations! You earned {earnedPoints} points!"
        );

        Console.WriteLine($"You now have {_score} points!");

        if (selectedGoal.IsComplete())
        {
            Console.WriteLine("Congratulations! Goal completed!");
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Filename cannot be empty.");
            return;
        }

        try
        {
            using (StreamWriter outputFile = new StreamWriter(filename))
            {
                outputFile.WriteLine(_score);

                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(
                        goal.GetStringRepresentation()
                    );
                }
            }

            Console.WriteLine("Goals saved successfully!");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Error saving goals: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Access denied: {ex.Message}");
        }
    }

    public void LoadGoals()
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

            if (lines.Length == 0)
            {
                Console.WriteLine("The file is empty.");
                return;
            }

            int loadedScore = int.Parse(lines[0]);

            if (loadedScore < 0)
            {
                throw new FormatException("Score cannot be negative.");
            }

            List<Goal> loadedGoals = new List<Goal>();

            for (int i = 1; i < lines.Length; i++)
            {
                string[] goalParts = lines[i].Split(':', 2);

                if (goalParts.Length != 2)
                {
                    throw new FormatException("Invalid goal data.");
                }

                string goalType = goalParts[0];
                string[] details = goalParts[1].Split('|');

                string name = details[0];
                string description = details[1];
                int points = int.Parse(details[2]);

                if (points < 0)
                {
                    throw new FormatException("Invalid point value.");
                }

                Goal loadedGoal;

                if (goalType == "SimpleGoal" && details.Length == 4)
                {
                    bool isComplete = bool.Parse(details[3]);

                    loadedGoal = new SimpleGoal(
                        name, description, points, isComplete
                    );
                }
                else if (goalType == "EternalGoal" &&
                         details.Length == 3)
                {
                    loadedGoal = new EternalGoal(
                        name, description, points
                    );
                }
                else if (goalType == "ChecklistGoal" &&
                         details.Length == 6)
                {
                    int target = int.Parse(details[3]);
                    int bonus = int.Parse(details[4]);
                    int amountCompleted = int.Parse(details[5]);

                    if (target <= 0 || bonus < 0 ||
                        amountCompleted < 0 || amountCompleted > target)
                    {
                        throw new FormatException("Invalid checklist data.");
                    }

                    loadedGoal = new ChecklistGoal(
                        name,
                        description,
                        points,
                        target,
                        bonus,
                        amountCompleted
                    );
                }
                else
                {
                    throw new FormatException("Unknown goal type.");
                }

                loadedGoals.Add(loadedGoal);
            }

            _goals = loadedGoals;
            _score = loadedScore;

            Console.WriteLine("Goals loaded successfully!");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Error loading goals: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Access denied: {ex.Message}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Invalid save file: {ex.Message}");
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("Invalid save file: Missing goal information.");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Invalid save file: Number is too large.");
        }
    }
}
