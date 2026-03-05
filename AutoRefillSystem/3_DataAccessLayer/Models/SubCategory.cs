using System;

namespace AutoRefillSystem.DataAccessLayer.Models
{
    public class SubCategory
    {
        public int ISubCategoryID { get; set; }
        public string VSubCategoryName { get; set; }
        public int ICategoryID { get; set; }
        public bool BIsActive { get; set; }
        public DateTime DTCreatedDate { get; set; }
        public DateTime DTUpdatedDate { get; set; }
    }
}
