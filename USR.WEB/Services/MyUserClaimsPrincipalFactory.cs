using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using USR.Business;
using USR.Business.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace USR.Web.Services
{
    public class MyUserClaimsPrincipalFactory : UserClaimsPrincipalFactory<ApplicationUser, ApplicationRole>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public MyUserClaimsPrincipalFactory(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            ApplicationDbContext context,
            IOptions<IdentityOptions> optionsAccessor)
            : base(userManager, roleManager, optionsAccessor)
        {
            _userManager = userManager;
            _context = context;
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);

            var userRoles = await _userManager.GetRolesAsync(user);
            var role = userRoles.FirstOrDefault();
            var userProfiles = "";
            if (role != null)
            {
                var userRoleId = _context.Roles.Single(i => i.Name == role).Id;
                var userprofiles = _context.RoleProfiles.Where(p => p.RoleId == userRoleId)
                    .Select(p => p.SystemTask.Parent.Name + ":" + p.SystemTask.Name).ToList();

                foreach (var task in userprofiles)
                {
                    userProfiles += $"|{task?.ToUpper()}";
                }
            }

            identity.AddClaim(new Claim("UserProfile", userProfiles));
            identity.AddClaim(new Claim("DisplayName", user.DisplayName));
            identity.AddClaim(new Claim("AccessLevelId", user.AccessLevelId.ToString()));
            identity.AddClaim(new Claim("RegistrationPointId", user.RegistrationPointId.ToString()));
            identity.AddClaim(new Claim("StateId", user.UserStateId.ToString()));
            identity.AddClaim(new Claim("RegionId", user.UserRegionId.ToString()));
            identity.AddClaim(new Claim("DistrictId", user.DistrictId.ToString()));

            return identity;
        }
    }
}