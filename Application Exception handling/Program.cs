
using System;

namespace Exceptions_System_ApplicationException
{
    // Custom Exception Class
    public class InvalidAgeException : ApplicationException
    {
        // Default constructor
        public InvalidAgeException()
            : base("Age is invalid!")
        {
        }

        // Custom message constructor
        public InvalidAgeException(string message)
            : base(message)
        {
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== APPLICATION EXCEPTION EXAMPLE ===");

            try
            {
                Console.WriteLine("Enter your age:");

                string input = Console.ReadLine();
                int age = int.Parse(input);

                if (age < 0 || age > 120)
                {
                    throw new InvalidAgeException(
                        "Age must be between 0 and 120.");
                }

                Console.WriteLine("Your age is: " + age);
                Console.WriteLine("Age is valid!");
            }
            catch (InvalidAgeException ex)
            {
                Console.WriteLine(
                    "Caught ApplicationException: " + ex.Message);
            }
            catch (FormatException ex)
            {
                Console.WriteLine(
                    "Input was not a valid number: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Unexpected exception: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("\nFinally block executed.");
            }

            Console.WriteLine("\nProgram completed successfully!");

            Console.ReadLine();
        }
    }
}
