using System;
using System.Linq;
using System.Threading.Tasks;
using EXPENSE_TRACKER.Data;
using EXPENSE_TRACKER.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using EXPENSE_TRACKER.Models.ViewModels;

namespace EXPENSE_TRACKER.Controllers
{
	[Authorize]
	public class TransactionsController : Controller
	{
		private readonly ApplicationDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;

		public TransactionsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
		{
			_context = context;
			_userManager = userManager;
		}

		public async Task<IActionResult> Index(string searchName, int? categoryId, DateTime? fromDate, DateTime? toDate, int? month, int? year, decimal? minAmount, decimal? maxAmount, string sort)
		{
			var userId = _userManager.GetUserId(User);
			var query = _context.Transactions
				.Include(t => t.Category)
				.Where(t => t.UserId == userId)
				.AsQueryable();

			if (!string.IsNullOrWhiteSpace(searchName))
				query = query.Where(t => t.Name.Contains(searchName));
			if (categoryId.HasValue)
				query = query.Where(t => t.CategoryId == categoryId.Value);
			if (fromDate.HasValue)
				query = query.Where(t => t.Date >= fromDate.Value);
			if (toDate.HasValue)
				query = query.Where(t => t.Date <= toDate.Value);
			if (month.HasValue)
				query = query.Where(t => t.Date.Month == month.Value);
			if (year.HasValue)
				query = query.Where(t => t.Date.Year == year.Value);
			if (minAmount.HasValue)
				query = query.Where(t => t.Amount >= minAmount.Value);
			if (maxAmount.HasValue)
				query = query.Where(t => t.Amount <= maxAmount.Value);

			switch ((sort ?? "date_desc").ToLowerInvariant())
			{
				case "date_asc":
					query = query.OrderBy(t => t.Date); break;
				case "amount_desc":
					query = query.OrderByDescending(t => t.Amount).ThenByDescending(t => t.Date); break;
				case "amount_asc":
					query = query.OrderBy(t => t.Amount).ThenByDescending(t => t.Date); break;
				case "name_asc":
					query = query.OrderBy(t => t.Name); break;
				case "name_desc":
					query = query.OrderByDescending(t => t.Name); break;
				default:
					query = query.OrderByDescending(t => t.Date); break;
			}

			var items = await query.ToListAsync();

			var userCats = await _context.Categories.Where(c => c.UserId == userId).OrderBy(c => c.Name).ToListAsync();
			var years = Enumerable.Range(DateTime.UtcNow.Year - 5, 6);
			var vm = new TransactionIndexViewModel
			{
				Items = items,
				SearchName = searchName,
				CategoryId = categoryId,
				FromDate = fromDate,
				ToDate = toDate,
				Month = month,
				Year = year,
				MinAmount = minAmount,
				MaxAmount = maxAmount,
				Sort = sort,
				CategoryOptions = new SelectList(userCats, "Id", "Name", categoryId),
				MonthOptions = new SelectList(Enumerable.Range(1,12), month),
				YearOptions = new SelectList(years, year),
				SortOptions = new SelectList(new[]
				{
					new { Value = "date_desc", Text = "Date ↓" },
					new { Value = "date_asc", Text = "Date ↑" },
					new { Value = "amount_desc", Text = "Amount ↓" },
					new { Value = "amount_asc", Text = "Amount ↑" },
					new { Value = "name_asc", Text = "Name A-Z" },
					new { Value = "name_desc", Text = "Name Z-A" },
				}, "Value", "Text", sort)
			};

			return View(vm);
		}

		public async Task<IActionResult> Create()
		{
			await PopulateCategories();
			var model = new Transaction { Date = DateTime.Today };
			return View(model);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(Transaction transaction)
		{
			ModelState.Remove("UserId");
			if (!ModelState.IsValid)
			{
				TempData["Error"] = "Please fix validation errors.";
				await PopulateCategories(transaction.CategoryId);
				return View(transaction);
			}
			transaction.UserId = _userManager.GetUserId(User);
			_context.Add(transaction);
			await _context.SaveChangesAsync();
			TempData["Success"] = "Transaction added.";
			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> Edit(int? id)
		{
			if (id == null) return NotFound();
			var userId = _userManager.GetUserId(User);
			var tx = await _context.Transactions.Include(t => t.Category).FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
			if (tx == null) return NotFound();
			await PopulateCategories(tx.CategoryId);
			return View(tx);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, Transaction transaction)
		{
			if (id != transaction.Id) return NotFound();
			ModelState.Remove("UserId");
			if (!ModelState.IsValid)
			{
				TempData["Error"] = "Please fix validation errors.";
				await PopulateCategories(transaction.CategoryId);
				return View(transaction);
			}
			var userId = _userManager.GetUserId(User);
			var existing = await _context.Transactions.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
			if (existing == null) return NotFound();
			transaction.UserId = userId;
			_context.Update(transaction);
			await _context.SaveChangesAsync();
			TempData["Success"] = "Transaction updated.";
			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> Delete(int? id)
		{
			if (id == null) return NotFound();
			var userId = _userManager.GetUserId(User);
			var tx = await _context.Transactions.Include(t => t.Category).FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
			if (tx == null) return NotFound();
			return View(tx);
		}

		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(int id)
		{
			var userId = _userManager.GetUserId(User);
			var tx = await _context.Transactions.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
			if (tx != null)
			{
				_context.Transactions.Remove(tx);
				await _context.SaveChangesAsync();
				TempData["Success"] = "Transaction deleted.";
			}
			else { TempData["Error"] = "Transaction not found."; }
			return RedirectToAction(nameof(Index));
		}

		private async Task PopulateCategories(int? selectedId = null)
		{
			var userId = _userManager.GetUserId(User);
			var cats = await _context.Categories.Where(c => c.UserId == userId).OrderBy(c => c.Name).ToListAsync();
			ViewBag.CategoryId = new SelectList(cats, "Id", "Name", selectedId);
		}
	}
}


