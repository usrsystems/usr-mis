using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using USR.Business.Models;

namespace USR.ViewModels.Account
{
    using X.PagedList;

    [LocalizedModel]
    public class UserGroupViewModel : PagerFields
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        [DisplayName("Date Created")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime CreatedOn { get; set; }

        [DisplayName("Created By")]
        public string CreatedBy { get; set; }

        [DisplayName("Date Modified")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime? ModifiedOn { get; set; }

        [DisplayName("Modified By")]
        public string ModifiedBy { get; set; }

        [DisplayName("Access Level")]
        public string AccessLevel { get; set; }


        [DisplayName("Date Reviewed")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime ReviewedOn { get; set; }

        [DisplayName("Reviewed By")]
        public string ReviewedBy { get; set; }

        [DisplayName("Review In (Days)")]
        public int? RemainingDays { get; set; }

        [DisplayName("Role Name")]
        public string Role { get; set; }
        public IPagedList<UserGroupView> UserRoles { get; set; }
    }
}