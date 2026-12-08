using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using ClassObjectMethods;

Student student1 = new Student();
student1.Name = "Amina";
student1.Age = 15;
student1.Course = "BIT";

Student.StudentCount = 1;

Console.WriteLine($"Student 1: {student1.Name} {student1.Age} {student1.Course}");
Console.WriteLine($"Total student count: {Student.StudentCount}");
Console.WriteLine();

Calculator calc = new Calculator();
calc.PrintWelcome();

int sum = calc.Add(5, 10);
Console.WriteLine($"Addition: {sum}");
Console.WriteLine($"Multiplication: {calc.Multiply(3, 6)}");
Console.WriteLine();

ParameterDemo demo = new ParameterDemo();
int score = 5;
demo.Increase(ref score);
Console.WriteLine($"Score after Increase(ref): {score}");

demo.GetFullName(out string fullName);
Console.WriteLine($"Full name from out: {fullName}");

Console.WriteLine($"Total:{demo.SumAll(1,2,3,4,5)}");
Console.WriteLine();

Player defaultPlayer = new Player();
Player configurePlayer = new Player("Amina", 5, "Good");

Console.WriteLine($"Default player: {defaultPlayer.PlayerName}, level {defaultPlayer.Level}, health {defaultPlayer.Health}");
Console.WriteLine($"Configured player: {configurePlayer.PlayerName}, level {configurePlayer.Level}, health {configurePlayer.Health}");
Console.WriteLine();

Console.Write("Enter a day (e.g. Sunday): ");
string? dayInput = Console.ReadLine();
string day = dayInput?.Trim() ?? "";

DayType dayType = day.Equals("Friday", StringComparison.OrdinalIgnoreCase) || day.Equals("Saturday", StringComparison.OrdinalIgnoreCase) ? DayType.Weekend : DayType.Weekday;
Console.WriteLine($"It is: {dayType}");
Book firstBook = new Book("The Hobbit", "J.R.R. Tolkien", 10.99);
Book secondBook = firstBook with
{
    Title = "The lord of the Rings",
    Price = 19.99
};

Console.WriteLine($"First book: {firstBook}");
Console.WriteLine($"Second book: {secondBook}");

(string title, string author, double price) = secondBook;
Console.WriteLine($"Deconstructed: {title} | {author} | {price}");
Console.WriteLine();

// Debugging
int marks = ReadNumber("Enter marks: ");
int total = ReadNumber("Enter total: ");

if (total == 0)
{
    Console.WriteLine("Total must be greater than zero.");
}
else
{
    double buggyPercentage = marks / total * 100;          // BUG: integer division first
    double correctPercentage = (double)marks / total * 100;

    Console.WriteLine($"Buggy percentage (integer division): {buggyPercentage}");
    Console.WriteLine($"Correct percentage: {correctPercentage:F2}%");
    Console.WriteLine("Breakpoints: before and after the calculation; press F10 to step.");
}
Console.WriteLine();
Console.WriteLine("Task 7 is a written research activity — see the workshop document.");

static int ReadNumber(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (int.TryParse(input, out int value) && value >= 0)
        {
            return value;
        }
        Console.WriteLine("Please enter a valid whole number.");
    }
}