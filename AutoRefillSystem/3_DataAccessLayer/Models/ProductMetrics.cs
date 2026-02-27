using System;

namespace AutoRefillSystem.DataAccessLayer.Models
{
    public class ProductMetrics
    {
        public int IMetricID { get; set; }

        public int IShopProductID { get; set; }
        public int IShopID { get; set; }

        public decimal DDAS_30 { get; set; }
        public decimal DDAS_7 { get; set; }

        public decimal DStdDev_30 { get; set; }

        public decimal DTotalSold_30 { get; set; }
        public decimal DTotalSold_7 { get; set; }

        public int IStockoutDays_30 { get; set; }

        public string VVelocityClass { get; set; }

        public decimal? DForecastedDAS { get; set; }

        public int IDataDaysAvailable { get; set; }

        public DateTime DTLastCalculated { get; set; }

        public DateTime? DTUpdatedDate { get; set; }
    }
}