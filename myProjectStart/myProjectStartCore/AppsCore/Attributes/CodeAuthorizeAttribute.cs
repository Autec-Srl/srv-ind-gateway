using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;

namespace myProjectStartCore.AppsCore
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class CodeAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string _role;

        public CodeAuthorizeAttribute(string role)
        {
            _role = role;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            // Check if AllowAnonymous is present
            var hasAllowAnonymous = context.ActionDescriptor.EndpointMetadata
                .Any(em => em is AllowAnonymousAttribute);
            if (hasAllowAnonymous) return;

            // Check if user is authenticated
            if (context.HttpContext.User?.Identity?.IsAuthenticated != true)
            {
                context.Result = new RedirectToActionResult("Login", "Auth", null);
                return;
            }

            // Check roles from session
            var session = context.HttpContext.Session;
            var rolesJson = session.GetString("Roles");
            if (string.IsNullOrEmpty(rolesJson))
            {
                context.Result = new ViewResult { ViewName = "AccessError" };
                return;
            }

            var roles = JsonSerializer.Deserialize<List<string>>(rolesJson);
            if (roles == null || !roles.Contains(_role))
            {
                context.Result = new ViewResult { ViewName = "AccessError" };
                return;
            }
        }
    }
}
