using Microsoft.EntityFrameworkCore;
using System;

namespace MH1_HotelCore.Models
{
    [Keyless]   // ✅ التصريح إنه View بدون مفتاح
    public class DailySalesSummary
    {
        public string ProductName { get; set; } = string.Empty;
        public string? PaymentMethod { get; set; }
        public DateTime? SaleDate { get; set; }
        public decimal? TotalRevenue { get; set; }
        public int? TotalUnitsSold { get; set; }
        public int? TransactionsCount { get; set; }
    }
}
