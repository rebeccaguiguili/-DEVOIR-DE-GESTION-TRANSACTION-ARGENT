using System.Collections.Generic;

namespace DEVOIR_DE_GESTION_TRANSACTION_ARGENT.Models
{
    public class AccountDetailsViewModel
    {
        public Account Account { get; set; }
        public IEnumerable<Transaction> TransactionsPage { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string Filter { get; set; }
    }

    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
