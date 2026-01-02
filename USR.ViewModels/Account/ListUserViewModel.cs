namespace USR.ViewModels.Account
{

    public class ListUserViewModel : PagerFields
    {
        public ApplicationUser User { get; set; }

        public IPagedList<ApplicationUser> Users { get; set; }

        public IPagedList<PartnerUser> PartnerUsers { get; set; }
        public IList<UserRoleViewModel> Roles { get; set; }

        [DisplayName("Name")] public string Name { get; set; }
        [DisplayName("User Group")] public string RoleCode { get; set; }
        public int? StaffNo { get; set; }
        [DisplayName("Phone Number")]
        public int? PhoneNumber { get; set; }
        [DisplayName("Email")]
        public string Email { get; set; }
        [DisplayName("Partner Name")]
        public string PartnerName { get; set; }
        public string[] CanManageRoles { get; set; } = Array.Empty<string>();
    }

    public class UserRoleViewModel
    {
        public string UserId { get; set; }
        public string Role { get; set; }
    }

    public class PartnerUserViewModel
    {
        public ApplicationUser User { get; set; }
        public PartnerUser PartnerUser { get; set; }

    }



}