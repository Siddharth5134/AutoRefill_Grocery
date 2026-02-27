namespace AutoRefillSystem.ViewModels
{
    public class ShopOwnerDashboardViewModel
    {
        public int IShopID { get; set; }
        public string VShopName { get; set; }
        public string VOwnerName { get; set; }
        public string VEmail { get; set; }
        public string VCity { get; set; }
        public string VPhone { get; set; }

        // Summary counters (filled in Day 3-4)
        public int TotalProducts { get; set; }
        public int LowStockCount { get; set; }
        public int TodaySalesCount { get; set; }
        public int PendingOrdersCount { get; set; }
    }
}
