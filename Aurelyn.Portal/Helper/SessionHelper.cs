using Aurelyn.Portal.Constants;
using Aurelyn.Portal.Models.Common;
using Newtonsoft.Json;

namespace ShopEase.WebApp.Helpers
{
    public class SessionHelper
    {
        #region Setters
        public static void SetAccessToken(ISession session, string? token)
            => session.SetString(SessionConstants.AccessToken, token ?? string.Empty);

        public static void SetRefreshToken(ISession session, string? token)
            => session.SetString(SessionConstants.RefreshToken, token ?? string.Empty);

        public static void SetUserId(ISession session, int userId)
            => session.SetInt32(SessionConstants.UserId, userId);

        public static void SetRoleCode(ISession session, string? roleCode)
            => session.SetString(SessionConstants.RoleCode, roleCode ?? string.Empty);

        public static void SetRoleId(ISession session, int roleId)
            => session.SetInt32(SessionConstants.RoleId, roleId);

        public static void SetRoleName(ISession session, string? roleName)
            => session.SetString(SessionConstants.RoleName, roleName ?? string.Empty);

        public static void SetTenantId(ISession session, int tenantId)
            => session.SetInt32(SessionConstants.TenantId, tenantId);

        public static void SetUserFullName(ISession session, string? fullName)
            => session.SetString(SessionConstants.UserFullName, fullName ?? string.Empty);

        public static void SetUserEmail(ISession session, string? email)
            => session.SetString(SessionConstants.UserEmail, email ?? string.Empty);

        public static void SetUserPhone(ISession session, string? phone)
            => session.SetString(SessionConstants.UserPhone, phone ?? string.Empty);

        public static void SetInitials(ISession session, string? initials)
            => session.SetString(SessionConstants.Initials, initials ?? string.Empty);

        public static void SetBackgroundColorCode(ISession session, string? color)
            => session.SetString(SessionConstants.BackgroundColorCode, color ?? string.Empty);

        public static void SetColorCode(ISession session, string? color)
            => session.SetString(SessionConstants.ColorCode, color ?? string.Empty);
        #endregion

        #region Getters
        public static string? GetAccessToken(ISession session)
            => session.GetString(SessionConstants.AccessToken);

        public static string? GetRefreshToken(ISession session)
            => session.GetString(SessionConstants.RefreshToken);

        #endregion

        #region Permissions
        public static void SetPermissions(
         ISession session,
         UserPermisisonsViewModelList permissions)
        {
            var permissionCodes = permissions?.UserPermisisons?
                .Select(x => x.PermissionCode)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList() ?? new List<string>();

            session.SetString(
                SessionConstants.Permissions,
                JsonConvert.SerializeObject(permissionCodes));
        }

        public static HashSet<string> GetPermissions(ISession session)
        {
            var json = session.GetString(SessionConstants.Permissions);

            if (string.IsNullOrWhiteSpace(json))
                return new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            var permissions =
                JsonConvert.DeserializeObject<List<string>>(json)
                ?? new List<string>();

            return new HashSet<string>(
                permissions,
                StringComparer.OrdinalIgnoreCase);
        }

        public static bool HasPermission(
            ISession session,
            string permissionCode)
        {
            if (string.IsNullOrWhiteSpace(permissionCode))
                return false;

            return GetPermissions(session).Contains(permissionCode);
        }

        #endregion

        #region Clear
        public static void ClearSession(ISession session)
            => session.Clear();
        #endregion
    }
}