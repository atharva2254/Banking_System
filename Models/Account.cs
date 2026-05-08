using System.Collections.Generic;

namespace Banking_System
{
    public class AccountHolder
    {
        public int AccountNo { get; set; }
        public string HolderName { get; set; }
        public string PIN { get; set; }   // stored as plain text (hash in production)
        public decimal Balance { get; set; }
        public List<Transaction> Transactions { get; set; } = new();

        // ── Deposit ──────────────────────────────
        public bool Deposit(decimal amount, string note = "")
        {
            if (amount <= 0)
            {
                UI.Error("Amount must be greater than zero.");
                return false;
            }
            Balance += amount;
            RecordTransaction("Deposit", amount, note);
            UI.Success($"₹{amount:N2} deposited. New balance: ₹{Balance:N2}");
            return true;
        }

        // ── Withdraw ─────────────────────────────
        public bool Withdraw(decimal amount, string note = "")
        {
            if (amount <= 0) { UI.Error("Amount must be greater than zero."); return false; }
            if (amount > Balance) { UI.Error("Insufficient balance."); return false; }

            Balance -= amount;
            RecordTransaction("Withdrawal", amount, note);
            UI.Success($"₹{amount:N2} withdrawn. New balance: ₹{Balance:N2}");
            return true;
        }

        // ── Transfer ─────────────────────────────
        public bool Transfer(AccountHolder target, decimal amount)
        {
            if (target == null) { UI.Error("Target account not found."); return false; }
            if (target == this) { UI.Error("Cannot transfer to the same account."); return false; }
            if (amount <= 0) { UI.Error("Amount must be greater than zero."); return false; }
            if (amount > Balance) { UI.Error("Insufficient balance."); return false; }

            Balance -= amount;
            target.Balance += amount;

            RecordTransaction("Transfer", amount, $"To account #{target.AccountNo} ({target.HolderName})");
            target.RecordTransaction("Transfer", amount, $"From account #{AccountNo} ({HolderName})");

            UI.Success($"₹{amount:N2} transferred to {target.HolderName} (#{target.AccountNo}).");
            return true;
        }

        // ── History ──────────────────────────────
        public void PrintStatement(int last = 10)
        {
            var rows = Transactions.TakeLast(last).ToList();
            if (!rows.Any()) { Console.WriteLine("  No transactions yet."); return; }

            Console.WriteLine($"\n  {"Date",-22} {"Type",-12} {"Amount",12} {"Balance",12}  Note");
            Console.WriteLine("  " + new string('─', 75));
            foreach (var t in rows)
                Console.WriteLine($"  {t.Date:dd-MMM-yyyy HH:mm,-22} {t.Type,-12} ₹{t.Amount,10:N2} ₹{t.BalanceAfter,10:N2}  {t.Note}");
        }

        private void RecordTransaction(string type, decimal amount, string note)
            => Transactions.Add(new Transaction
            {
                Type = type,
                Amount = amount,
                BalanceAfter = Balance,
                Date = DateTime.Now,
                Note = note
            });
    }
}