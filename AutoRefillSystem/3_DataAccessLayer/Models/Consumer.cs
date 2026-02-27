using System;

namespace AutoRefillSystem.DataAccessLayer.Models
{
    public class Consumer
    {
        public int IConsumerID { get; set; }

        public int IShopID { get; set; }

        public string VFirstName { get; set; }
        public string VLastName { get; set; }

        public string VPhone { get; set; }

        public bool BIsRegular { get; set; }

        public string VNotes { get; set; }

        public DateTime DTCreatedDate { get; set; }

        public string VCreatedBy { get; set; }
    }
}