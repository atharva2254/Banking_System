namespace Banking_System.Controller
{
    public static class AccountOperations
    {
        public static void CreateAccount(List<AccountHolder> accounts, ref int nextId)
        {
            UI.Header("Create New Account");

            Console.Write("  Enter full name: ");
            string name = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrEmpty(name)) { UI.Error("Name cannot be empty."); return; }

            string pin;
            while (true)
            {
                pin = UI.ReadPin("Set a 4-6 digit PIN: ");
                if (pin.Length >= 4) break;
                UI.Error("PIN must be at least 4 digits.");
            }

            var acc = new AccountHolder { AccountNo = nextId, HolderName = name, PIN = pin, Balance = 0 };
            accounts.Add(acc);
            nextId++;

            UI.Success($"Account created! Your account number is: {acc.AccountNo}");
        }

        public static void Login(List<AccountHolder> accounts, Action saveCallback)
        {
            UI.Header("Login");

            var accNo = UI.ReadInt("Enter account number: ");
            if (accNo == null) { UI.Error("Invalid account number."); return; }

            var account = accounts.FirstOrDefault(a => a.AccountNo == accNo);
            if (account == null) { UI.Error("Account not found."); return; }

            // PIN verification (max 3 attempts)
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                string entered = UI.ReadPin($"Enter PIN (attempt {attempt}/3): ");
                if (entered == account.PIN) break;
                UI.Error("Incorrect PIN.");
                if (attempt == 3) { UI.Error("Too many failed attempts. Returning to main menu."); return; }
            }

            UI.Success($"Welcome, {account.HolderName}!");
            AccountMenu(account, accounts, saveCallback);
        }

        private static void AccountMenu(AccountHolder acc, List<AccountHolder> all, Action save)
        {
            while (true)
            {
                Console.WriteLine($"\n  Account #{acc.AccountNo} | Balance: ₹{acc.Balance:N2}");
                Console.WriteLine("  ──────────────────────────────────");
                Console.WriteLine("  1. Deposit        2. Withdraw");
                Console.WriteLine("  3. Transfer       4. Mini Statement");
                Console.WriteLine("  5. Full Statement 6. Change PIN");
                Console.WriteLine("  7. Logout");
                Console.Write("  Choice: ");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        var dep = UI.ReadDecimal("Amount to deposit: ₹");
                        if (dep == null) { UI.Error("Invalid amount."); break; }
                        if (acc.Deposit(dep.Value)) save();
                        break;

                    case "2":
                        var wit = UI.ReadDecimal("Amount to withdraw: ₹");
                        if (wit == null) { UI.Error("Invalid amount."); break; }
                        if (acc.Withdraw(wit.Value)) save();
                        break;

                    case "3":
                        var toAccNo = UI.ReadInt("Transfer to account number: ");
                        var target = all.FirstOrDefault(a => a.AccountNo == toAccNo);
                        var tamt = UI.ReadDecimal("Amount to transfer: ₹");
                        if (tamt == null) { UI.Error("Invalid amount."); break; }
                        if (acc.Transfer(target, tamt.Value)) save();
                        break;

                    case "4":
                        UI.Header("Last 5 Transactions");
                        acc.PrintStatement(5);
                        break;

                    case "5":
                        UI.Header("Full Statement");
                        acc.PrintStatement(acc.Transactions.Count);
                        break;

                    case "6":
                        ChangePin(acc, save);
                        break;

                    case "7":
                        UI.Info("Logged out successfully.");
                        return;

                    default:
                        UI.Warn("Invalid choice. Please enter 1-7.");
                        break;
                }
            }
        }

        private static void ChangePin(AccountHolder acc, Action save)
        {
            string old = UI.ReadPin("Current PIN: ");
            if (old != acc.PIN) { UI.Error("Incorrect current PIN."); return; }

            string newPin;
            while (true)
            {
                newPin = UI.ReadPin("New PIN (4-6 digits): ");
                if (newPin.Length >= 4) break;
                UI.Error("PIN must be at least 4 digits.");
            }

            acc.PIN = newPin;
            save();
            UI.Success("PIN changed successfully.");
        }
    }

}