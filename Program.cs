using System.Collections.Generic;
using System.IO;
using System.Linq;
using Banking_System.Data;
using Banking_System.Controller;
namespace Banking_System
{
    class Program
    {
        static void Main()
        {
            var (accounts, nextId) = DataStore.Load();

            void Save() => DataStore.Save(accounts, nextId);

            Console.Clear();
            UI.Header("Welcome to Banking System");
            UI.Info($"Loaded {accounts.Count} account(s) from storage.\n");

            while (true)
            {
                Console.WriteLine("  1. Create Account");
                Console.WriteLine("  2. Login");
                Console.WriteLine("  3. Exit");
                Console.Write("  Choice: ");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        AccountOperations.CreateAccount(accounts, ref nextId);
                        Save();
                        break;

                    case "2":
                        AccountOperations.Login(accounts, Save);
                        break;

                    case "3":
                        Save();
                        UI.Info("Goodbye! Your data has been saved.");
                        return;

                    default:
                        UI.Warn("Please enter 1, 2, or 3.");
                        break;
                }
                Console.WriteLine();
            }
        }
    }
}
