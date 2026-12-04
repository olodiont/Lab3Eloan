using System;

// Namespace renamed from "MyApp" to match the project folder name
namespace Lab3Eloan
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Show special characters (like the currency symbol) correctly
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // ===== 1) Data Types =====
            Console.WriteLine("===== Data Types =====");
            string studentName = "Alex";
            int age = 21;
            double gpa = 3.75;
            decimal tuition = 4500.50m;
            char grade = 'A';
            bool isEnrolled = true;

            Console.WriteLine($"Name: {studentName} (string)");
            Console.WriteLine($"Age: {age} (int)");
            Console.WriteLine($"GPA: {gpa} (double)");
            Console.WriteLine($"Tuition: {tuition} (decimal)");
            Console.WriteLine($"Grade: {grade} (char)");
            Console.WriteLine($"Enrolled: {isEnrolled} (bool)");
            Console.WriteLine();

            // ===== 2) Methods =====
            Console.WriteLine("===== Methods =====");
            SayHello(studentName);
            int sum = AddNumbers(5, 7);
            Console.WriteLine($"5 + 7 = {sum}");
            Console.WriteLine($"Average of 80, 90, 100 = {Average(80, 90, 100):F2}");
            Console.WriteLine();

            // ===== 3) Class: Book =====
            Console.WriteLine("===== Class: Book =====");

            // Object created with the parameterized constructor
            Book book1 = new Book("Clean Code", "Robert C. Martin", 464, 49.99);
            book1.DisplayInfo();
            Console.WriteLine();

            // Object created with the default constructor, then properties set
            Book book2 = new Book();
            book2.Title = "The Pragmatic Programmer";
            book2.Author = "Andrew Hunt & David Thomas";
            book2.Pages = 352;
            book2.Price = 44.95;
            book2.DisplayInfo();
            Console.WriteLine();

            // Calling the class methods
            book1.Borrow();
            book1.Borrow();      // already borrowed -> message
            book1.ReturnBook();
            book1.Borrow();
            Console.WriteLine();

            double newPrice = book2.ApplyDiscount(20);
            Console.WriteLine($"\"{book2.Title}\" with 20% discount: {newPrice:C}");
            Console.WriteLine();

            // Testing the setter validation (getter/setter)
            book2.Price = -10;
            Console.WriteLine($"Price after invalid value (getter): {book2.Price:C}");

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        // void method with one parameter
        static void SayHello(string name)
        {
            Console.WriteLine($"Hello, {name}!");
        }

        // method with a return value
        static int AddNumbers(int a, int b)
        {
            return a + b;
        }

        // method with three parameters returning a double
        static double Average(int x, int y, int z)
        {
            return (x + y + z) / 3.0;
        }
    }
}
