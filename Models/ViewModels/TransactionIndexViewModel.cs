using System;
using System.Collections.Generic;
using EXPENSE_TRACKER.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EXPENSE_TRACKER.Models.ViewModels
{
    public class TransactionIndexViewModel
    {
        public IEnumerable<Transaction> Items { get; set; }

        public string SearchName { get; set; }
        public int? CategoryId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? Month { get; set; }
        public int? Year { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        public string Sort { get; set; }

        public SelectList CategoryOptions { get; set; }
        public SelectList MonthOptions { get; set; }
        public SelectList YearOptions { get; set; }
        public SelectList SortOptions { get; set; }
    }
}


