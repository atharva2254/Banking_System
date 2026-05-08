namespace Banking_System
{
    public class Transaction
    {
        public string Type { get; set; }   // "Deposit" | "Withdrawal" | "Transfer"
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
        public DateTime Date { get; set; }
        public string Note { get; set; }   // e.g. "Transfer to acc #103"
    }
}