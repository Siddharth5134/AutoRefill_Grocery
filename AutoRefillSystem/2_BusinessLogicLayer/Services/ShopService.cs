using System;
using System.Collections.Generic;
using AutoRefillSystem.BusinessLogicLayer.Helpers;
using AutoRefillSystem.BusinessLogicLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.BusinessLogicLayer.Services
{
    public class ShopService : IShopService
    {
        private readonly IShopRepository _shopRepository;

        public ShopService(IShopRepository shopRepository)
        {
            if (shopRepository == null)
            {
                throw new ArgumentNullException("shopRepository");
            }
            _shopRepository = shopRepository;
        }

        public Result<int> RegisterShop(string ownerName, string email, string password,
                                        string shopName, string address, string city,
                                        string phone, string gstNumber)
        {
            try
            {
                if (string.IsNullOrEmpty(shopName))
                {
                    return Result<int>.Failure(ValidationHelper.GetErrorMessage("shopname"), 400);
                }

                if (!ValidationHelper.IsValidEmail(email))
                {
                    return Result<int>.Failure(ValidationHelper.GetErrorMessage("email"), 400);
                }

                if (!ValidationHelper.IsValidPassword(password))
                {
                    return Result<int>.Failure(ValidationHelper.GetErrorMessage("password"), 400);
                }

                Shop existing = _shopRepository.GetShopByEmail(email);
                if (existing != null)
                {
                    return Result<int>.Failure("Email already registered", 400);
                }

                Shop shop = new Shop();
                shop.VShopName  = shopName;
                shop.VOwnerName = ownerName;
                shop.VEmail     = email;
                shop.VPassword  = PasswordHelper.HashPassword(password);
                shop.VAddress   = address;
                shop.VCity      = city;
                shop.VPhone     = phone;
                shop.VGSTNumber = gstNumber;
                shop.BIsActive  = true;
                shop.DTCreatedDate = DateTime.Now;
                shop.DTUpdatedDate = DateTime.Now;

                int newId = _shopRepository.CreateShop(shop);
                if (newId <= 0)
                {
                    return Result<int>.Failure("Failed to create shop", 500);
                }

                return Result<int>.Success(newId, 201);
            }
            catch (Exception ex)
            {
                return Result<int>.Error(ex, "Error registering shop", 500);
            }
        }

        public Result<Shop> AuthenticateShopOwner(string email, string password)
        {
            try
            {
                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    return Result<Shop>.Failure("Email and password required", 400);
                }

                Shop shop = _shopRepository.GetShopByEmail(email);
                if (shop == null)
                {
                    return Result<Shop>.Failure("Invalid email or password", 401);
                }

                if (!PasswordHelper.VerifyPassword(password, shop.VPassword))
                {
                    return Result<Shop>.Failure("Invalid email or password", 401);
                }

                shop.DTUpdatedDate = DateTime.Now;
                _shopRepository.UpdateShop(shop);

                return Result<Shop>.Success(shop, 200);
            }
            catch (Exception ex)
            {
                return Result<Shop>.Error(ex, "Error authenticating shop owner", 500);
            }
        }

        public Result<Shop> GetShopById(int shopId)
        {
            try
            {
                Shop shop = _shopRepository.GetShopById(shopId);
                if (shop == null) 
                {
                    return Result<Shop>.Failure("Shop not found", 404);
                }
                return Result<Shop>.Success(shop, 200);
            }
            catch (Exception ex) 
            { 
                return Result<Shop>.Error(ex, "Error getting shop", 500); 
            }
        }

        public Result<Shop> GetShopByEmail(string email)
        {
            try
            {
                Shop shop = _shopRepository.GetShopByEmail(email);
                if (shop == null) 
                {
                    return Result<Shop>.Failure("Shop not found", 404);
                }
                return Result<Shop>.Success(shop, 200);
            }
            catch (Exception ex) 
            { 
                return Result<Shop>.Error(ex, "Error getting shop by email", 500); 
            }
        }

        public Result<bool> UpdateShop(Shop shop)
        {
            try
            {
                if (shop == null) 
                {
                    return Result<bool>.Failure("Shop data required", 400);
                }
                bool ok = _shopRepository.UpdateShop(shop);
                if (!ok) 
                {
                    return Result<bool>.Failure("Failed to update shop", 500);
                }
                return Result<bool>.Success(true, 200);
            }
            catch (Exception ex) 
            { 
                return Result<bool>.Error(ex, "Error updating shop", 500); 
            }
        }

        public Result<List<Shop>> GetAllShops()
        {
            try
            {
                var shops = _shopRepository.GetAllShops();
                return Result<List<Shop>>.Success(shops, 200);
            }
            catch (Exception ex)
            {
                return Result<List<Shop>>.Error(ex, "Error getting all shops", 500);
            }
        }

        public Result<PagedResult<Shop>> GetShopsPaged(int pageNumber, int pageSize, string search)
        {
            try
            {
                var paged = _shopRepository.GetShopsPaged(pageNumber, pageSize, search);
                return Result<PagedResult<Shop>>.Success(paged, 200);
            }
            catch (Exception ex)
            {
                return Result<PagedResult<Shop>>.Error(ex, "Error getting paged shops", 500);
            }
        }

        public Result<bool> DeleteShop(int shopId)
        {
            try
            {
                bool ok = _shopRepository.DeleteShop(shopId);
                if (!ok)
                {
                    return Result<bool>.Failure("Failed to delete shop", 500);
                }
                return Result<bool>.Success(true, 200);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex, "Error deleting shop", 500);
            }
        }
    }
}