using Microsoft.AspNetCore.Http;

namespace USR.ViewModels;

public class SelfRegistrationListModel : PagerFields
{

    public IPagedList<SelfRegisteredPartner> SelfRegisteredPartners { get; set; }

    public SelfRegisteredPartner SelfRegisteredPartner { get; set; }
    public IPagedList<SelfRegisteredEnumerator> SelfRegisteredEnumerators { get; set; }

    public SelfRegisteredEnumerator SelfRegisteredEnumerator { get; set; }

    [DisplayName("Partner")]
    public int? PartnerId { get; set; }
    [DisplayName("State")]
    public int? StateId { get; set; }
    [DisplayName("Region")]
    public int? RegionId { get; set; }
    [DisplayName("District")]
    public int? DistrictId { get; set; }
    [DisplayName("Community")]
    public int? CommunityId { get; set; }

    [DisplayName("User Type")]
    public int? UserTypeId { get; set; }

    [DisplayName("Supervisor Name")]
    public int? SupervisorId { get; set; }

    [DisplayName("Partner Type")]
    public int? PartnerTypeId { get; set; }



    [DisplayName("Email")]
    public string Email { get; set; }
    [DisplayName("Applicant Name")]
    public string Name { get; set; }
    [DisplayName("Phone Number")]
    public string PhoneNumber { get; set; }

    [DisplayName("National ID Number")]
    public string IdNumber { get; set; }

    [DisplayName("Approval notes")]
    public string Notes { get; set; }

    public int? Id { get; set; }


    [DisplayName("Status")]
    public int? StatusId { get; set; }


    [DisplayName("Registration Centre")]
    public int? RegistrationCentreId { get; set; }


    [DisplayName("Start Date")]
    public DateTime? StartDate { get; set; }
    [DisplayName("End Date")]
    public DateTime? EndDate { get; set; }

    [DisplayName("Account Expiry Date")]
    public DateTime? ExpiryDate { get; set; }


    [DisplayName("Document Type")]
    public int? DocumentTypeId { get; set; }

    [DisplayName("Upload Supporting Document")]
    public string Document { get; set; }
}