using System.Text.Json;
using System.Text.Json.Serialization;
using System.IO;

namespace Banking_System.Data
{
    public static class DataStore
    {
        private static readonly string FilePath = "Data/bank_data.json";
        private static readonly JsonSerializerOptions Opts = new() { WriteIndented = true };

        public static (List<AccountHolder> accounts, int nextId) Load()
        {
            if (!File.Exists(FilePath))
                return (new List<AccountHolder>(), 1001);

            try
            {
                var json = File.ReadAllText(FilePath);
                var store = JsonSerializer.Deserialize<BankStore>(json, Opts)!;
                return (store.Accounts ?? new(), store.NextAccountNo);
            }
            catch
            {
                UI.Warn("Could not read saved data – starting fresh.");
                return (new List<AccountHolder>(), 1001);
            }
        }

        public static void Save(List<AccountHolder> accounts, int nextId)
        {
            var store = new BankStore { Accounts = accounts, NextAccountNo = nextId };
            File.WriteAllText(FilePath, JsonSerializer.Serialize(store, Opts));
        }

        private class BankStore
        {
            public List<AccountHolder> Accounts { get; set; } = new();
            public int NextAccountNo { get; set; } = 1001;
        }
    }

}