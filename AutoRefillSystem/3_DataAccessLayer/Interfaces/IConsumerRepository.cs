using System.Collections.Generic;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.DataAccessLayer.Interfaces
{
    public interface IConsumerRepository
    {
        Consumer GetConsumerById(int consumerId);
        List<Consumer> GetConsumersByShopId(int shopId);
        int CreateConsumer(Consumer consumer);
    }
}