using System;
using System.Collections.Generic;

namespace AutoRefillSystem.DataAccessLayer.Models
{
    public class PurchaseOrder
    {
        public int IPOID { get; set; }

        public int IShopID { get; set; }

        public string VStatus { get; set; }

        public DateTime DTGeneratedDate { get; set; }

        public DateTime? DTApprovedDate { get; set; }

        public decimal? DTotalAmount { get; set; }

        public string VNotes { get; set; }

        public string VGeneratedBy { get; set; }

        public DateTime DTCreatedDate { get; set; }

        public string VCreatedBy { get; set; }

        public virtual List<PurchaseOrderItem> Items { get; set; }
    }
}