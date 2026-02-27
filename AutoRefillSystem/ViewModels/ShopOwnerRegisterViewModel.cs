using System.ComponentModel.DataAnnotations;

namespace AutoRefillSystem.ViewModels
{
    public class ShopOwnerRegisterViewModel
    {
        // ── Owner Details ──────────────────────────
        [Required(ErrorMessage = "Owner name is required")]
        [Display(Name = "Your Full Name")]
        public string VOwnerName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [Display(Name = "Email Address")]
        public string VEmail { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string VPassword { get; set; }

        [Required(ErrorMessage = "Confirm password is required")]
        [DataType(DataType.Password)]
        [Compare("VPassword", ErrorMessage = "Passwords do not match")]
        [Display(Name = "Confirm Password")]
        public string VConfirmPassword { get; set; }

        // ── Shop Details ───────────────────────────
        [Required(ErrorMessage = "Shop name is required")]
        [Display(Name = "Shop Name")]
        public string VShopName { get; set; }

        [Display(Name = "Address")]
        public string VAddress { get; set; }

        [Display(Name = "City")]
        public string VCity { get; set; }

        [Display(Name = "Phone Number")]
        public string VPhone { get; set; }

        [Display(Name = "GST Number")]
        public string VGSTNumber { get; set; }
    }
}
