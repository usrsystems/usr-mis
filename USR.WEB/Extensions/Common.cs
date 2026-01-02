using System.Security.Claims;

namespace USR.Web.Extensions
{
    public static class ExtensionMethods
    {
        /// <summary>
        /// User ID
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public static string GetUserId(this ClaimsPrincipal user)
        {
            if (!user.Identity.IsAuthenticated)
                return null;

            ClaimsPrincipal currentUser = user;
            return currentUser.FindFirst(ClaimTypes.NameIdentifier).Value;
        }
        public static int? GetCountyMdaId(this ClaimsPrincipal user)
        {
            if (!user.Identity.IsAuthenticated)
                return null;

            ClaimsPrincipal currentUser = user;
            var countyMdaId = currentUser.FindFirst("CountyMdaId").Value;
            if (!string.IsNullOrEmpty(countyMdaId))
                return int.Parse(countyMdaId);
            return null;
        }
        public static string GetDisplayName(this ClaimsPrincipal user)
        {
            if (!user.Identity.IsAuthenticated)
                return null;

            ClaimsPrincipal currentUser = user;
            var displayName = currentUser.FindFirstValue("DisplayName");
            return displayName;
        }
    }

}