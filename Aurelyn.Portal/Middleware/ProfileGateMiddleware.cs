using Aurelyn.Portal.Constants;

namespace Aurelyn.Portal.Middleware
{
    public class ProfileGateMiddleware
    {
        private readonly RequestDelegate _next;
        public ProfileGateMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        private static readonly string[] Allowed =
        {
            "/user/profile",
            "/user/updateprofile",
            "/user/changepassword",
            "/user/getprofilecompletion",

            // Invitation
            "/user/getinvitationdetails",
            "/user/completeinvitation",

            // Doctor profile
            "/doctor/completeprofile",
            "/doctor/updateprofile",

            // Patient profile
            "/patient/completeprofile",
            "/patient/updateprofile",

            "/account/logout",
            "/error",
            "/css",
            "/js",
            "/lib",
            "/images",
            "/favicon"
        };

        public async Task InvokeAsync(HttpContext ctx)
        {
            var path = (ctx.Request.Path.Value ?? "/").ToLowerInvariant();

            // Remove tenant prefix if the URL uses /t/{tenant}/...
            if (path.StartsWith("/t/"))
            {
                var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

                if (segments.Length >= 2)
                    path = "/" + string.Join("/", segments.Skip(2));
            }

            var incomplete = ctx.Session.GetString("ProfileComplete") == "0";

            var roleCode = ctx.Session.GetString("RoleCode");

            // Admin bypass
            if (string.Equals(roleCode, "ADMIN", StringComparison.OrdinalIgnoreCase))
            {
                await _next(ctx);
                return;
            }

            if (!incomplete || Allowed.Any(a => path.StartsWith(a)))
            {
                await _next(ctx);
                return;
            }

            if (ctx.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                ctx.Response.StatusCode = StatusCodes.Status403Forbidden;

                await ctx.Response.WriteAsJsonAsync(new
                {
                    status = false,
                    message = "Please complete your profile first."
                });

                return;
            }

            var redirectUrl = roleCode?.ToUpperInvariant() switch
            {
                "DOCTOR" => "/doctor/completeprofile",
                "PATIENT" => "/patient/completeprofile",
                _ => "/user/profile"
            };

            ctx.Response.Redirect(redirectUrl);
        }
    }
}