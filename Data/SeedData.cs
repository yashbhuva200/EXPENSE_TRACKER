using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EXPENSE_TRACKER.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EXPENSE_TRACKER.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            using (var scope = services.CreateScope())
            {
                var scopedProvider = scope.ServiceProvider;
                var context = scopedProvider.GetRequiredService<ApplicationDbContext>();
                var userManager = scopedProvider.GetRequiredService<UserManager<ApplicationUser>>();

                await context.Database.MigrateAsync();

                var demoEmail = "demo@demo.com";
                var demoUser = await userManager.Users.FirstOrDefaultAsync(u => u.Email == demoEmail);
                if (demoUser == null)
                {
                    demoUser = new ApplicationUser
                    {
                        UserName = demoEmail,
                        Email = demoEmail,
                        EmailConfirmed = true
                    };
                    // Must meet Identity password rules
                    await userManager.CreateAsync(demoUser, "Demo@12345");
                }

                var userId = demoUser.Id;

                var defaultCategories = new (string Name, string Hex)[]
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

                var existing = await context.Categories.AsNoTracking().Where(c => c.UserId == userId).ToListAsync();
                if (!existing.Any())
                {
                    foreach (var (name, hex) in defaultCategories)
                    {
                        context.Categories.Add(new Category
                        {
                            Name = name,
                            HexColor = hex,
                            UserId = userId
                        });
                    }
                    await context.SaveChangesAsync();
                }

                var categories = await context.Categories.Where(c => c.UserId == userId).ToListAsync();

                if (!await context.Transactions.AnyAsync(t => t.UserId == userId))
                {
                    var now = DateTime.UtcNow;
                    var rng = new Random(1234);

                    List<Transaction> demoTx = new List<Transaction>();
                    // This month: ~20 transactions
                    for (int i = 0; i < 20; i++)
                    {
                        var cat = categories[rng.Next(categories.Count)];
                        demoTx.Add(new Transaction
                        {
                            Amount = Math.Round((decimal)(rng.NextDouble() * 100 + 5), 2),
                            Date = now.AddDays(-rng.Next(0, DateTime.DaysInMonth(now.Year, now.Month))),
                            Note = "Demo expense",
                            CategoryId = cat.Id,
                            UserId = userId
                        });
                    }

                    // Previous month: ~10 transactions
                    var prev = now.AddMonths(-1);
                    for (int i = 0; i < 10; i++)
                    {
                        var cat = categories[rng.Next(categories.Count)];
                        demoTx.Add(new Transaction
                        {
                            Amount = Math.Round((decimal)(rng.NextDouble() * 120 + 10), 2),
                            Date = new DateTime(prev.Year, prev.Month, 1).AddDays(rng.Next(0, DateTime.DaysInMonth(prev.Year, prev.Month))),
                            Note = "Last month demo",
                            CategoryId = cat.Id,
                            UserId = userId
                        });
                    }

                    context.Transactions.AddRange(demoTx);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}


