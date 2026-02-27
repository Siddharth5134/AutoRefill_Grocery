using System;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.DataAccessLayer.Interfaces
{
    public interface IAdminRepository
    {
        int CreateAdmin(Admin admin);
        Admin GetAdminById(int adminId);
        Admin GetAdminByEmail(string email);
        bool UpdateAdmin(Admin admin);
        bool DeleteAdmin(int adminId);
    }
}