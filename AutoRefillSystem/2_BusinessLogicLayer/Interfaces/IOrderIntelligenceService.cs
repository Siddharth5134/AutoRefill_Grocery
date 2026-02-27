using System;
using System.Collections.Generic;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.BusinessLogicLayer.Interfaces
{
    public interface IOrderIntelligenceService
    {
        Result<bool> RecalculateMetrics(int shopProductId);
        Result<int> RecalculateAllForShop(int shopId);
        Result<int> GenerateDraftOrders(int shopId);
    }
}
