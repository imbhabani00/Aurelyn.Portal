using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ShopEase.WebApp.Helpers;

namespace Aurelyn.App.Attributes
{
    public class HasPermissionAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string _permissionCode;

        public HasPermissionAttribute(string permissionCode)
        {
            _permissionCode = permissionCode;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var permissions = SessionHelper.GetPermissions(
                context.HttpContext.Session);

            if (!permissions.Contains(_permissionCode))
            {
                context.Result = new ForbidResult();
            }
        }
    }
}