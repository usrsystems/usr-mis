using System.Collections.Generic;
using System.ComponentModel;
using DbLocalizationProvider.Abstractions;
using DbLocalizationProvider.Abstractions;
using USR.Business.Models;
using X.PagedList;

namespace USR.ViewModels.Account
{
    [LocalizedModel]

    public class ListUserViewModel: PagerFields
    {
        [Ignore]
        public ApplicationUser User { get; set; }
        [Ignore]
        public IPagedList<ApplicationUser> Users { get; set; }
        [Ignore]
        public IList<UserRoleViewModel> Roles { get; set; }
        [DisplayName("Name")] public string Name { get; set; }
        [DisplayName("User Group")] public string RoleName { get; set; }
        public int? StaffNo { get; set; }
        [DisplayName("Phone Number")]
        public int? PhoneNumber { get; set; }
        [DisplayName("Email")]
        public string Email { get; set; }
    }

    public class UserRoleViewModel
    {
        public string UserId { get; set; }
        public string Role { get; set; }
    }
}