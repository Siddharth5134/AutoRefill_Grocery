using System.Collections.Generic;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.DataAccessLayer.Interfaces
{
    public interface IShopRepository
    {
        int CreateShop(Shop shop);
        Shop GetShopById(int shopId);
        Shop GetShopByEmail(string email);
        bool UpdateShop(Shop shop);
        bool DeleteShop(int shopId);
        List<Shop> GetAllShops();
        PagedResult<Shop> GetShopsPaged(int pageNumber, int pageSize, string search);
    }
}