using System;

public class Teacher : SchoolMember
{
    public string Subject { get; set; }

    public Teacher(string name, int id, string subject) : base(name, id)
    {
        Subject = subject;
    }

    public override void PerformRole()
    {
        Console.WriteLine($"{Name} is facilitating a hands-on lab in {Subject}.");
    }

    public override void DisplayProfile()
    {
        Console.WriteLine($"[FACULTY] ID: {IdNumber} | Name: {Name} | Subject: {Subject}");
    }
}