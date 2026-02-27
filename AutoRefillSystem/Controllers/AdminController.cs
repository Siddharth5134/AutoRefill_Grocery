using System.Web.Mvc;
using AutoRefillSystem.BusinessLogicLayer.Interfaces;
using AutoRefillSystem.BusinessLogicLayer.Helpers;
using AutoRefillSystem.Filters;
using AutoRefillSystem.ViewModels;

namespace AutoRefillSystem.Controllers
{
    [RoleAuthorize("Admin")]
    public class AdminController : Controller
    {
        private readonly IProductService _productService;

        public AdminController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public ActionResult Index()
        {
            var productResult = _productService.GetAllProducts();
            int catalogCount = productResult.IsSuccess ? productResult.Data.Count : 0;

            var model = new AdminDashboardViewModel
            {
                IAdminID               = SessionHelper.AdminId ?? 0,
                VEmail                 = SessionHelper.AdminEmail,
                TotalProductsInCatalog = catalogCount
            };

            return View(model);
        }
    }
}
