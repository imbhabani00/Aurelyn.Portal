
using Aurelyn.Portal.Constants;
using Aurelyn.Portal.Helper;
using Aurelyn.Portal.Models.Account;
using Aurelyn.Portal.Service.Account;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;

namespace Aurelyn.Portal.Middleware
{
    public class AuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AuthMiddleware> _logger;

        // Refresh 1 minute before access token expiry.
        private const int RefreshBeforeExpiryMinutes = 1;

        public AuthMiddleware(
            RequestDelegate next,
            ILogger<AuthMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(
            HttpContext context,
            IAccountService accountService)
        {
            var path = context.Request.Path.Value?.ToLowerInvariant();

            _logger.LogInformation(
                "AuthMiddleware HIT: {Path}", path);

            // Allow public routes without authentication.
            if (IsPublicRoute(path))
            {
                await _next(context);
                return;
            }

            var accessToken = context.Session.GetString(
                SessionConstants.AccessToken);

            var refreshToken = context.Session.GetString(
                SessionConstants.RefreshToken);

            // Access token is missing.
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                await HandleUnauthorized(context);
                return;
            }

            // Refresh the access token if expired or expiring soon.
            if (IsTokenExpiredOrExpiring(accessToken))
            {
                if (string.IsNullOrWhiteSpace(refreshToken))
                {
                    _logger.LogWarning(
                        "Refresh token is missing.");

                    context.Session.Clear();
                    CookieHelper.DeleteRefreshTokenCookie(
                        context.Response);

                    await HandleUnauthorized(context);
                    return;
                }

                try
                {
                    var result = await accountService.RefreshTokenAsync(
                        accessToken,
                        refreshToken);

                    if (result?.Status != true ||
                        result.Response == null)
                    {
                        _logger.LogWarning(
                            "Refresh token API failed.");

                        context.Session.Clear();
                        CookieHelper.DeleteRefreshTokenCookie(
                            context.Response);

                        await HandleUnauthorized(context);
                        return;
                    }

                    var token = JsonConvert.DeserializeObject<TokenResponseModel>(
                        result.Response.ToString()!);

                    if (token == null ||
                        string.IsNullOrWhiteSpace(token.AccessToken))
                    {
                        _logger.LogWarning(
                            "Refresh API returned an invalid access token.");

                        context.Session.Clear();
                        CookieHelper.DeleteRefreshTokenCookie(
                            context.Response);

                        await HandleUnauthorized(context);
                        return;
                    }

                    // Save the new access token in Session.
                    context.Session.SetString(
                        SessionConstants.AccessToken,
                        token.AccessToken);

                    // Save the new refresh token if the API rotated it.
                    if (!string.IsNullOrWhiteSpace(token.RefreshToken))
                    {
                        context.Session.SetString(
                            SessionConstants.RefreshToken,
                            token.RefreshToken);

                        CookieHelper.SetRefreshTokenCookie(
                            context.Response,
                            token.RefreshToken,
                            7);
                    }

                    _logger.LogInformation(
                        "Access token refreshed successfully.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "An error occurred while refreshing the access token.");

                    context.Session.Clear();
                    CookieHelper.DeleteRefreshTokenCookie(
                        context.Response);

                    await HandleUnauthorized(context);
                    return;
                }
            }

            // Continue to the requested controller/action.
            await _next(context);
        }

        private static bool IsPublicRoute(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return true;

            return
                path.Contains(RouteConstants.Login.ToLowerInvariant()) ||
                path.Contains(RouteConstants.Logout.ToLowerInvariant()) ||
                path.Contains(RouteConstants.Register.ToLowerInvariant()) ||
                path.Contains(RouteConstants.VerifyOtp.ToLowerInvariant()) ||
                path.Contains(RouteConstants.ResendOtp.ToLowerInvariant()) ||
                path.Contains(RouteConstants.ForgotPassword.ToLowerInvariant()) ||
                path.Contains(RouteConstants.ResetPassword.ToLowerInvariant()) ||
                path.Contains("/user/getinvitationdetails") ||
                path.Contains("/user/completeinvitation") ||
                path.StartsWith("/error") ||
                path.Contains("/account/sendresetcode");
        }

        private bool IsTokenExpiredOrExpiring(string token)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(token);

                var remainingTime = jwt.ValidTo - DateTime.UtcNow;

                _logger.LogInformation(
                    "Access token remaining time: {RemainingTime}",
                    remainingTime);

                return remainingTime <=
                       TimeSpan.FromMinutes(RefreshBeforeExpiryMinutes);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Unable to read access token expiry.");

                // Treat an unreadable token as invalid.
                return true;
            }
        }

        private static async Task HandleUnauthorized(
            HttpContext context)
        {
            var isAjax =
                context.Request.Headers["X-Requested-With"]
                    == "XMLHttpRequest";

            if (isAjax)
            {
                context.Response.StatusCode =
                    StatusCodes.Status401Unauthorized;

                context.Response.ContentType =
                    "application/json";

                await context.Response.WriteAsJsonAsync(new
                {
                    status = false,
                    message = "Your session has expired. Please login again."
                });

                return;
            }

            context.Response.Redirect(RouteConstants.Login);
        }
    }
}