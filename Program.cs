using System;

class Program
{
    static void Main()
    {
        // Create a new Employee object
        Employee employee = new Employee();

        // Initialize properties
        employee.FirstName = "Sample";
        employee.LastName = "Student";
        employee.Id = 1;

        // Call the inherited method from the Person class
        employee.SayName();

        Console.ReadKey();
    }
}