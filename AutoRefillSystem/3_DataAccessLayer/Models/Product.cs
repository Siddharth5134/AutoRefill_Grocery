using System;

namespace AutoRefillSystem.DataAccessLayer.Models
{
    public class Product
    {
        public int IProductID { get; set; }

        public string VProductName { get; set; }
        public string VBrand { get; set; }

        // FK → ars.Category (replaces old VCategory string)
        public int? ICategoryID { get; set; }

        // Optional: Navigation — populated via JOIN when needed
        public string VCategoryName { get; set; }

        public int? ISubCategoryID { get; set; }
        public string VSubCategoryName { get; set; }

        public string VSubCategory { get; set; } // Kept for backward compatibility
        public string VFlavor { get; set; }
        public string VPackSize { get; set; }

        public string VUnit { get; set; }

        public decimal DVDefaultUnitPrice { get; set; }

        public bool BIsActive { get; set; }

        public DateTime DTCreatedDate { get; set; }
        public DateTime DTUpdatedDate { get; set; }

        public int ICreatedBy { get; set; }
        public int IUpdatedBy { get; set; }
    }
}