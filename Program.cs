using System;

public class Bunny
{
    public string Name;
    public bool LikesCarrots;
    public bool LikesHumans;
}

class Program
{
    static void Main()
    {
        Bunny bunny1 = new Bunny();

        bunny1.Name = "Bo";
        bunny1.LikesCarrots = true;
        bunny1.LikesHumans = false;

        Console.WriteLine("Name: " + bunny1.Name);
        Console.WriteLine("Likes Carrots: " + bunny1.LikesCarrots);
        Console.WriteLine("Likes Humans: " + bunny1.LikesHumans);
    }
}