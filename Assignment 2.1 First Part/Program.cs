public class Pet
{
    public string Name { get; set; } = "";
    public int Age { get; set; }

    public void Eat()
    {
        Console.WriteLine($"{Name} is eating.");
    }
}

public class Dog : Pet
{
    public void Bark()
    {
        Console.WriteLine($"{Name} is barking.");
    }
}

public class Hound : Dog
{
    public void TrackScent()
    {
        Console.WriteLine($"{Name} is tracking a scent.");
    }
}

public class Beagle : Hound
{
    public string CoatColor { get; set; } = "";

    public void Howl()
    {
        Console.WriteLine($"{Name} is howling.");
    }
} 