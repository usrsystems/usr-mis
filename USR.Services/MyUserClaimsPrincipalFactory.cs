using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace USR.Services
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

            var role = await _context.Roles.FirstOrDefaultAsync(x => x.Id == user.RoleId);
            var userProfiles = "";
            int? userRoleLevelId = null;
            if (role != null)
            {
                var userprofiles = await _context.RoleProfiles.Where(p => p.RoleId == role.Id)
                    .Select(p => (p.SystemTask.Parent != null ? p.SystemTask.Parent.Name : "") + ":" + p.SystemTask.Name).ToListAsync();

                userProfiles = string.Join("|", userprofiles.Select(t => t.ToUpper()));
            }

            var partnerUser = await _context.PartnerUsers
                .Include(x => x.Partner.PartnerType)
                .FirstOrDefaultAsync(p => p.UserId == user.Id);


            var accesslevel = await _context.SystemCodeDetailView.Where(x => x.ParentCode == "AccessLevels" && x.Id == user.AccessLevelId).FirstOrDefaultAsync();
            var userRole = await _context.Roles.Where(i => i.Id == user.RoleId).FirstOrDefaultAsync();

            identity.AddClaim(new Claim("UserProfile", userProfiles));
            identity.AddClaim(new Claim("DisplayName", user.DisplayName));
            identity.AddClaim(new Claim("RegistrationPointId", user.RegistrationPointId.ToString()));
            identity.AddClaim(new Claim("StateId", user.UserStateId.ToString()));
            identity.AddClaim(new Claim("RegionId", user.UserRegionId.ToString()));
            identity.AddClaim(new Claim("DistrictId", user.DistrictId.ToString()));
            identity.AddClaim(new Claim("RoleName", userRole.Name));
            identity.AddClaim(new Claim("RoleCode", userRole.Code));
            if (accesslevel != null)
            {
                identity.AddClaim(new Claim("AccessLevelId", accesslevel.Code ?? string.Empty));
            }

            if (partnerUser != null)
            {
                identity.AddClaim(new Claim("PartnerId", partnerUser.PartnerId.ToString()));
                identity.AddClaim(new Claim("PartnerAdmin", partnerUser.IsAdmin.ToString()));
                identity.AddClaim(new Claim("PartnerUserActive", partnerUser.IsActive.ToString()));
                identity.AddClaim(new Claim("PartnerType", partnerUser.Partner.PartnerType.Code));
                identity.AddClaim(new Claim("PartnerAccessLevelId", userRoleLevelId.ToString()));
            }
            return identity;
        }

        
    }


}