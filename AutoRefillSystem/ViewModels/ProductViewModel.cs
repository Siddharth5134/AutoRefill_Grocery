using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.ViewModels
{
    // Used for Create and Edit form
    public class ProductFormViewModel
    {
        public ProductFormViewModel()
        {
            CategoryOptions = new List<SelectListItem>();
            SubCategoryOptions = new List<SelectListItem>();
        }

        public int IProductID { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [Display(Name = "Product Name")]
        [StringLength(255, ErrorMessage = "Name too long")]
        public string VProductName { get; set; }

        [Display(Name = "Master Category")]
        public int? ICategoryID { get; set; }

        [Display(Name = "Sub Category")]
        public int? ISubCategoryID { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Display(Name = "Default Unit Price (₹)")]
        [Range(0, 999999, ErrorMessage = "Price must be 0 or more")]
        public decimal DVDefaultUnitPrice { get; set; }

        public string VBrand { get; set; }
        public string VFlavor { get; set; }
        public string VPackSize { get; set; }
        public string VUnit { get; set; }

        // For dropdowns
        public List<SelectListItem> CategoryOptions { get; set; }
        public List<SelectListItem> SubCategoryOptions { get; set; }
        
        // Note: NewCategory support might require adding to Category table first 
        // in a real app, but for now we focus on the existing categories.
        public string NewCategory { get; set; } 
    }

    // Used for the products list page
    public class ProductListViewModel
    {
        public List<ProductRowViewModel> Products { get; set; }
        public string SearchTerm { get; set; }
        public int? SelectedCategoryID { get; set; }
        public int? SelectedSubCategoryID { get; set; }
        public List<Category> Categories { get; set; }
        public List<SubCategory> SubCategories { get; set; }
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class ProductRowViewModel
    {
        public int IProductID { get; set; }
        public string VProductName { get; set; }
        public string VCategoryName { get; set; }
        public string VSubCategoryName { get; set; }
        public decimal DVDefaultUnitPrice { get; set; }
        public int ShopCount { get; set; }
        
        // Grouping support
        public string VPackSize { get; set; }
        public string VUnit { get; set; }
        public string VBrand { get; set; }
        public string VSubCategory { get; set; }
        public List<ProductVariationViewModel> Variations { get; set; }
        
        public ProductRowViewModel()
        {
            Variations = new List<ProductVariationViewModel>();
        }

        public bool HasVariations 
        { 
            get { return Variations != null && Variations.Count > 0; } 
        }
    }

    public class ProductVariationViewModel
    {
        public int IProductID { get; set; }
        public string VPackSize { get; set; }
        public string VUnit { get; set; }
        public string VBrand { get; set; }
        public string VSubCategory { get; set; }
        public decimal DVDefaultUnitPrice { get; set; }
    }
}



