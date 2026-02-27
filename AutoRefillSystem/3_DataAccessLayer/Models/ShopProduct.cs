using System;

namespace AutoRefillSystem.DataAccessLayer.Models
{
    public class ShopProduct
    {
        public int IShopProductID { get; set; }

        public int IShopID { get; set; }
        public int IProductID { get; set; }

        public decimal DCurrentStock { get; set; }

        public decimal? DCostPrice { get; set; }
        public decimal? DSellingPrice { get; set; }

        public int ILeadTimeDays { get; set; }
        public int IMOQ { get; set; }
        public int ICoverageDays { get; set; }

        public decimal DReorderPoint { get; set; }
        public decimal DSafetyStock { get; set; }
        public decimal? DManualReorderPoint { get; set; }

        public int IMinimumStock { get; set; }
        public int IMaximumStock { get; set; }

        public bool BIsActive { get; set; }

        public DateTime DTCreatedDate { get; set; }
        public DateTime? DTUpdatedDate { get; set; }

        public virtual Product Product { get; set; }
        public virtual Shop Shop { get; set; }

        // Navigation properties (not stored in DB, filled via JOIN)
        public string VProductName { get; set; }
        public string VCategory { get; set; }
        public decimal DVDefaultUnitPrice { get; set; }
    }
}