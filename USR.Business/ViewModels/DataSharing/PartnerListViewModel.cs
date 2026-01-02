using DbLocalizationProvider.Abstractions;

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

using USR.Business.Models;

using X.PagedList;

namespace USR.ViewModels.DataSharing
{
	[LocalizedModel]
	public class PartnerListViewModel : PagerFields
	{
		[DisplayName("Partner Name")]
		public string PartnerName { get; set; }

		[DisplayName("Partner Type")]
		public int? PartnerTypeId { get; set; }

		[DisplayName("Registration Reason")]
		public int? RegistrationReasonId { get; set; }

		[DisplayName("State"), Required]
		public int StateId { get; set; }

		[DisplayName("Region"), Required]
		public int RegionId { get; set; }

		[DisplayName("District"), Required]
		public int DistrictId { get; set; }

		[DisplayName("District")]
		public string DistrictName { get; set; }

		[DisplayName("Contact Person Name")]
		public string ContactPersonName { get; set; }

        [DisplayName("Contact Person Designation")]
        public string ContactPersonDesignation { get; set; }

        [DisplayName("Status")]
		public int? StatusId { get; set; }

		public Partner Partner { get; set; }
		public IPagedList<Partner> Partners { get; set; }
	}
}
