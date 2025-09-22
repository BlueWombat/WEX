using System.Diagnostics.CodeAnalysis;
using Data.Models;
using Data.Repositories;

namespace Tests
{
    public class Tests
    {
        [Test]
        public void can_we_insert_a_new_transaction()
        {
            var transaction = new Transaction(10.98347598m, "This is a purchase");
            Console.WriteLine($"Transaction Id: {transaction.Id}");
            Console.WriteLine($"Transaction Amount: {transaction.Amount}");
            Console.WriteLine($"Transaction Date: {transaction.Date}");
            Console.WriteLine($"Transaction Description: {transaction.Description}");

            Assert.Pass();
        }

        [Test]
        public void can_we_insert_a_new_transaction_with_a_negative_amount()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Transaction(-50, "This is a purchase"));
        }

        [Test]
        public void can_we_insert_a_new_transaction_with_a_description_longer_than_50()
        {
            Assert.Throws<ArgumentException>(() => new Transaction(100, "This is a purchase with a very very very very very very very very very very long description"));
        }

        [Test]
        public void can_we_get_pasts_transactions_in_a_specific_currency()
        {
            var transactions = Transactions.GetTransactions("Barbados-Dollar", true);
            foreach (var transaction in transactions)
            {
                Console.WriteLine($"Transaction Id: {transaction.Transaction.Id}");
                Console.WriteLine($"Transaction Amount: {transaction.Transaction.Amount}");
                Console.WriteLine($"Transaction Date: {transaction.Transaction.Date}");
                Console.WriteLine($"Transaction Description: {transaction.Transaction.Description}");
                Console.WriteLine($"Converted Amount: {transaction.ConvertedAmount}");
            }

            Assert.Pass();
        }

        [Test]
        public void can_we_get_a_past_transaction_in_a_specific_currency()
        {
            var transaction = Transactions.GetTransaction(3, "Barbados-Dollar", true);
            Console.WriteLine($"Transaction Id: {transaction.Transaction.Id}");
            Console.WriteLine($"Transaction Amount: {transaction.Transaction.Amount}");
            Console.WriteLine($"Transaction Date: {transaction.Transaction.Date}");
            Console.WriteLine($"Transaction Description: {transaction.Transaction.Description}");
            Console.WriteLine($"Converted Amount: {transaction.ConvertedAmount}");

            Assert.Pass();
        }

        [Test]
        public void can_we_get_a_past_transaction_in_a_nonexistent_currency()
        {
            Assert.Throws<Exception>(() => Transactions.GetTransaction(3, "jkldfgjkldfg", true));
        }
    }
}