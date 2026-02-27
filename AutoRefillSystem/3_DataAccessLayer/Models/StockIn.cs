using System;

namespace AutoRefillSystem.DataAccessLayer.Models
{
    public class StockIn
    {
        public int IStockInID { get; set; }

        public int IShopProductID { get; set; }
        public int IShopID { get; set; }

        public decimal DQuantity { get; set; }

        public decimal? DCostPrice { get; set; }

        public DateTime DStockInDate { get; set; }

        public DateTime DTEntryDateTime { get; set; }

        public string VNotes { get; set; }

        public DateTime DTCreatedDate { get; set; }

        // Navigation property (filled via JOIN)
        public string VProductName { get; set; }
    }
}