using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AutoRefillSystem.ViewModels
{
    public class UserListViewModel
    {
        public List<UserRowViewModel> Users { get; set; }
        public string SuccessMessage { get; set; }
        public string ErrorMessage { get; set; }

        public string SearchTerm { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }

        public UserListViewModel()
        {
            Users = new List<UserRowViewModel>();
        }
    }

    public class UserFormViewModel
    {
        public int IShopID { get; set; }

        [Required(ErrorMessage = "Shop Name is required")]
        [Display(Name = "Shop Name")]
        public string VShopName { get; set; }

        [Required(ErrorMessage = "Owner Name is required")]
        [Display(Name = "Owner Full Name")]
        public string VOwnerName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string VEmail { get; set; }

        [Display(Name = "Password")]
        [DataType(DataType.Password)]
        public string VPassword { get; set; }

        [Required(ErrorMessage = "City is required")]
        public string VCity { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid Phone Number")]
        public string VPhone { get; set; }

        [Display(Name = "GST Number")]
        public string VGSTNumber { get; set; }

        [Display(Name = "Full Address")]
        public string VAddress { get; set; }

        public bool BIsActive { get; set; }
        
        public bool IsEditMode { get { return IShopID > 0; } }
    }

    public class UserRowViewModel
    {
        public int IShopID { get; set; }
        public string VShopName { get; set; }
        public string VOwnerName { get; set; }
        public string VEmail { get; set; }
        public string VPhone { get; set; }
        public string VCity { get; set; }
        public bool BIsActive { get; set; }
        public DateTime DTCreatedDate { get; set; }
    }
}
