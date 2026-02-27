using System;

namespace AutoRefillSystem.DataAccessLayer.Models
{
    public class SaleTransaction
    {
        public long ISaleID { get; set; }

        public int IShopProductID { get; set; }
        public int IShopID { get; set; }

        public int? IConsumerID { get; set; }

        public decimal DQuantitySold { get; set; }

        public DateTime DSaleDate { get; set; }

        public DateTime DTEntryDateTime { get; set; }

        public byte IDayOfWeek { get; set; }
        public byte IWeekNumber { get; set; }

        public decimal? DUnitPrice { get; set; }

        public decimal DStockAfterSale { get; set; }

        public string VNotes { get; set; }

        public DateTime DTCreatedDate { get; set; }
    }
}