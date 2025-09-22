using Data.Models;
using Newtonsoft.Json;

namespace Data.Repositories
{
    public static class Transactions
    {
        private static string GetPath()
        {
            return Path.Combine(Environment.CurrentDirectory, "data", "Transactions.json");
        }

        internal static int GetHighestId()
        {
            var highest = GetTransactions().MaxBy(x => x.Id);
            var highestId = highest == null ? 0 : highest.Id;
            return highestId;
        }

        internal static void SaveTransaction(Transaction transaction)
        {
            var transactions = GetTransactions().ToList();
            transactions.Add(transaction);
            var anonType = new { data = transactions };
            var json = JsonConvert.SerializeObject(anonType);
            File.WriteAllText(GetPath(), json);
        }
        public static Transaction[] GetTransactions()
        {
            var path = GetPath();
            var file = File.ReadAllText(path);
            var anonType = new { data = Array.Empty<Transaction>() };
            var json = JsonConvert.DeserializeAnonymousType(file, anonType);
            return json.data;
        }
        public static (Transaction Transaction, decimal ConvertedAmount)[] GetTransactions(string countryCurrency, bool getExchangeRatesLive)
        {
            var rates = ExchangeRates.GetRates(countryCurrency, getExchangeRatesLive);
            if (!rates.Any())
                throw new Exception("Purchase cannot be converted to the target currency");
            var transactions = GetTransactions();

            var query = (from transaction in transactions
                         from rate in rates.Where(x => x.effective_date <= transaction.Date && x.effective_date >= transaction.Date.AddMonths(-6)).DefaultIfEmpty()
                         group rate by transaction into grp
                         select new
                         {
                             Transaction = grp.Key,
                             Rate = grp.Any() ? grp.MaxBy(x => x.effective_date) : null
                         }).Select(x => new
                         {
                             x.Transaction,
                             ConvertedAmount = x.Rate != null ? Math.Round(x.Transaction.Amount * x.Rate.exchange_rate, 2) : -1
                         });

            return query.Select(x => (x.Transaction, x.ConvertedAmount)).ToArray();
        }

        public static (Transaction Transaction, decimal ConvertedAmount) GetTransaction(int id, string countryCurrency, bool getExchangeRatesLive)
        {
            (Transaction Transaction, decimal ConvertedAmount)? transaction = GetTransactions(countryCurrency, getExchangeRatesLive).FirstOrDefault(x => x.Transaction.Id.Equals(id));
            if (transaction == null)
                throw new Exception("Purchase cannot be converted to the target currency");
            if (transaction.Value.ConvertedAmount == -1)
                throw new Exception("Purchase cannot be converted to the target currency");

            return transaction.Value;
        }
    }
}
