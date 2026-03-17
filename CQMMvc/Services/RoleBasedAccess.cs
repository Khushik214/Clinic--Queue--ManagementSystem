using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CQMMvc.Services
{
    public class RoleBasedAccess : ActionFilterAttribute, IAuthorizationFilter
    {
        private readonly string[] _allowedRoles;

        public RoleBasedAccess(params string[] allowedRoles)
        {
            _allowedRoles = allowedRoles;
        }

        public void OnAuthorization(AuthorizationFilterContext filterContext)
        {
            var userRole = filterContext.HttpContext.Session.GetString("UserRole");
            
            if (string.IsNullOrEmpty(userRole) || !_allowedRoles.Contains(userRole.ToLower()))
            {
                filterContext.Result = new RedirectResult("~/Auth/Login");
            }
        }
    }
}
