using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using DbLocalizationProvider.Abstractions;
using USR.Business.Models;
using X.PagedList;

namespace USR.ViewModels.Enumerators
{
    [LocalizedModel]
    public class EnumeratorsListViewModel
    {
        [DisplayName("User Group")]
        public string RoleId { get; set; }
        [Display(Name = "Access Type")]
        public int? AccessTypeId { get; set; }

        [DisplayName("Username")]
        public string Username { get; set; }
        [DisplayName("Mobile Number"), StringLength(12), MaxLength(12),MinLength(12)]
        public string PhoneNumber { get; set; }
        [DisplayName("Name")]
        public string Name { get; set; }
        [DisplayName("Email")]
        public string Email { get; set; }
        public Enumerator Enumerator { get; set; }
        public IPagedList<Enumerator> Enumerators { get; set; }
        public int? PageSize { get; set; }
        public int? Page { get; set; }

    }
}