using AutoRefillSystem.BusinessLogicLayer;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.BusinessLogicLayer.Interfaces
{
    public interface IShopService
    {
        // Registration
        Result<int> RegisterShop(string ownerName, string email, string password,
                                 string shopName, string address, string city,
                                 string phone, string gstNumber);

        // Authentication (Shop Owner login)
        Result<Shop> AuthenticateShopOwner(string email, string password);

        // Retrieval
        Result<Shop> GetShopById(int shopId);
        Result<Shop> GetShopByEmail(string email);

        // Update
        Result<bool> UpdateShop(Shop shop);
    }
}