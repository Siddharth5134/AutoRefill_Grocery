using AutoRefillSystem.BusinessLogicLayer;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.BusinessLogicLayer.Interfaces
{
    public interface IAdminService
    {
        /// Register new admin (shop owner)
        /// Input: email, password
        /// Output: Result with new admin ID or error message
        /// 
        /// What it does:
        /// 1. Validate email format
        /// 2. Validate password strength
        /// 3. Check if email already exists
        /// 4. Hash password (NEVER store plain password!)
        /// 5. Save to database
        /// 6. Return new admin ID
        Result<int> RegisterAdmin(string email, string password);

    
        /// Authenticate admin login
        /// Input: email, password
        /// Output: Result with Admin object or error message
        /// What it does:
        /// 1. Find admin by email
        /// 2. Verify password matches
        /// 3. Update last login date
        /// 4. Return admin data
        Result<Admin> AuthenticateAdmin(string email, string password);


        /// Get admin by ID
        /// Used after login to retrieve full admin details
        Result<Admin> GetAdminById(int adminId);

        /// Change admin password
        /// Input: adminId, oldPassword, newPassword
        /// Output: Success or error message
        Result<bool> ChangePassword(int adminId, string oldPassword, string newPassword);
    }
}