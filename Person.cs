using System;

// This class represents a person
public class Person
{
    // Property for the first name
    public string FirstName { get; set; }

    // Property for the last name
    public string LastName { get; set; }

    // Method that prints the person's full name
    public void SayName()
    {
        Console.WriteLine("Name: " + FirstName + " " + LastName);
    }
}