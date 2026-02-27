using System.Collections.Generic;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.DataAccessLayer.Interfaces
{
    public interface IPurchaseOrderRepository
    {
        PurchaseOrder GetPurchaseOrderById(int poId);
        List<PurchaseOrder> GetPurchaseOrdersByShopId(int shopId);
        int CreatePurchaseOrder(PurchaseOrder po);
        bool UpdatePOStatus(int poId, string status);
    }
}