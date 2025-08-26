// See https://aka.ms/new-console-template for more information


// Write a menu driven application to perform calculation functions like addition, subtraction, multiplication, and division.
using System;
class simpleCalculator
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("Simple Calculator");
            Console.WriteLine("A. Addition");
            Console.WriteLine("S. Subtraction");
            Console.WriteLine("M. Multiplication");
            Console.WriteLine("D. Division");
            Console.WriteLine("E. Exit");
            Console.Write("Choose an option (A, S, M, D, E): ");
            string choice = Console.ReadLine();
            if (choice == "E")
            {
                break;
            }

       
            Console.Write("Enter first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());
            switch (choice)
            {
                case "A":
                    Console.WriteLine($"Result: {num1 + num2}");
                    break;
                case "S":
                    Console.WriteLine($"Result: {num1 - num2}");
                    break;
                case "M":
                    Console.WriteLine($"Result: {num1 * num2}");
                    break;
                case "D":
                    if (num2 != 0)
                    {
                        Console.WriteLine($"Result: {num1 / num2}");
                    }
                    else
                    {
                        Console.WriteLine("Error: Division by zero is not allowed.");
                    }
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please select a valid option.");
                    break;
            }
            

            // Call them appropriately when user selects the option. Give the user the option to continue or exit the program.
        }
    }
}