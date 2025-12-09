using System;
using System.Collections.Generic;
using System.Linq;

namespace DEVOIR_DE_GESTION_TRANSACTION_ARGENT.Models
{
    public enum TransactionType { Dépôt, Retrait }

    public class Transaction
    {
        public string Id { get; set; }
        public DateTime Date { get; set; }
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
        public string Description { get; set; }
    }

    public class Account
    {
        public string Number { get; set; }
        public string Holder { get; set; }
        public string Type { get; set; }
        public decimal Balance { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }
        public DateTime? UnblockDate { get; set; }
        public List<Transaction> Transactions { get; set; } = new();
    }

    // Petit dépôt de données factices utilisé pour les vues
    public static class FakeData
    {
        public static List<Account> Accounts { get; } = new List<Account>();

        static FakeData()
        {
            // Crée deux comptes avec plusieurs transactions pour tester la pagination
            Accounts.Add(CreateAccount("C00123456", "Amadou Diallo", "Épargne", 1250000m, "Bloqué (30j)", new DateTime(2023, 3, 15)));
            Accounts.Add(CreateAccount("C00999999", "Awa Ndiaye", "Courant", 850000m, "Actif", new DateTime(2022, 11, 5)));
        }

        private static Account CreateAccount(string number, string holder, string type, decimal balance, string status, DateTime created)
        {
            var acc = new Account
            {
                Number = number,
                Holder = holder,
                Type = type,
                Balance = balance,
                CreatedAt = created,
                Status = status,
                UnblockDate = created.AddMonths(1),
            };

            // Génération de transactions factices (au moins 8 pour tester pagination)
            var transactions = new List<Transaction>
            {
                new Transaction { Id = "T00123", Date = new DateTime(2023,4,10), Type = TransactionType.Dépôt, Amount = 250000m, BalanceAfter = 1250000m, Description = "Dépôt mensuel" },
                new Transaction { Id = "T00122", Date = new DateTime(2023,4,5), Type = TransactionType.Dépôt, Amount = 500000m, BalanceAfter = 1000000m, Description = "Virement salaire" },
                new Transaction { Id = "T00121", Date = new DateTime(2023,3,28), Type = TransactionType.Retrait, Amount = 100000m, BalanceAfter = 500000m, Description = "Retrait guichet" },
                new Transaction { Id = "T00120", Date = new DateTime(2023,3,20), Type = TransactionType.Retrait, Amount = 150000m, BalanceAfter = 600000m, Description = "Paiement loyer" },
                new Transaction { Id = "T00119", Date = new DateTime(2023,3,15), Type = TransactionType.Dépôt, Amount = 750000m, BalanceAfter = 750000m, Description = "Dépôt initial" },
                new Transaction { Id = "T00118", Date = new DateTime(2023,2,10), Type = TransactionType.Retrait, Amount = 50000m, BalanceAfter = 700000m, Description = "Retrait" },
                new Transaction { Id = "T00117", Date = new DateTime(2023,1,5), Type = TransactionType.Dépôt, Amount = 100000m, BalanceAfter = 750000m, Description = "Dépôt" },
                new Transaction { Id = "T00116", Date = new DateTime(2022,12,1), Type = TransactionType.Retrait, Amount = 20000m, BalanceAfter = 650000m, Description = "Retrait" }
            };

            // Tri par date décroissante
            acc.Transactions = transactions.OrderByDescending(t => t.Date).ToList();

            return acc;
        }
    }
}
