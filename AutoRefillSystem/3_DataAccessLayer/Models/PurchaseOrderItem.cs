using System;

namespace AutoRefillSystem.DataAccessLayer.Models
{
    public class PurchaseOrderItem
    {
        public int IPOItemID { get; set; }

        public int IPOID { get; set; }

        public int IProductID { get; set; }

        public int IShopProductID { get; set; }

        public decimal? DCurrentStockSnapshot { get; set; }
        public decimal? DReorderPointSnapshot { get; set; }
        public decimal? DDAS_Snapshot { get; set; }

        public int ISuggestedQty { get; set; }
        public int? IFinalQty { get; set; }

        public decimal? DEstimatedCost { get; set; }

        public string VReasonTriggered { get; set; }

        public DateTime DTCreatedDate { get; set; }
    }
}