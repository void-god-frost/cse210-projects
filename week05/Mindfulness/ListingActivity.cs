using System;
using System.Collections.Generic;
using System.Linq.Expressions;

public class ListingActivity : Activity
{
    private int _count;

    private List<string> _prompts = new List<string>();

    private Random _random = new Random();

    public ListingActivity(string name, string description) : base (name, description)
    {
        _prompts.Add("Who are people that you appreciate?");
        _prompts.Add("What are personal strengths of yours?");
        _prompts.Add("Who are people that you have helped this week?");
        _prompts.Add("When have you felt the Holy Ghost this month?");
        _prompts.Add("Who are some of your personal heroes?");
        _prompts.Add("What are things you are grateful for today?");
        _prompts.Add("What are small moments from this week that made you smile?");
        _prompts.Add("What skills or talents have helped you overcome challenges?");
        _prompts.Add("Who are people who have encouraged or believed in you?");
        _prompts.Add("What are positive habits you have built over time?");
        _prompts.Add("What are places where you feel calm, safe, or energized?");
        _prompts.Add("What are accomplishments—big or simple—that you feel proud of?");
        _prompts.Add("What are acts of kindness others have shown you recently?");
        _prompts.Add("What are lessons you have learned that still guide you today?");
        _prompts.Add("What are things in your daily life that you often take for granted?");   
    }

    public void Run()
    {
        DisplayStartingMessage();
        GetRandomPrompt();
        ShowCountDown(5);
        List<string> listCount = GetListFromUser();
        _count = listCount.Count;
        Console.WriteLine($"Total List from user: {_count}");
        DisplayEndingMessage();
    }

    public void GetRandomPrompt()
    {
        int index = _random.Next(_prompts.Count);
        Console.WriteLine($"Prompt Text: {_prompts[index]}");

    }

    public List<string> GetListFromUser()
    {
        DateTime endTime = DateTime.Now.AddSeconds(_duration);
        List<string> items = new List<string>();
        while (DateTime.Now < endTime)
        {
            Console.Write("Enter your list > ");
            string list = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(list))
            {
                items.Add(list);
            }
        }
        return items;
    }
}