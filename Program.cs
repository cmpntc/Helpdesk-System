
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("HELPDESK SYSTEM v1.0");
        Console.WriteLine("====================");

        Auth.PrepareUsers();

        Console.Write("User: ");
        string user = Console.ReadLine() ?? "";

        Console.Write("Pass: ");
        string pass = Console.ReadLine() ?? "";

        if (!Auth.Check(user, pass))
        {
            Console.WriteLine("Login failed.");
            Logger.Write("Failed login attempt: " + user);
            return;
        }

        Console.WriteLine("Login successful!");
        Logger.Write("Successful login: " + user);

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1) New ticket");
            Console.WriteLine("2) List tickets");
            Console.WriteLine("3) Exit");
            Console.WriteLine("4) Export CSV report");
            Console.Write("Choose: ");

            string choice = Console.ReadLine() ?? "";

            if (choice == "1")
            {
                Console.Write("Ticket title: ");
                string title = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(title))
                {
                    Console.WriteLine("Ticket title cannot be empty.");
                    Logger.Write("Rejected empty ticket title: " + user);
                    continue;
                }

                Store.Add(user, title);
                Console.WriteLine("Ticket saved!");
                Logger.Write("New ticket created by " + user + ": " + title);
            }
            else if (choice == "2")
            {
                Store.ListAll();
                Logger.Write("Ticket list viewed by " + user);
            }
            else if (choice == "3")
            {
                Logger.Write("User logged out: " + user);
                Console.WriteLine("Goodbye!");
                break;
            }
            else if (choice == "4")
            {
                Store.ExportReport();
                Logger.Write("CSV report export requested by " + user);
            }
            else
            {
                Console.WriteLine("Invalid choice.");
                Logger.Write("Invalid menu choice by " + user);
            }
        }
    }
}
