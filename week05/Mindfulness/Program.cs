
using System;

class Program
{
    static void Main(string[] args)
    {
        int choice = 0;

        // Creativity: Keep track of completed activities during this session.
        int breathingCount = 0;
        int reflectingCount = 0;
        int listingCount = 0;

        while (choice != 4)
        {
            Console.Clear();

            Console.WriteLine("Welcome to the Mindfulness Program!");
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Start Breathing Activity");
            Console.WriteLine("2. Start Reflecting Activity");
            Console.WriteLine("3. Start Listing Activity");
            Console.WriteLine("4. Quit");
            Console.WriteLine();

            Console.Write("Select a choice from the menu: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Please enter a valid number.");
                Console.WriteLine("Press Enter to continue.");
                Console.ReadLine();
                continue;
            }

            if (choice == 1)
            {
                BreathingActivity breathing = new BreathingActivity();

                breathing.Run();

                breathingCount++;
            }
            else if (choice == 2)
            {
                ReflectingActivity reflecting = new ReflectingActivity();

                reflecting.Run();

                reflectingCount++;
            }
            else if (choice == 3)
            {
                ListingActivity listing = new ListingActivity();

                listing.Run();

                listingCount++;
            }
            else if (choice == 4)
            {
                Console.WriteLine();
                Console.WriteLine("Thank you for using the Mindfulness Program!");

                Console.WriteLine();
                Console.WriteLine("Your session summary:");
                Console.WriteLine($"Breathing activities: {breathingCount}");
                Console.WriteLine($"Reflecting activities: {reflectingCount}");
                Console.WriteLine($"Listing activities: {listingCount}");

                Console.WriteLine();
                Console.WriteLine("Goodbye!");
            }
            else
            {
                Console.WriteLine("Invalid choice. Please select 1, 2, 3, or 4.");
            }

            if (choice != 4)
            {
                Console.WriteLine();
                Console.WriteLine("Press Enter to return to the menu.");
                Console.ReadLine();
            }
        }
    }
}
