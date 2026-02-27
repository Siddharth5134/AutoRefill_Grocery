using System;

namespace AutoRefillSystem.BusinessLogicLayer.Helpers
{
    public static class FormattingHelper
    {
        public static string FormatCurrency(decimal amount)
        {
            return string.Format("{0:C}", amount);
        }

        public static string FormatShortDate(DateTime date)
        {
            return date.ToString("MMM dd, yyyy");
        }

        public static string FormatFullDate(DateTime date)
        {
            return date.ToString("dddd, MMMM dd, yyyy");
        }

        public static string GetStockStatus(int stockLevel, int threshold = 10)
        {
            if (stockLevel <= 0) return "Out of Stock";
            if (stockLevel < threshold) return "Low Stock";
            return "In Stock";
        }

        public static string GetStatusClass(string status)
        {
            if (string.IsNullOrEmpty(status)) return "";
            
            switch (status.ToLower())
            {
                case "out of stock": return "status-danger";
                case "low stock": return "status-warning";
                case "in stock": return "status-success";
                case "active": return "status-success";
                case "inactive": return "status-danger";
                default: return "";
            }
        }
    }
}
