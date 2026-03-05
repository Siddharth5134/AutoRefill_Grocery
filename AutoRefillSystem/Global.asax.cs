using System;
using System.Configuration;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using AutoRefillSystem.BusinessLogicLayer.Interfaces;
using AutoRefillSystem.BusinessLogicLayer.Services;
using AutoRefillSystem.DataAccessLayer.Implementation;
using AutoRefillSystem.DataAccessLayer.Interfaces;
using AutoRefillSystem.Controllers;

namespace AutoRefillSystem
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            WebApiConfig.Register(GlobalConfiguration.Configuration);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            AuthConfig.RegisterAuth();

            RegisterDependencies();
        }

        private void RegisterDependencies()
        {
            string connStr = ConfigurationManager.ConnectionStrings["BasicTraining"].ConnectionString;
            IDataConnection db = new DataConnection(connStr);

            SimpleInjectorDependencyResolver resolver = new SimpleInjectorDependencyResolver();

            // ── DAL ────────────────────────────────────────────────
            resolver.Register<IDataConnection>(delegate { return db; });
            resolver.Register<IAdminRepository>(delegate { return new AdminRepository(db); });
            resolver.Register<IShopRepository>(delegate { return new ShopRepository(db); });
            resolver.Register<IProductRepository>(delegate { return new ProductRepository(db); });
            resolver.Register<IShopProductRepository>(delegate { return new ShopProductRepository(db); });
            resolver.Register<IConsumerRepository>(delegate { return new ConsumerRepository(db); });
            resolver.Register<IStockInRepository>(delegate { return new StockInRepository(db); });
            resolver.Register<ISaleTransactionRepository>(delegate { return new SaleTransactionRepository(db); });
            resolver.Register<IProductMetricsRepository>(delegate { return new ProductMetricsRepository(db); });
            resolver.Register<IPurchaseOrderRepository>(delegate { return new PurchaseOrderRepository(db); });

            // ── BLL ────────────────────────────────────────────────
            resolver.Register<IAdminService>(delegate { return new AdminService(new AdminRepository(db)); });
            resolver.Register<IShopService>(delegate { return new ShopService(new ShopRepository(db)); });
            resolver.Register<IProductService>(delegate { return new ProductService(new ProductRepository(db)); });
            resolver.Register<IShopProductService>(delegate { return new ShopProductService(new ShopProductRepository(db), new ProductRepository(db)); });
            resolver.Register<IStockInService>(delegate { return new StockInService(new StockInRepository(db), new ShopProductRepository(db)); });
            resolver.Register<ISaleTransactionService>(delegate { return new SaleTransactionService(new SaleTransactionRepository(db), new ShopProductRepository(db)); });
            resolver.Register<IOrderIntelligenceService>(delegate { 
                return new OrderIntelligenceService(
                    new SaleTransactionRepository(db), 
                    new ShopProductRepository(db), 
                    new ProductMetricsRepository(db), 
                    new PurchaseOrderRepository(db)
                ); 
            });

            // ── Controllers ────────────────────────────────────────
            resolver.Register<Controllers.AuthController>(delegate { 
                return new Controllers.AuthController(
                    new AdminService(new AdminRepository(db)), 
                    new ShopService(new ShopRepository(db))
                ); 
            });
            resolver.Register<Controllers.AdminController>(delegate { 
                return new Controllers.AdminController(
                    new ProductService(new ProductRepository(db))
                ); 
            });
            resolver.Register<Controllers.ShopOwnerController>(delegate { 
                return new Controllers.ShopOwnerController(
                    new ShopService(new ShopRepository(db)),
                    new ShopProductService(new ShopProductRepository(db), new ProductRepository(db))
                ); 
            });
            resolver.Register<Controllers.ErrorController>(delegate { return new Controllers.ErrorController(); });
            resolver.Register<Controllers.FixController>(delegate { return new Controllers.FixController(db); });
            resolver.Register<Controllers.ProductCatalogController>(delegate { 
                return new Controllers.ProductCatalogController(
                    new ProductService(new ProductRepository(db))
                ); 
            });
            resolver.Register<Controllers.TestController>(delegate { return new Controllers.TestController(); });
            resolver.Register<Controllers.StockManagementController>(delegate { 
                return new Controllers.StockManagementController(
                    new ShopProductService(new ShopProductRepository(db), new ProductRepository(db)),
                    new ProductService(new ProductRepository(db)),
                    new StockInService(new StockInRepository(db), new ShopProductRepository(db)),
                    new SaleTransactionService(new SaleTransactionRepository(db), new ShopProductRepository(db)),
                    new OrderIntelligenceService(
                        new SaleTransactionRepository(db), 
                        new ShopProductRepository(db), 
                        new ProductMetricsRepository(db), 
                        new PurchaseOrderRepository(db)
                    )
                ); 
            });
            resolver.Register<Controllers.UserManagementController>(delegate { 
                return new Controllers.UserManagementController(
                    new ShopService(new ShopRepository(db))
                ); 
            });

            DependencyResolver.SetResolver(resolver);
        }

        protected void Application_Error()
        {
            Exception ex = Server.GetLastError();
            HttpException httpEx = ex as HttpException;

            if (httpEx != null)
            {
                if (httpEx.GetHttpCode() == 404)
                {
                    Response.Clear();
                    Server.ClearError();
                    Response.Redirect("~/Auth/Login");
                    return;
                }
            }

            if (ex != null)
            {
                System.Diagnostics.Debug.WriteLine("App Error: " + ex.Message);
            }
        }
    }
}