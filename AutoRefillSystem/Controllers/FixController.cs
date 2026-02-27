using System;
using System.Collections.Generic;
using System.Web.Mvc;
using AutoRefillSystem.DataAccessLayer.Interfaces;

namespace AutoRefillSystem.Controllers
{
    public class FixController : Controller
    {
        private readonly IDataConnection _dataConnection;

        public FixController(IDataConnection dataConnection)
        {
            if (dataConnection == null)
            {
                throw new ArgumentNullException("dataConnection");
            }
            _dataConnection = dataConnection;
        }

        public ActionResult Database()
        {
            List<string> results = new List<string>();
            
            try
            {
                // 1. Add IAdminID to ars.Shop if missing
                string sql1 = "IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('ars.Shop') AND name = 'IAdminID') " +
                             "BEGIN ALTER TABLE ars.Shop ADD IAdminID INT NULL; END";
                _dataConnection.ExecuteNonQuery(sql1);
                results.Add("Successfully checked/added IAdminID to ars.Shop");

                // 2. Add DTLastLoginDate to ars.Admin if missing
                string sql2 = "IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('ars.Admin') AND name = 'DTLastLoginDate') " +
                             "BEGIN ALTER TABLE ars.Admin ADD DTLastLoginDate DATETIME NULL; END";
                _dataConnection.ExecuteNonQuery(sql2);
                results.Add("Successfully checked/added DTLastLoginDate to ars.Admin");

                ViewBag.Results = results;
                return Content("Database Fixes Applied:\n" + string.Join("\n", results.ToArray()));
            }
            catch (Exception ex)
            {
                return Content("Error applying fixes: " + ex.Message);
            }
        }

        public ActionResult Diagnostics()
        {
            string[] tables = { "Admin", "Shop", "Product", "Category", "ShopProduct", "Consumer", "StockIn", "SaleTransaction", "ProductMetrics", "PurchaseOrder", "PurchaseOrderItem" };
            var results = new List<string>();

            foreach (var t in tables)
            {
                try
                {
                    string sql = "IF EXISTS (SELECT 1 FROM sys.tables t JOIN sys.schemas s ON t.schema_id = s.schema_id WHERE s.name = 'ars' AND t.name = '" + t + "') SELECT 1 ELSE SELECT 0";
                    var obj = _dataConnection.ExecuteScalar(sql);
                    bool exists = obj != null && obj.ToString() == "1";
                    results.Add(t + ": " + (exists ? "✅ EXISTS" : "❌ MISSING"));
                }
                catch (Exception ex) { results.Add(t + ": ERROR (" + ex.Message + ")"); }
            }

            return Content("System Schema Diagnostics:\n\n" + string.Join("\n", results.ToArray()));
        }
    }
}
