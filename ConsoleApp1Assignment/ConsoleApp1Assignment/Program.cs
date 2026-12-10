using System;

class Program
{
    static void Main()
    {
        // --- While Loop Boolean Comparison ---
        Console.WriteLine("=== While Loop Example ===");
        int counter = 0;
        bool condition = true;

        while (condition)
        {
            Console.WriteLine($"While loop: counter = {counter}");
            counter++;
            if (counter >= 5)
            {
                condition = false; // stop the loop
            }
        }
        Console.WriteLine("While loop ended.\n");

        // --- Do...While Loop Boolean Comparison ---
        Console.WriteLine("=== Do...While Loop Example ===");
        int number = 0;
        bool userCondition = true;

        do
        {
            Console.Write("Enter a number (stop when 5): ");
            number = int.Parse(Console.ReadLine());

            if (number == 5)
            {
                userCondition = false; // stop the loop
            }
        }
        while (userCondition); // loop until number is 5

        Console.WriteLine("Do...While loop ended.");
    }
}
