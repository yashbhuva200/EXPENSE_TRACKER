using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EXPENSE_TRACKER.Data;
using EXPENSE_TRACKER.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EXPENSE_TRACKER.Controllers
{
	[Authorize]
	[ApiController]
	[Route("[controller]/[action]")]
	public class MetricsController : ControllerBase
	{
		private readonly ApplicationDbContext _context;
		private readonly UserManager<ApplicationUser> _userManager;

		public MetricsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
		{
			_context = context;
			_userManager = userManager;
		}

		[HttpGet]
		public async Task<IActionResult> MonthlySummary()
		{
			var userId = _userManager.GetUserId(User);
			if (string.IsNullOrEmpty(userId))
			{
				return Ok(new { total = 0, byCategory = new object[0] });
			}
			
			var now = DateTime.UtcNow;
			var start = new DateTime(now.Year, now.Month, 1);
			var end = start.AddMonths(1);
			var q = _context.Transactions
				.Where(t => t.UserId == userId && t.Date >= start && t.Date < end)
				.Include(t => t.Category);
			var list = await q.ToListAsync();
			var total = list.Sum(x => x.Amount);
			var byCategory = list
				.GroupBy(x => new { x.CategoryId, x.Category.Name, x.Category.HexColor })
				.Select(g => new { id = g.Key.CategoryId, name = g.Key.Name, color = g.Key.HexColor, amount = g.Sum(x => x.Amount) })
				.OrderByDescending(x => x.amount)
				.ToList();
			return Ok(new { total, byCategory });
		}
	}
}
