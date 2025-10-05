using System;

abstract class Food
{
    public int HappinessPoints { get; protected set; }
}

class Cram : Food
{
    public Cram()
    {
        HappinessPoints = 2;
    }
}

class Lembas : Food
{
    public Lembas()
    {
        HappinessPoints = 3;
    }
}

class Apple : Food
{
    public Apple()
    {
        HappinessPoints = 1;
    }
}

class Melon : Food
{
    public Melon()
    {
        HappinessPoints = 1;
    }
}

class HoneyCake : Food
{
    public HoneyCake()
    {
        HappinessPoints = 5;
    }
}

class Mushrooms : Food
{
    public Mushrooms()
    {
        HappinessPoints = -10;
    }
}

class OtherFood : Food
{
    public OtherFood()
    {
        HappinessPoints = -1;
    }
}

class FoodFactory
{
    public Food CreateFood(string name)
    {
        switch (name.ToLower())
        {
            case "cram": return new Cram();
            case "lembas": return new Lembas();
            case "apple": return new Apple();
            case "melon": return new Melon();
            case "honeycake": return new HoneyCake();
            case "mushrooms": return new Mushrooms();
            default: return new OtherFood();
        }
    }
}

abstract class Mood
{
    public abstract string Name { get; }
}

class Angry : Mood
{
    public override string Name
    {
        get { return "Angry"; }
    }
}

class Sad : Mood
{
    public override string Name
    {
        get { return "Sad"; }
    }
}

class Happy : Mood
{
    public override string Name
    {
        get { return "Happy"; }
    }
}

class Bliss : Mood
{
    public override string Name
    {
        get { return "Bliss"; }
    }
}

class MoodFactory
{
    public Mood CreateMood(int happinessPoints)
    {
        if (happinessPoints < -5)
            return new Angry();

        if (happinessPoints <= 0)
            return new Sad();

        if (happinessPoints <= 15)
            return new Happy();

        return new Bliss();
    }
}

class Program
{
    static void Main()
    {
        string line = Console.ReadLine();
        if (line.Length > 1000)
            throw new ArgumentException("Input exceeds 1000 characters.");

        string[] food = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (food.Length < 1 || food.Length > 100)
            throw new ArgumentOutOfRangeException("Number of food items must be between 1 and 100.");

        FoodFactory foodFactory = new FoodFactory();
        int totalHappiness = 0;

        for (int i = 0; i < food.Length; i++)
        {
            Food f = foodFactory.CreateFood(food[i]);
            totalHappiness += f.HappinessPoints;
        }

        MoodFactory moodFactory = new MoodFactory();
        Mood mood = moodFactory.CreateMood(totalHappiness);

        Console.WriteLine(totalHappiness);
        Console.WriteLine(mood.Name);
    }
}