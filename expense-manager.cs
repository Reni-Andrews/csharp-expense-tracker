using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ExpenseTracker
{
    public class ExpenseManager
    {
        private readonly string _filePath = "expenses.json";
        public List<Expense> Expenses { get; private set; }

        public ExpenseManager()
        {
            Expenses = LoadExpenses();
        }

        private List<Expense> LoadExpenses()
        {
            if (!File.Exists(_filePath)) return new List<Expense>();
            try {
                var json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<Expense>>(json) ?? new List<Expense>();
            } catch { return new List<Expense>(); }
        }

        public void SaveExpenses()
        {
            var json = JsonSerializer.Serialize(Expenses, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }

        public void AddExpense(string desc, decimal amount, string category)
        {
            int newId = Expenses.Count > 0 ? Expenses.Max(e => e.Id) + 1 : 1;
            Expenses.Add(new Expense { 
                Id = newId, 
                Description = desc, 
                Amount = amount, 
                Category = category, 
                Date = DateTime.Now 
            });
            SaveExpenses();
        }

        public bool DeleteExpense(int id)
        {
            var expense = Expenses.FirstOrDefault(e => e.Id == id);
            if (expense != null)
            {
                Expenses.Remove(expense);
                SaveExpenses();
                return true;
            }
            return false;
        }

        public decimal GetTotalSpend() => Expenses.Sum(e => e.Amount);
    }
}