using System;

public abstract class SchoolMember
{
    private string name;
    private int idNumber;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int IdNumber
    {
        get { return idNumber; }
        set
        {
            if (value > 0)
                idNumber = value;
            else
                idNumber = 1000; // Default fallback if an invalid ID is provided
        }
    }

    public SchoolMember(string memberName, int memberId)
    {
        Name = memberName;
        IdNumber = memberId;
    }

    // Abstract method: every child class must implement this
    public abstract void PerformRole();

    // Virtual method: child classes can override this
    public virtual void DisplayProfile()
    {
        Console.WriteLine($"ID: {IdNumber} | Name: {Name}");
    }
}