using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DEVOIR_DE_GESTION_TRANSACTION_ARGENT.Models;

namespace DEVOIR_DE_GESTION_TRANSACTION_ARGENT.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Index(string accountNumber)
    {
        if (string.IsNullOrWhiteSpace(accountNumber))
            return RedirectToAction("Index");

        // Redirige vers la page de détail (GET) pour permettre bookmarquing
        return RedirectToAction("Details", new { number = accountNumber.Trim() });
    }

    public IActionResult Details(string number, string filter, int page = 1)
    {
        if (string.IsNullOrWhiteSpace(number))
            return RedirectToAction("Index");

        var account = FakeData.Accounts.FirstOrDefault(a => a.Number.Equals(number, StringComparison.OrdinalIgnoreCase));
        if (account == null)
            return NotFound();

        const int pageSize = 5; // assure au moins 2 pages si >5 transactions

        // Filtrage: uniquement Dépôt ou Retrait si demandé
        IEnumerable<Transaction> filtered = account.Transactions;
        if (!string.IsNullOrWhiteSpace(filter))
        {
            if (filter.Equals("Dépôt", StringComparison.OrdinalIgnoreCase))
                filtered = filtered.Where(t => t.Type == TransactionType.Dépôt);
            else if (filter.Equals("Retrait", StringComparison.OrdinalIgnoreCase))
                filtered = filtered.Where(t => t.Type == TransactionType.Retrait);
        }

        var total = filtered.Count();
        var totalPages = (int)Math.Ceiling(total / (double)pageSize);
        if (totalPages == 0) totalPages = 1;
        page = Math.Max(1, Math.Min(page, totalPages));

        var items = filtered.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        var vm = new AccountDetailsViewModel
        {
            Account = account,
            TransactionsPage = items,
            CurrentPage = page,
            TotalPages = totalPages,
            Filter = filter
        };

        return View(vm);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
