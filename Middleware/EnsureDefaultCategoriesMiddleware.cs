using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EXPENSE_TRACKER.Data;
using EXPENSE_TRACKER.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace EXPENSE_TRACKER.Middleware
{
    public class EnsureDefaultCategoriesMiddleware
    {
        private readonly RequestDelegate _next;
        private static readonly List<(string Name, string Hex)> Defaults = new List<(string, string)>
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

        public EnsureDefaultCategoriesMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.User?.Identity?.IsAuthenticated == true)
            {
                var cache = context.RequestServices.GetService(typeof(IMemoryCache)) as IMemoryCache;
                var userManager = context.RequestServices.GetService(typeof(UserManager<ApplicationUser>)) as UserManager<ApplicationUser>;
                var db = context.RequestServices.GetService(typeof(ApplicationDbContext)) as ApplicationDbContext;

                if (cache != null && userManager != null && db != null)
                {
                    var userId = userManager.GetUserId(context.User);
                    if (!string.IsNullOrEmpty(userId))
                    {
                        var cacheKey = $"defaults:categories:{userId}";
                        if (!cache.TryGetValue(cacheKey, out bool seeded))
                        {
                            var hasAny = await db.Categories.AsNoTracking().AnyAsync(c => c.UserId == userId);
                            if (!hasAny)
                            {
                                foreach (var (name, hex) in Defaults)
                                {
                                    db.Categories.Add(new Category
                                    {
                                        Name = name,
                                        HexColor = hex,
                                        UserId = userId
                                    });
                                }
                                await db.SaveChangesAsync();
                            }
                            cache.Set(cacheKey, true, TimeSpan.FromHours(12));
                        }
                    }
                }
            }

            await _next(context);
        }
    }
}


