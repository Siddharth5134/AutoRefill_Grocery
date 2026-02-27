using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace AutoRefillSystem.Controllers
{
    public class TestController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult TestConnection()
        {
            ViewBag.Results = new System.Collections.Generic.List<string>();

            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["BasicTraining"].ConnectionString;

                if (string.IsNullOrEmpty(connStr))
                {
                    ViewBag.Results.Add(" Connection string 'BasicTraining' not found in Web.config");
                    ViewBag.Success = false;
                    return View("Index");
                }

                ViewBag.Results.Add(" Connection string found");

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    ViewBag.Results.Add(" Successfully connected to database!");

                    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM ars.Product", conn);
                    int count = (int)cmd.ExecuteScalar();

                    ViewBag.Results.Add(" Found " + count + " products in ars.Product table");
                    ViewBag.Success = true;
                }
            }
            catch (Exception ex)
            {
                ViewBag.Results.Add(" ERROR: " + ex.Message);
                if (ex.InnerException != null)
                {
                    ViewBag.Results.Add(" Details: " + ex.InnerException.Message);
                }
                ViewBag.Success = false;
            }

            return View("Index");
        }
    }
}