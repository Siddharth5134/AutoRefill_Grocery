using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AutoRefillSystem.DataAccessLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.DataAccessLayer.Implementation
{
    public class PurchaseOrderRepository : IPurchaseOrderRepository
    {
        private readonly IDataConnection _dataConnection;

        public PurchaseOrderRepository(IDataConnection dataConnection)
        {
            if (dataConnection == null)
            {
                throw new ArgumentNullException("dataConnection");
            }
            _dataConnection = dataConnection;
        }

        public PurchaseOrder GetPurchaseOrderById(int poId)
        {
            /*
            string spName = "ars.SP_PurchaseOrder_GetByID";
            var parameters = new[] { new SqlParameter("@IPOID", poId) };
            */

            string query = "SELECT * FROM ars.PurchaseOrder WHERE IPOID = @IPOID";
            var parameters = new[] { new SqlParameter("@IPOID", poId) };

            try
            {
                var dt = _dataConnection.ExecuteQuery(query, parameters);
                if (dt.Rows.Count == 0) return null;

                var po = MapRowToPO(dt.Rows[0]);
                po.Items = GetItemsByPOId(poId);
                return po;
            }
            catch (Exception ex)
            {
                throw new Exception("Error getting PO by ID", ex);
            }
        }

        public List<PurchaseOrder> GetPurchaseOrdersByShopId(int shopId)
        {
            /*
            string spName = "ars.SP_PurchaseOrder_GetByShop";
            var parameters = new[] { new SqlParameter("@IShopID", shopId) };
            */

            string query = "SELECT * FROM ars.PurchaseOrder WHERE IShopID = @IShopID ORDER BY DTGeneratedDate DESC";
            var parameters = new[] { new SqlParameter("@IShopID", shopId) };

            try
            {
                var dt = _dataConnection.ExecuteQuery(query, parameters);
                var list = new List<PurchaseOrder>();

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(MapRowToPO(row));
                }

                return list;
            }
            catch (Exception ex)
            {
                throw new Exception("Error getting POs for shop", ex);
            }
        }

        public int CreatePurchaseOrder(PurchaseOrder po)
        {
            /*
            string spName = "ars.SP_PurchaseOrder_Create";

            var parameters = new[]
            {
                new SqlParameter("@IShopID",          po.IShopID),
                new SqlParameter("@VStatus",          po.VStatus ?? "Draft"),
                new SqlParameter("@DTGeneratedDate",  po.DTGeneratedDate),
                new SqlParameter("@VNotes",           po.VNotes ?? (object)DBNull.Value),
                new SqlParameter("@VGeneratedBy",     po.VGeneratedBy ?? "System"),
                new SqlParameter("@DTCreatedDate",    po.DTCreatedDate),
                new SqlParameter("@VCreatedBy",       po.VCreatedBy ?? (object)DBNull.Value)
            };
            */

            string query = "INSERT INTO ars.PurchaseOrder (IShopID, VStatus, DTGeneratedDate, VNotes, VGeneratedBy, DTCreatedDate, VCreatedBy) " +
                           "VALUES (@IShopID, @VStatus, @DTGeneratedDate, @VNotes, @VGeneratedBy, @DTCreatedDate, @VCreatedBy); SELECT SCOPE_IDENTITY();";

            var parameters = new[]
            {
                new SqlParameter("@IShopID",          po.IShopID),
                new SqlParameter("@VStatus",          po.VStatus ?? "Draft"),
                new SqlParameter("@DTGeneratedDate",  po.DTGeneratedDate),
                new SqlParameter("@VNotes",           po.VNotes ?? (object)DBNull.Value),
                new SqlParameter("@VGeneratedBy",     po.VGeneratedBy ?? "System"),
                new SqlParameter("@DTCreatedDate",    po.DTCreatedDate),
                new SqlParameter("@VCreatedBy",       po.VCreatedBy ?? (object)DBNull.Value)
            };

            try
            {
                var result = _dataConnection.ExecuteScalar(query, parameters);
                int poId = result != null ? Convert.ToInt32(result) : 0;

                if (poId > 0 && po.Items != null)
                {
                    foreach (var item in po.Items)
                    {
                        item.IPOID = poId;
                        CreatePurchaseOrderItem(item);
                    }
                }

                return poId;
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating PO", ex);
            }
        }

        public bool UpdatePOStatus(int poId, string status)
        {
            /*
            string spName = "ars.SP_PurchaseOrder_UpdateStatus";
            var parameters = new[]
            {
                new SqlParameter("@IPOID", poId),
                new SqlParameter("@VStatus", status)
            };
            */

            string query = "UPDATE ars.PurchaseOrder SET VStatus = @VStatus";
            if (status == "Approved") query += ", DTApprovedDate = GETDATE()";
            query += " WHERE IPOID = @IPOID";

            var parameters = new[]
            {
                new SqlParameter("@IPOID", poId),
                new SqlParameter("@VStatus", status)
            };

            try
            {
                return _dataConnection.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating PO status", ex);
            }
        }

        private List<PurchaseOrderItem> GetItemsByPOId(int poId)
        {
            /*
            string spName = "ars.SP_PurchaseOrderItem_GetByPOID";
            var parameters = new[] { new SqlParameter("@IPOID", poId) };
            */

            string query = "SELECT * FROM ars.PurchaseOrderItem WHERE IPOID = @IPOID";
            var parameters = new[] { new SqlParameter("@IPOID", poId) };

            var dt = _dataConnection.ExecuteQuery(query, parameters);
            var items = new List<PurchaseOrderItem>();
            foreach (DataRow row in dt.Rows)
            {
                items.Add(MapRowToPOItem(row));
            }
            return items;
        }

        private int CreatePurchaseOrderItem(PurchaseOrderItem item)
        {
            /*
            string spName = "ars.SP_PurchaseOrderItem_Create";

            var parameters = new[]
            {
                new SqlParameter("@IPOID",                 item.IPOID),
                new SqlParameter("@IProductID",           item.IProductID),
                new SqlParameter("@IShopProductID",       item.IShopProductID),
                new SqlParameter("@DCurrentStockSnapshot", item.DCurrentStockSnapshot ?? (object)DBNull.Value),
                new SqlParameter("@DReorderPointSnapshot", item.DReorderPointSnapshot ?? (object)DBNull.Value),
                new SqlParameter("@DDAS_Snapshot",         item.DDAS_Snapshot ?? (object)DBNull.Value),
                new SqlParameter("@ISuggestedQty",         item.ISuggestedQty),
                new SqlParameter("@IFinalQty",             item.IFinalQty ?? (object)DBNull.Value),
                new SqlParameter("@DEstimatedCost",        item.DEstimatedCost ?? (object)DBNull.Value),
                new SqlParameter("@VReasonTriggered",      item.VReasonTriggered ?? (object)DBNull.Value),
                new SqlParameter("@DTCreatedDate",         item.DTCreatedDate)
            };
            */

            string query = "INSERT INTO ars.PurchaseOrderItem (IPOID, IProductID, IShopProductID, DCurrentStockSnapshot, DReorderPointSnapshot, DDAS_Snapshot, ISuggestedQty, IFinalQty, DEstimatedCost, VReasonTriggered, DTCreatedDate) " +
                           "VALUES (@IPOID, @IProductID, @IShopProductID, @DCurrentStockSnapshot, @DReorderPointSnapshot, @DDAS_Snapshot, @ISuggestedQty, @IFinalQty, @DEstimatedCost, @VReasonTriggered, @DTCreatedDate); SELECT SCOPE_IDENTITY();";

            var parameters = new[]
            {
                new SqlParameter("@IPOID",                 item.IPOID),
                new SqlParameter("@IProductID",           item.IProductID),
                new SqlParameter("@IShopProductID",       item.IShopProductID),
                new SqlParameter("@DCurrentStockSnapshot", item.DCurrentStockSnapshot ?? (object)DBNull.Value),
                new SqlParameter("@DReorderPointSnapshot", item.DReorderPointSnapshot ?? (object)DBNull.Value),
                new SqlParameter("@DDAS_Snapshot",         item.DDAS_Snapshot ?? (object)DBNull.Value),
                new SqlParameter("@ISuggestedQty",         item.ISuggestedQty),
                new SqlParameter("@IFinalQty",             item.IFinalQty ?? (object)DBNull.Value),
                new SqlParameter("@DEstimatedCost",        item.DEstimatedCost ?? (object)DBNull.Value),
                new SqlParameter("@VReasonTriggered",      item.VReasonTriggered ?? (object)DBNull.Value),
                new SqlParameter("@DTCreatedDate",         item.DTCreatedDate)
            };

            var result = _dataConnection.ExecuteScalar(query, parameters);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        private PurchaseOrder MapRowToPO(DataRow row)
        {
            return new PurchaseOrder
            {
                IPOID = (int)row["IPOID"],
                IShopID = (int)row["IShopID"],
                VStatus = (string)row["VStatus"],
                DTGeneratedDate = (DateTime)row["DTGeneratedDate"],
                DTApprovedDate = row["DTApprovedDate"] == DBNull.Value ? null : (DateTime?)row["DTApprovedDate"],
                DTotalAmount = row["DTotalAmount"] == DBNull.Value ? null : (decimal?)row["DTotalAmount"],
                VNotes = row["VNotes"] == DBNull.Value ? null : (string)row["VNotes"],
                VGeneratedBy = (string)row["VGeneratedBy"],
                DTCreatedDate = (DateTime)row["DTCreatedDate"],
                VCreatedBy = row["VCreatedBy"] == DBNull.Value ? null : (string)row["VCreatedBy"]
            };
        }

        private PurchaseOrderItem MapRowToPOItem(DataRow row)
        {
            return new PurchaseOrderItem
            {
                IPOItemID = (int)row["IPOItemID"],
                IPOID = (int)row["IPOID"],
                IProductID = (int)row["IProductID"],
                IShopProductID = (int)row["IShopProductID"],
                DCurrentStockSnapshot = row["DCurrentStockSnapshot"] == DBNull.Value ? null : (decimal?)row["DCurrentStockSnapshot"],
                DReorderPointSnapshot = row["DReorderPointSnapshot"] == DBNull.Value ? null : (decimal?)row["DReorderPointSnapshot"],
                DDAS_Snapshot = row["DDAS_Snapshot"] == DBNull.Value ? null : (decimal?)row["DDAS_Snapshot"],
                ISuggestedQty = (int)row["ISuggestedQty"],
                IFinalQty = row["IFinalQty"] == DBNull.Value ? null : (int?)row["IFinalQty"],
                DEstimatedCost = row["DEstimatedCost"] == DBNull.Value ? null : (decimal?)row["DEstimatedCost"],
                VReasonTriggered = row["VReasonTriggered"] == DBNull.Value ? null : (string)row["VReasonTriggered"],
                DTCreatedDate = (DateTime)row["DTCreatedDate"]
            };
        }
    }
}