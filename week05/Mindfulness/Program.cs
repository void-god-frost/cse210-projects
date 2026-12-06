using System;
using System.Net;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine(" 1.  Start breathing activity");
            Console.WriteLine(" 2.  Start reflecting Activity");
            Console.WriteLine(" 3.  Start Listing Activity");
            Console.WriteLine(" 4.  Quit");
            Console.Write("Select a choice from the menu: ");
            string option = Console.ReadLine();
            int optionInInt = int.Parse(option);

            if (optionInInt == 1)
            {
                BreathingActivity breathingActivity = new BreathingActivity("Breathing Activity\n","\nThis activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.");
                breathingActivity.Run();
            }
            else if (optionInInt == 2)
            {
                ReflectingActivity reflectingActivity = new ReflectingActivity("Reflecting Activity\n","\nThis activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life");
                reflectingActivity.Run();
            }
            else if (optionInInt == 3)
            {
                ListingActivity listingActivity = new ListingActivity("Listing Activity","This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.");
                listingActivity.Run();
                
            }

            else if (optionInInt == 4)
            {
                break;
            }
            else
            {
                Console.WriteLine("Please Enter an integer as your response");
            }
        }
    }
}