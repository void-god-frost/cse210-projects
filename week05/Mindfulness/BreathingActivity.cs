using System.Runtime.CompilerServices;


public class BreathingActivity : Activity
{
    public BreathingActivity(string name, string description) : base (name, description)
    {
    }

    public void Run()
    {
        DisplayStartingMessage();
        DateTime endTime = DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            Console.WriteLine();
            Console.Write($"Breathe In. . . ");
            ShowCountDown(3);
            if (DateTime.Now >= endTime)
            {
                break;
            }

            Console.WriteLine();
            Console.Write("Breathe out. . . ");
            ShowCountDown(3);

            DisplayEndingMessage();
        }
    }
}