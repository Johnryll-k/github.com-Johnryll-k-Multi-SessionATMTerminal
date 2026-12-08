using System;

public class Student : SchoolMember
{
    public string Strand { get; set; }

    public Student(string name, int id, string strand) : base(name, id)
    {
        Strand = strand;
    }

    public override void PerformRole()
    {
        Console.WriteLine($"{Name} ({Strand}) is coding a C# console project in VS Code.");
    }

    public override void DisplayProfile()
    {
        Console.WriteLine($"[STUDENT] ID: {IdNumber} | Name: {Name} | Strand: {Strand}");
    }
}