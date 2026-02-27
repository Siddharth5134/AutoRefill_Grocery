using System.Web;
using System.Web.Mvc;
using AutoRefillSystem.BusinessLogicLayer.Helpers;

namespace AutoRefillSystem.Filters
{
    public class RoleAuthorizeAttribute : AuthorizeAttribute
    {
        private readonly string _requiredRole;

        public RoleAuthorizeAttribute(string requiredRole)
        {
            _requiredRole = requiredRole;
        }

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            if (!httpContext.User.Identity.IsAuthenticated)
                return false;

            return SessionHelper.UserRole == _requiredRole;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (!filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                filterContext.Result = new RedirectResult("~/Auth/Login");
            }
            else if (SessionHelper.IsAdmin())
            {
                filterContext.Result = new RedirectResult("~/Admin/Index");
            }
            else if (SessionHelper.IsShopOwner())
            {
                filterContext.Result = new RedirectResult("~/ShopOwner/Dashboard");
            }
            else
            {
                filterContext.Result = new RedirectResult("~/Auth/Login");
            }
        }
    }
}
