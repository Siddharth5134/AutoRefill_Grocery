using System.Web;

namespace AutoRefillSystem.BusinessLogicLayer.Helpers
{
    public static class SessionHelper
    {
        private static HttpSessionStateBase Session
        {
            get { return new HttpSessionStateWrapper(HttpContext.Current.Session); }
        }

        public static string UserRole
        {
            get { return Session["UserRole"] as string; }
            set { Session["UserRole"] = value; }
        }

        public static int? AdminId
        {
            get { return Session["AdminID"] as int?; }
            set { Session["AdminID"] = value; }
        }

        public static int? ShopId
        {
            get { return Session["ShopID"] as int?; }
            set { Session["ShopID"] = value; }
        }

        public static string AdminEmail
        {
            get { return Session["AdminEmail"] as string; }
            set { Session["AdminEmail"] = value; }
        }

        public static string ShopOwnerName
        {
            get { return Session["ShopOwnerName"] as string; }
            set { Session["ShopOwnerName"] = value; }
        }

        public static string ShopName
        {
            get { return Session["ShopName"] as string; }
            set { Session["ShopName"] = value; }
        }

        public static void ClearSession()
        {
            Session.Clear();
            Session.Abandon();
        }

        public static bool IsLoggedIn()
        {
            return !string.IsNullOrEmpty(UserRole);
        }

        public static bool IsAdmin()
        {
            return UserRole == "Admin";
        }

        public static bool IsShopOwner()
        {
            return UserRole == "ShopOwner";
        }
    }
}
