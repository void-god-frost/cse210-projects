using System;


public class Activity
{
    private string _name;

    private string _description;

    protected int _duration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
        _duration = 0;
    }

    public void DisplayStartingMessage()
    {
        Console.WriteLine($"Activity: {_name}\nDescription: {_description}");
        Console.WriteLine("How long, in seconds, would you like  your session? ");
        string session = Console.ReadLine();
        int seconds = int.Parse(session);
        _duration = seconds;
        Console.WriteLine("Get Ready. . . .");
        ShowSpinner(5);

        
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine("Well done");
        Console.WriteLine($"You have completed another {_duration} seconds of the {_name}.");
        ShowSpinner(5);
    }

    public void ShowSpinner(int seconds)
    {
        DateTime stopAt = DateTime.Now.AddSeconds(seconds);
        while (DateTime.Now < stopAt)
        {
            Console.Write(".");
            Thread.Sleep(500);
        }
    }

    public void ShowCountDown(int seconds)
    {
        int remaining = seconds;

        while (remaining > 0)
        {
            Console.Write(remaining);
            Thread.Sleep(1000);

            Console.Write("\b \b");
            remaining = remaining -1;
        }


    }
}