using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CommandCenter_Part2
{
    public class CommandCenter
    {
        public string UserName { get; private set; }
        public bool IsOperational { get; private set; }
        public int CommandsProcessed { get; private set; }

        public CommandCenter()
        {
            UserName = "Guest";
            IsOperational = true;
            CommandsProcessed = 0;
        }

        public void Run()
        {
            Console.WriteLine("Welcome to the Command Center!");

            while (IsOperational)
            {
                Console.Write("\nEnter command: ");
                string input = Console.ReadLine()?.Trim().ToLower() ?? "";
                CommandsProcessed++;

                switch (input)
                {
                    case "help":
                        ShowHelp();
                        break;

                    case "set_name":
                        SetUserName();
                        break;

                    case "status":
                        ShowStatus();
                        break;

                    case "exit":
                        Console.WriteLine("Goodbye!");
                        IsOperational = false;
                        break;

                    default:
                        Console.WriteLine("Invalid command. Type 'help' for options.");
                        break;
                }
            }
        }

        private void ShowHelp()
        {
            Console.WriteLine("\nAvailable Commands:");
            Console.WriteLine(" help - Show available commands");
            Console.WriteLine(" set_name - Change the username");
            Console.WriteLine(" status - Show current system status");
            Console.WriteLine(" exit - Exit the program");
        }

        private void SetUserName()
        {
            Console.Write("Enter new username: ");
            string name = Console.ReadLine() ?? "Guest";
            UserName = name;
            Console.WriteLine($"Username updated to {UserName}");
        }

        private void ShowStatus()
        {
            Console.WriteLine($"\nUser: {UserName}");
            Console.WriteLine($"Operational: {IsOperational}");
            Console.WriteLine($"Commands processed: {CommandsProcessed}");
        }
    }
}

