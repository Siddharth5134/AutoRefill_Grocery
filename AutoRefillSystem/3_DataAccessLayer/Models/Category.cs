using System;

namespace AutoRefillSystem.DataAccessLayer.Models
{
    public class Category
    {
        public int ICategoryID { get; set; }

        public string VCategoryName { get; set; }

        public bool BIsActive { get; set; }

        public DateTime DTCreatedDate { get; set; }
        public DateTime DTUpdatedDate { get; set; }

        public int ICreatedBy { get; set; }
        public int IUpdatedBy { get; set; }
    }
}
