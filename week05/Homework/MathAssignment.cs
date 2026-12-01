using System;


public class MathAssignment : Assignment
{
    private string _textbookSection;

    private string _problems;


    public MathAssignment(string name, string topic, string textbookSection, string Problems) : base (name, topic)
    {
        _textbookSection = textbookSection;
        _problems = Problems;
    }

    public string GetHomeworkList()
    {
       return $"\n{GetSummary()}\nSection {_textbookSection} Problems {_problems}\n"; 
    }
}