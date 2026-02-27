using System;

namespace AutoRefillSystem.DataAccessLayer.Models
{
    public class Shop
    {
        public int IShopID { get; set; }
        public string VShopName { get; set; }
        public string VOwnerName { get; set; }
        public string VEmail { get; set; }          // ← NEW: login email
        public string VPassword { get; set; }       // ← NEW: bcrypt hash
        public string VAddress { get; set; }
        public string VCity { get; set; }
        public string VPhone { get; set; }
        public string VGSTNumber { get; set; }
        public DateTime DTCreatedDate { get; set; }
        public DateTime DTUpdatedDate { get; set; }
        public bool BIsActive { get; set; }
    }
}