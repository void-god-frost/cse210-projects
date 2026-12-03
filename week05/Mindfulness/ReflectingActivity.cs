using System;
using System.Collections.Generic;


public class ReflectingActivity : Activity
{
    private List<string> _prompt;

    private List<string> _questions;

    private Random _random = new Random();

    public ReflectingActivity(string name, string description) : base(name, description)
    {
        _prompt = new List<string>();
        _questions = new List<string>();

        _prompt.Add("Think of a time when you stood up for someone else.");
        _prompt.Add("Think of a time when you did something really difficult.");
        _prompt.Add("Think of a time when you helped someone in need.");
        _prompt.Add("Think of a time when you did something truly selfless.");
        _prompt.Add("Think of a time when you overcame a fear or self-doubt.");
        _prompt.Add("Think of a time when you stayed patient in a frustrating situation.");
        _prompt.Add("Think of a time when you learned something valuable from a mistake.");
        _prompt.Add("Think of a time when you took initiative without being asked.");
        _prompt.Add("Think of a time when you kept going even when you wanted to quit.");
        _prompt.Add("Think of a time when you made someone's day a little brighter.");
        _prompt.Add("Think of a time when you adapted quickly to an unexpected change.");
        _prompt.Add("Think of a time when you listened deeply to someone who was struggling.");
        _prompt.Add("Think of a time when you stood by a decision you knew was right.");
        _prompt.Add("Think of a time when you solved a problem that felt overwhelming at first.");
        _prompt.Add("Think of a time when you showed kindness to yourself during a tough moment.");

        _questions.Add("Why was this experience meaningful to you?");
        _questions.Add("Have you ever done anything like this before?");
        _questions.Add("How did you get started?");
        _questions.Add("How did you feel when it was complete?");
        _questions.Add("What made this time different than other times when you were not as successful?");
        _questions.Add("What is your favorite thing about this experience?");
        _questions.Add("What could you learn from this experience that applies to other situations?");
        _questions.Add("What did you learn about yourself through this experience?");
        _questions.Add("How can you keep this experience in mind in the future?");
        _questions.Add("What challenged you the most during that moment, and how did you handle it?");
        _questions.Add("Who else was affected by what you did, and how did they respond?");
        _questions.Add("What strength or skill did you rely on most in that situation?");
        _questions.Add("If you faced that same situation again today, what would you do the same or differently?");
        _questions.Add("What helped you stay focused or motivated when things got tough?");
        _questions.Add("How has that experience shaped how you approach similar moments now?");
    }

    public void Run()
    {
        DisplayStartingMessage();
        DisplayPrompt();
        DisplayQuestions();
        DisplayEndingMessage();
        
    }

    public string GetRandomPrompt()
    {
        int index = _random.Next(_prompt.Count);
        return _prompt[index];
    }

    public string GetRandomQuestion()
    {
        int index = _random.Next(_questions.Count);
        return _questions[index];
    }

    public void DisplayPrompt()
    {
        string prompt = GetRandomPrompt();
        Console.WriteLine($"Prompt Text: {prompt}\n<Press Enter to continue>");
        Console.ReadLine();
        ShowSpinner(5);

    }

    public void DisplayQuestions()
    {
        DateTime endTime = DateTime.Now.AddSeconds(_duration);
        while (DateTime.Now < endTime)
        {
            string question = GetRandomQuestion();
            Console.WriteLine($"Question: {question}");
            Console.Write($"Be ready in. . . .  ");
            ShowCountDown(5);
            if (DateTime.Now >= endTime)
            {
                Console.WriteLine("Times Up.");
                break;
            }
            Console.Write("Your Response: ");
            Console.ReadLine();
        }
    }

}