using System;
using System.Text.RegularExpressions;

namespace AutoRefillSystem.BusinessLogicLayer.Helpers
{
    public static class ValidationHelper
    {
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            // More robust standard email regex
            string pattern = @"^[a-zA-Z0-9+_.-]+@[a-zA-Z0-9.-]+\.[a-zA-z]{2,3}$";
            return Regex.IsMatch(email, pattern);
        }

        public static bool IsValidPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password)) return false;
            return password.Length >= 6;
        }

        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;
            // Standard 10 digit or with +91
            string pattern = @"^(\+91[\-\s]?)?[0]?(91)?[6789]\d{9}$";
            return Regex.IsMatch(phone, pattern);
        }

        public static bool IsValidGST(string gst)
        {
            if (string.IsNullOrWhiteSpace(gst)) return true; // Optional usually
            string pattern = @"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z]{1}[1-9A-Z]{1}Z[0-9A-Z]{1}$";
            return Regex.IsMatch(gst, pattern);
        }

        public static bool IsValidRequired(string text)
        {
            return !string.IsNullOrWhiteSpace(text);
        }

        public static string GetErrorMessage(string fieldName)
        {
            if (string.IsNullOrEmpty(fieldName)) return "Invalid input received.";

            switch (fieldName.ToLower())
            {
                case "email":
                    return "A valid email address is required (e.g., user@domain.com).";
                case "password":
                    return "Security password must be at least 6 characters long.";
                case "phone":
                    return "A valid 10-digit mobile number is required.";
                case "gst":
                    return "The provided GST number format is invalid.";
                case "shopname":
                    return "Commercial shop name is mandatory.";
                case "ownername":
                case "fullname":
                    return "Legal owner/representative name is required.";
                case "address":
                    return "Precise business location address is required.";
                case "city":
                    return "Operating city is mandatory for regional logistics.";
                default:
                    return fieldName + " is required and must be valid.";
            }
        }
    }
}