using System;

class Program
{
    static void Main(string[] args)
    {
        // Polymorphism: Base class type holding derived class objects
        SchoolMember member1 = new Teacher("Mr. Cruz", 2045, "Computer Programming II");
        SchoolMember member2 = new Student("Angela Reyes", 1082, "TVL-ICT");

        // Encapsulation check: Passing a negative ID (-5) triggers the property's validation rule
        SchoolMember member3 = new Student("Marco Santos", -5, "TVL-ICT");

        // Store all objects in a single parent-type array
        SchoolMember[] directory = { member1, member2, member3 };

        foreach (SchoolMember person in directory)
        {
            person.DisplayProfile();
            person.PerformRole();
            Console.WriteLine("--------------------------------------------------");
        }
    }
}