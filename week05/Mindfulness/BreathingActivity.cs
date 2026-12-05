
using System;
using System.Threading;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base("Breathing Activity",
        "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)
        {
            Console.WriteLine();
            Console.WriteLine("Breathe in...");
            
            int remaining = (int)(endTime - DateTime.Now).TotalSeconds;
            int count = Math.Min(4, remaining);

            ShowCountDown(count);

            if (DateTime.Now >= endTime)
            {
                break;
            }

            Console.WriteLine();
            Console.WriteLine("Breathe out...");

            remaining = (int)(endTime - DateTime.Now).TotalSeconds;
            count = Math.Min(4, remaining);

            ShowCountDown(count);
        }

        DisplayEndingMessage();
    }
}
