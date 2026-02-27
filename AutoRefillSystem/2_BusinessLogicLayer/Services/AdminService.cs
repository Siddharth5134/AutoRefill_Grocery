using System;
using AutoRefillSystem.BusinessLogicLayer.Helpers;
using AutoRefillSystem.BusinessLogicLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.BusinessLogicLayer.Services
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _adminRepository;

        public AdminService(IAdminRepository adminRepository)
        {
            if (adminRepository == null)
            {
                throw new ArgumentNullException("adminRepository");
            }
            _adminRepository = adminRepository;
        }

        public Result<int> RegisterAdmin(string email, string password)
        {
            try
            {
                if (!ValidationHelper.IsValidEmail(email))
                {
                    return Result<int>.Failure(ValidationHelper.GetErrorMessage("Email"), 400);
                }

                if (!ValidationHelper.IsValidPassword(password))
                {
                    return Result<int>.Failure(ValidationHelper.GetErrorMessage("Password"), 400);
                }

                Admin existingAdmin = _adminRepository.GetAdminByEmail(email);
                if (existingAdmin != null)
                {
                    return Result<int>.Failure("Email already registered. Please use a different email.", 400);
                }

                string hashedPassword = PasswordHelper.HashPassword(password);

                Admin newAdmin = new Admin();
                newAdmin.VFirstName = "Admin";
                newAdmin.VLastName = "User";
                newAdmin.VEmail = email;
                newAdmin.VPasswordHash = hashedPassword;
                newAdmin.DTCreatedDate = DateTime.Now;
                newAdmin.BIsActive = true;

                int newAdminId = _adminRepository.CreateAdmin(newAdmin);

                if (newAdminId <= 0)
                {
                    return Result<int>.Failure("Failed to create admin", 500);
                }

                return Result<int>.Success(newAdminId, 201);
            }
            catch (Exception ex)
            {
                return Result<int>.Error(ex, "Error registering admin", 500);
            }
        }

        public Result<Admin> AuthenticateAdmin(string email, string password)
        {
            try
            {
                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    return Result<Admin>.Failure("Email and password required", 400);
                }

                Admin admin = _adminRepository.GetAdminByEmail(email);
                if (admin == null)
                {
                    return Result<Admin>.Failure("Invalid email or password", 401);
                }

                bool isPasswordCorrect = PasswordHelper.VerifyPassword(password, admin.VPasswordHash);
                if (!isPasswordCorrect)
                {
                    return Result<Admin>.Failure("Invalid email or password", 401);
                }

                return Result<Admin>.Success(admin, 200);
            }
            catch (Exception ex)
            {
                return Result<Admin>.Error(ex, "Error authenticating admin", 500);
            }
        }

        public Result<Admin> GetAdminById(int adminId)
        {
            try
            {
                Admin admin = _adminRepository.GetAdminById(adminId);
                if (admin == null)
                {
                    return Result<Admin>.Failure("Admin not found", 404);
                }

                return Result<Admin>.Success(admin, 200);
            }
            catch (Exception ex)
            {
                return Result<Admin>.Error(ex, "Error getting admin", 500);
            }
        }

        public Result<bool> ChangePassword(int adminId, string oldPassword, string newPassword)
        {
            try
            {
                Admin admin = _adminRepository.GetAdminById(adminId);
                if (admin == null)
                {
                    return Result<bool>.Failure("Admin not found", 404);
                }

                bool isOldPasswordCorrect = PasswordHelper.VerifyPassword(oldPassword, admin.VPasswordHash);
                if (!isOldPasswordCorrect)
                {
                    return Result<bool>.Failure("Current password is incorrect", 400);
                }

                if (!ValidationHelper.IsValidPassword(newPassword))
                {
                    return Result<bool>.Failure(ValidationHelper.GetErrorMessage("Password"), 400);
                }

                admin.VPasswordHash = PasswordHelper.HashPassword(newPassword);
                bool success = _adminRepository.UpdateAdmin(admin);

                if (!success)
                {
                    return Result<bool>.Failure("Failed to update password", 500);
                }

                return Result<bool>.Success(true, 200);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex, "Error changing password", 500);
            }
        }
    }
}