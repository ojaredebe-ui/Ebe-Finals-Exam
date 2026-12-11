using System;
using System.Collections.Generic;
using System.Linq;

class TournamentRankingSystem
{

    static HashSet<string> registeredIds = new HashSet<string>();


    static Dictionary<string, (string Name, int Score)> participants = new Dictionary<string, (string, int)>();

    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("  Tournament Ranking Management System  ");
            Console.WriteLine("========================================");
            Console.WriteLine("[1] Register Participant");
            Console.WriteLine("[2] Search Participant");
            Console.WriteLine("[3] Display All Participants");
            Console.WriteLine("[4] Display Top Scorer");
            Console.WriteLine("[5] Exit");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    RegisterParticipant();
                    break;
                case "2":
                    SearchParticipant();
                    break;
                case "3":
                    DisplayAllParticipants();
                    break;
                case "4":
                    DisplayTopScorer();
                    break;
                case "5":
                    Console.WriteLine("Exiting the system.");
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }


    static void RegisterParticipant()
    {
        Console.Write("Enter Participant ID: ");
        string id = Console.ReadLine().Trim().ToUpper();

        if (string.IsNullOrEmpty(id))
        {
            Console.WriteLine("ID cannot be empty.");
            return;
        }


        if (registeredIds.Contains(id))
        {
            Console.WriteLine($"Participant with ID '{id}' already exists. Duplicate not allowed.");
            return;
        }

        Console.Write("Enter Participant Name: ");
        string name = Console.ReadLine().Trim();

        if (string.IsNullOrEmpty(name))
        {
            Console.WriteLine("Name cannot be empty.");
            return;
        }

        Console.Write("Enter Score: ");
        if (!int.TryParse(Console.ReadLine(), out int score) || score < 0)
        {
            Console.WriteLine("Invalid score.");
            return;
        }

        registeredIds.Add(id);
        participants[id] = (name, score);

        Console.WriteLine($"Participant '{name}' (ID: {id}) registered successfully with score {score}.");
    }


    static void SearchParticipant()
    {
        Console.Write("Enter Participant ID to search: ");
        string id = Console.ReadLine().Trim().ToUpper();

        if (participants.TryGetValue(id, out var data))
        {
            Console.WriteLine("\n===== Participant Found =====");
            Console.WriteLine($"ID   : {id}");
            Console.WriteLine($"Name : {data.Name}");
            Console.WriteLine($"Score: {data.Score}");
        }
        else
        {
            Console.WriteLine($"No participant found with ID '{id}'.");
        }
    }

    static void DisplayAllParticipants()
    {
        if (participants.Count == 0)
        {
            Console.WriteLine("No participants registered yet.");
            return;
        }

        Console.WriteLine("\n===== All Participants =====");
        Console.WriteLine($"{"ID",-10} {"Name",-20} {"Score",-10}");
        Console.WriteLine(new string('-', 40));

        foreach (var kvp in participants.OrderBy(p => p.Key))
        {
            Console.WriteLine($"{kvp.Key,-10} {kvp.Value.Name,-20} {kvp.Value.Score,-10}");
        }

        Console.WriteLine($"\nTotal Participants: {participants.Count}");
    }

    static void DisplayTopScorer()
    {
        if (participants.Count == 0)
        {
            Console.WriteLine("No participants registered yet.");
            return;
        }

        int maxScore = participants.Values.Max(p => p.Score);

        var topScorers = participants
            .Where(p => p.Value.Score == maxScore)
            .OrderBy(p => p.Key)
            .ToList();

        Console.WriteLine("\n===== Top Scorer =====");
        Console.WriteLine($"Highest Score: {maxScore}");
        Console.WriteLine($"Number of Top Scorers: {topScorers.Count}");
        Console.WriteLine();

        Console.WriteLine($"{"ID",-10} {"Name",-20} {"Score",-10}");
        Console.WriteLine(new string('-', 40));

        foreach (var scorer in topScorers)
        {
            Console.WriteLine($"{scorer.Key,-10} {scorer.Value.Name,-20} {scorer.Value.Score,-10}");
        }
    }
}