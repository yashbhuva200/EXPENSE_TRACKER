using System.Linq;
using System.Threading.Tasks;
using EXPENSE_TRACKER.Data;
using EXPENSE_TRACKER.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace EXPENSE_TRACKER.Controllers
{
	[Authorize]
	public class CategoriesController : Controller
	{
		private readonly ApplicationDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;

		public CategoriesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
		{
			_context = context;
			_userManager = userManager;
		}

		public async Task<IActionResult> Index()
		{
			var userId = _userManager.GetUserId(User);
			var items = await _context.Categories.Where(c => c.UserId == userId).OrderBy(c => c.Name).ToListAsync();
			if (!items.Any())
			{
				var defaults = new (string Name, string Hex)[]
				{
					("Food", "#FF6B6B"),
					("Transport", "#4D96FF"),
					("Rent", "#845EC2"),
					("Utilities", "#FFC75F"),
					("Entertainment", "#FF9671"),
					("Health", "#2DD4BF"),
					("Education", "#00C9A7"),
					("Shopping", "#F9A8D4"),
					("Travel", "#34D399"),
					("Misc", "#9CA3AF")
				};
				foreach (var (name, hex) in defaults)
				{
					_context.Categories.Add(new Category { Name = name, HexColor = hex, UserId = userId });
				}
				await _context.SaveChangesAsync();
				items = await _context.Categories.Where(c => c.UserId == userId).OrderBy(c => c.Name).ToListAsync();
			}
			return View(items);
		}

		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(Category category)
		{
			// Set UserId server-side and remove it from model validation
			category.UserId = _userManager.GetUserId(User);
			ModelState.Remove("UserId");
			if (!TryValidateModel(category))
			{
				TempData["Error"] = "Please fix validation errors.";
				return View(category);
			}

			_context.Add(category);
			await _context.SaveChangesAsync();
			TempData["Success"] = "Category created.";
			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> Edit(int? id)
		{
			if (id == null) return NotFound();
			var userId = _userManager.GetUserId(User);
			var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
			if (category == null) return NotFound();
			return View(category);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, Category category)
		{
			if (id != category.Id) return NotFound();
			var userId = _userManager.GetUserId(User);
			var existing = await _context.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
			if (existing == null) return NotFound();

			// Ensure UserId is set server-side and not validated from client
			category.UserId = userId;
			ModelState.Remove("UserId");
			if (!TryValidateModel(category))
			{
				TempData["Error"] = "Please fix validation errors.";
				return View(category);
			}

			_context.Update(category);
			await _context.SaveChangesAsync();
			TempData["Success"] = "Category updated.";
			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> Delete(int? id)
		{
			if (id == null) return NotFound();
			var userId = _userManager.GetUserId(User);
			var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
			if (category == null) return NotFound();
			return View(category);
		}

		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(int id)
		{
			var userId = _userManager.GetUserId(User);
			var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
			if (category != null)
			{
				_context.Categories.Remove(category);
				await _context.SaveChangesAsync();
				TempData["Success"] = "Category deleted.";
			}
			else { TempData["Error"] = "Category not found."; }
			return RedirectToAction(nameof(Index));
		}
	}
}


