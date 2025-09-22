using System.Transactions;
using Data.Repositories;
using Newtonsoft.Json;

namespace Data.Models
{
    public class Transaction
    {
        private decimal _Amount;
        private string _Description;

        public int Id { get; internal set; }
        public decimal Amount
        {
            get => _Amount; internal set
            {
                ArgumentOutOfRangeException.ThrowIfNegative(value);
                _Amount = Math.Round(value, 2);
            }
        }
        public DateTime Date { get; internal set; }
        public string Description
        {
            get => _Description; internal set
            {
                if (value.Length > 50)
                    throw new ArgumentException("Purchase description must be 50 characters or less");
                _Description = value;
            }
        }

        [JsonConstructor()]
        internal Transaction(int id, decimal amount, string description, DateTime date)
        {
            this.Id = id;
            this.Amount = amount;
            this.Description = description;
            this.Date = date;
        }

        public Transaction(decimal amount, string description)
        {
            this.Id = Transactions.GetHighestId() + 1;
            //this.Id = 1000;
            this.Amount = amount;
            this.Date = DateTime.UtcNow;
            this.Description = description;
            Transactions.SaveTransaction(this);
        }
    }
}
