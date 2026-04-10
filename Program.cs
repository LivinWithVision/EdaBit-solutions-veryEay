using System;

//Same as lines 30 - 40, just small differences in the way things are done

Dog zeus = new Dog();
zeus.Bark();
int ageInDogYears = zeus.GetAgeInDogYears(5);
Console.WriteLine(ageInDogYears);
int ageInDogMonths = zeus.DogAgeInMonths(ageInDogYears);
Console.WriteLine(ageInDogMonths);

class Dog
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Breed { get; set; }
    public void Bark()
    {
        Console.WriteLine("Woof!");
    }
    public int GetAgeInDogYears(int x)
    {
        return (x * 7);
    }
    public int DogAgeInMonths(int x)
    {
        return (x * 12);
    }
}

//Dog zeus = new();
//zeus.Name = "Zeus";
//zeus.Age = 5;
//Console.Write($"{zeus.Name}, {zeus.Age}");

//class Dog
//{
//    public string Name { get; set; }
//    public int Age { get; set; }

//}

//Find the sum of two numbers

static int SumOfTwoNumbers(int x, int y);
{
    return (x + y);
}

static int DifferenceOfTwoNumbers(int x, int y)
{
    return (x - y);
}
Console.WriteLine(SumOfTwoNumbers(5, 7));

Console.WriteLine(DifferenceOfTwoNumbers(7, 5));

//Convert Minutes into Seconds

double seconds = ConvertMinutesIntoSeconds(10);
Console.WriteLine(seconds);

static double ConvertMinutesIntoSeconds(double minutes)
{
    return minutes * 60;
}

//Return the next number from the integer passed

int nextNumber = NextNumber(1);
Console.WriteLine(nextNumber);
static int NextNumber(int x)
{
    return x + 1;
}

//Return Current
int current = PowerVoltage(480, 20);
Console.WriteLine(current);

static int PowerVoltage(int x, int y)
{
    return x * y;
}

//Convert Age to Days
int ageInDays = ConvertAgeToDays(25);
Console.WriteLine(ageInDays);
static int ConvertAgeToDays(int x)
{
    return x * 365;
}

//Check if number is less than zero, return true if less than or equal to zero.
bool isLessThanOrEqualToZero = LessThanOrEqualToZero(-4);
Console.WriteLine(isLessThanOrEqualToZero);

static bool LessThanOrEqualToZero(int x)
{
    if (x <= 0)
    {
        return true;
    }
    else
    {
        return false;
    }
}

// Basic Variable Assignment
string name = "Mubashir";
string result = AddEdabit(name);
Console.WriteLine(result);

static string AddEdabit(string x)
{
    return x + "Edabit";
}