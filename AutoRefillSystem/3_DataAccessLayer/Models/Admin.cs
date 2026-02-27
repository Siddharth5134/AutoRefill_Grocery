using System;

namespace AutoRefillSystem.DataAccessLayer.Models
{
    public class Admin
    {
        public int IAdminID { get; set; }

        public string VFirstName { get; set; }
        public string VLastName { get; set; }

        public string VEmail { get; set; }
        public string VPasswordHash { get; set; }

        public bool BIsActive { get; set; }

        public DateTime DTCreatedDate { get; set; }
    }
}