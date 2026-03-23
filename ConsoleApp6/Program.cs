using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Задача 1\n");

        Book myBook = new Book();
        myBook.title = "Война и мир";
        myBook.author = "Лев Толстой";
        myBook.year = 1869;

        myBook.GetInfo();

        Book unknownBook = new Book();
        unknownBook.GetInfo();

        Console.WriteLine("\nНажмите Enter");
        Console.ReadLine();

        Console.Clear();

        Console.WriteLine("Задача 2\n");

        Visitor anna = new Visitor("Анна");
        Visitor boris = new Visitor("Борис");
        Visitor viktor = new Visitor("Виктор");

        anna.PrintInfo();
        boris.PrintInfo();
        viktor.PrintInfo();

        Console.WriteLine();
        Visitor.ShowTotalVisitors();
        Console.ReadKey();
    }
}