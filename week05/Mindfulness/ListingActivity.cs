
using System;
using System.Collections.Generic;

public class ListingActivity : Activity
{
    private int _count;
    private List<string> _prompts;

    public ListingActivity()
        : base("Listing Activity",
        "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
        _count = 0;

        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?"
        };
    }

    public void GetRandomPrompt()
    {
        Random random = new Random();

        int number = random.Next(_prompts.Count);

        Console.WriteLine(_prompts[number]);
    }

    public List<string> GetListFromUser()
    {
        List<string> answers = new List<string>();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        Console.WriteLine();
        Console.WriteLine("Start listing items below.");
        Console.WriteLine("Press Enter after each item. Type 'done' to finish.");

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");

            string answer = Console.ReadLine();

            if (answer.ToLower() == "done")
            {
                break;
            }

            if (answer != "")
            {
                answers.Add(answer);
            }
        }

        _count = answers.Count;

        return answers;
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine();
        Console.WriteLine("List as many responses as you can to the following prompt:");

        GetRandomPrompt();

        Console.WriteLine();
        Console.WriteLine("You may begin in:");

        ShowCountDown(5);

        GetListFromUser();

        Console.WriteLine();
        Console.WriteLine($"You listed {_count} items!");

        DisplayEndingMessage();
    }
}
