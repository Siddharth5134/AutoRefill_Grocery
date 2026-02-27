namespace AutoRefillSystem.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int IAdminID { get; set; }
        public string VEmail { get; set; }
        public int TotalProductsInCatalog { get; set; }   // count of ars.Product rows
    }
}
