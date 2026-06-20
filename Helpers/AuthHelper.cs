using System.Security.Claims;

namespace Bookify.Helpers
{
    public static class AuthHelper
    {
        // =====================================================
        // GET LOGGED IN USER/BUSINESS ID
        // =====================================================
        public static int GetUserId(ClaimsPrincipal user)
        {
            var claim = user.FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null)
                throw new InvalidOperationException(
                    "User is not authenticated.");

            return int.Parse(claim.Value);
        }

        // =====================================================
        // TRY GET USER ID (no exception — returns 0 if fails)
        // =====================================================
        public static int TryGetUserId(ClaimsPrincipal user)
        {
            var claim = user.FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null) return 0;

            return int.TryParse(claim.Value, out int id) ? id : 0;
        }

        // =====================================================
        // GET ROLE
        // =====================================================
        public static string? GetRole(ClaimsPrincipal user)
        {
            return user.FindFirst(ClaimTypes.Role)?.Value;
        }

        // =====================================================
        // GET DISPLAY NAME
        // =====================================================
        public static string GetDisplayName(ClaimsPrincipal user)
        {
            return user.FindFirst(ClaimTypes.Name)?.Value ?? "User";
        }

        // =====================================================
        // ROLE CHECKS
        // =====================================================
        public static bool IsCustomer(ClaimsPrincipal user)
        {
            return user.IsInRole("Customer");
        }

        public static bool IsBusiness(ClaimsPrincipal user)
        {
            return user.IsInRole("Business");
        }

        public static bool IsAuthenticated(ClaimsPrincipal user)
        {
            return user.Identity?.IsAuthenticated == true;
        }
    }
}