using System;
using System.Linq;

namespace ExpenseTracker
{
    class Program
    {
        static void Main(string[] args)
        {
            ExpenseManager manager = new ExpenseManager();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n--- C# Expense Tracker ---");
                Console.WriteLine("1. Add Expense");
                Console.WriteLine("2. View All");
                Console.WriteLine("3. Filter by Category");
                Console.WriteLine("4. Total Spend Summary");
                Console.WriteLine("5. Delete Expense");
                Console.WriteLine("6. Exit");
                Console.Write("Select an option: ");

                try
                {
                    string choice = Console.ReadLine() ?? "";
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Description: ");
                            string d = Console.ReadLine() ?? "";
                            Console.Write("Amount: ");
                            decimal a = decimal.Parse(Console.ReadLine() ?? "0");
                            Console.Write("Category: ");
                            string c = Console.ReadLine() ?? "";
                            manager.AddExpense(d, a, c);
                            Console.WriteLine("Added!");
                            break;
                        case "2":
                            if (!manager.Expenses.Any()) Console.WriteLine("No expenses found.");
                            foreach(var e in manager.Expenses) 
                                Console.WriteLine($"[{e.Id}] {e.Description}: ${e.Amount} ({e.Category})");
                            break;
                        case "3":
                            Console.Write("Enter Category: ");
                            string cat = Console.ReadLine() ?? "";
                            var filtered = manager.Expenses.Where(e => e.Category.Equals(cat, StringComparison.OrdinalIgnoreCase));
                            foreach(var e in filtered) Console.WriteLine($"[{e.Id}] {e.Description}: ${e.Amount}");
                            break;
                        case "4":
                            Console.WriteLine($"Total Spend: ${manager.GetTotalSpend()}");
                            break;
                        case "5":
                            Console.Write("Enter ID to delete: ");
                            int id = int.Parse(Console.ReadLine() ?? "0");
                            if (manager.DeleteExpense(id)) Console.WriteLine("Deleted.");
                            else Console.WriteLine("ID not found.");
                            break;
                        case "6":
                            running = false;
                            break;
                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    // Mandatory Error Handling
                    Console.WriteLine($"Error: {ex.Message}. Please try again.");
                }
            }
        }
    }
}