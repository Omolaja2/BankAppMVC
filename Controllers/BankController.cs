using Microsoft.AspNetCore.Mvc;
using BankMvcApp.Data;
using BankMvcApp.Models;

namespace BankMvcApp.Controllers
{
    public class BankController : Controller
    {
        private readonly AppDbContext _context;

        public BankController(AppDbContext context)
        {
            _context = context;
        }

        // 🔐 CHECK LOGIN
        private int? GetUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }

        // SHOW ONLY USER ACCOUNTS
        public IActionResult Index()
        {
            var userId = GetUserId();

            if (userId == null)
                return RedirectToAction("Login", "Auth");

            var accounts = _context.BankAccounts
                .Where(x => x.UserId == userId)
                .ToList();

            return View(accounts);
        }

        // CREATE ACCOUNT PAGE
        public IActionResult Create()
        {
            return View();
        }

        // SAVE ACCOUNT (LINKED TO USER)
        [HttpPost]
        public IActionResult Create(BankAccount account)
        {
            var userId = GetUserId();

            if (userId == null)
                return RedirectToAction("Login", "Auth");

            if (ModelState.IsValid)
            {
                account.UserId = userId.Value;

                _context.BankAccounts.Add(account);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(account);
        }

        // DETAILS (SECURE)
        public IActionResult Details(int id)
        {
            var userId = GetUserId();

            var account = _context.BankAccounts
                .FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (account == null)
                return NotFound();

            return View(account);
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var userId = GetUserId();

            var account = _context.BankAccounts
                .FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (account == null)
                return NotFound();

            return View(account);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var userId = GetUserId();

            var account = _context.BankAccounts
                .FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (account != null)
            {
                _context.BankAccounts.Remove(account);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // DEPOSIT
        public IActionResult Deposit(int id)
        {
            var userId = GetUserId();

            var account = _context.BankAccounts
                .FirstOrDefault(x => x.Id == id && x.UserId == userId);

            return View(account);
        }

        [HttpPost]
        public IActionResult Deposit(int id, decimal amount)
        {
            var userId = GetUserId();

            var account = _context.BankAccounts
                .FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (account != null && amount > 0)
            {
                account.Balance += amount;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // WITHDRAW
        public IActionResult Withdraw(int id)
        {
            var userId = GetUserId();

            var account = _context.BankAccounts
                .FirstOrDefault(x => x.Id == id && x.UserId == userId);

            return View(account);
        }

        [HttpPost]
        public IActionResult Withdraw(int id, decimal amount)
        {
            var userId = GetUserId();

            var account = _context.BankAccounts
                .FirstOrDefault(x => x.Id == id && x.UserId == userId);

            if (account != null && amount > 0 && amount <= account.Balance)
            {
                account.Balance -= amount;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}