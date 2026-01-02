using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.ViewModels.Enumerators;

namespace USR.ViewModels.Registration
{
    public class EnumerationTeamsListAdminVm : PagerReportField
    {
        [DisplayName("Team Name")]
        public string TeamName { get; set; }

        [DisplayName("Service Provider")]
        public int? PartnerId { get; set; }

        public SelfRegisterEnumeratorViewModel Enumerator { get; set; } 
        public IPagedList<EnumerationTeam> Teams { get; set; }
    }

    public class TeamViewModel:PagerReportField
    {
        
        [DisplayName("Id")]
        public int TeamId { get; set; }
        [DisplayName("Team Name")]
        public string TeamName { get; set; }
        [DisplayName("Supervisor")]
        public List<string> SupervisorNames { get; set; } = new List<string>();
        [DisplayName("Outreach Officer")]
        public List<string> OutreachOfficerNames { get; set; } = new List<string>();

        [DisplayName("Enumerators")]
        public List<string> EnumeratorNames { get; set; } = new List<string>();

        // Optional: Formatted display properties
        [DisplayName("Supervisors")]
        public string SupervisorNamesDisplay => string.Join(", ", SupervisorNames.Distinct());
        [DisplayName("Outreach Officers")]
        public string OutreachOfficerNamesDisplay => string.Join(", ", OutreachOfficerNames.Distinct());

        [DisplayName("Enumerators")]
        public string EnumeratorNamesDisplay => string.Join(", ", EnumeratorNames.Distinct());
        [DisplayName("Team Size")]
        public int TotalMembers => SupervisorNames.Count + EnumeratorNames.Count;
    }


    public class AllTeamViewModel : PagerReportField
    {
        [DisplayName("Service Provider")]
        public string PartnerName { get; set; }

        [DisplayName("Service Provider")]
        public int? PartnerId { get; set; }

        [DisplayName("Member Name")]
        public string MemberName { get; set; }

        [DisplayName("Id")]
        public int TeamId { get; set; }
        [DisplayName("Team Name")]
        public string TeamName { get; set; }
        [DisplayName("Supervisor")]
        public List<string> SupervisorNames { get; set; } = new List<string>();
        [DisplayName("Outreach Officer")]
        public List<string> OutreachOfficerNames { get; set; } = new List<string>();

        [DisplayName("Enumerators")]
        public List<string> EnumeratorNames { get; set; } = new List<string>();

        // Optional: Formatted display properties
        [DisplayName("Supervisors")]
        public string SupervisorNamesDisplay => string.Join(", ", SupervisorNames.Distinct());
        [DisplayName("Outreach Officers")]
        public string OutreachOfficerNamesDisplay => string.Join(", ", OutreachOfficerNames.Distinct());

        [DisplayName("Enumerators")]
        public string EnumeratorNamesDisplay => string.Join(", ", EnumeratorNames.Distinct());
        [DisplayName("Team Size")]
        public int TotalMembers => SupervisorNames.Count + EnumeratorNames.Count;

        public IPagedList<EnumerationTeamsView> EnumerationTeamsView { get; set; }

    }



    public class AllTeamAssignViewModel : PagerReportField
    {
        [DisplayName("Partner Name")]
        public string PartnerName { get; set; }

        [DisplayName("Id")]
        public int TeamId { get; set; }
        [DisplayName("Team Name")]
        public string TeamName { get; set; }

        [DisplayName("Team Name")]
        public string TeamType { get; set; }

        [DisplayName("Supervisor")]
        public List<string> SupervisorNames { get; set; } = new List<string>();
        [DisplayName("Outreach Officer")]
        public List<string> OutreachOfficerNames { get; set; } = new List<string>();

        [DisplayName("Enumerators")]
        public List<string> EnumeratorNames { get; set; } = new List<string>();

        // Optional: Formatted display properties
        [DisplayName("Supervisors")]
        public string SupervisorNamesDisplay => string.Join(", ", SupervisorNames.Distinct());
        [DisplayName("Outreach Officers")]
        public string OutreachOfficerNamesDisplay => string.Join(", ", OutreachOfficerNames.Distinct());

        [DisplayName("Enumerators")]
        public string EnumeratorNamesDisplay => string.Join(", ", EnumeratorNames.Distinct());
        [DisplayName("Team Size")]
        public int TotalMembers => SupervisorNames.Count + EnumeratorNames.Count;

        public EnumerationArea EnumerationArea { get; set; }
    }


    public class EnumerationTeamsListVm : PagerReportField
    {
        [DisplayName("Team Name")]
        public string TeamName { get; set; }

        public IPagedList<EnumerationTeam> Teams { get; set; }
    }
    public class EditEnumerationTeamViewModel
    {
        [Required, MinLength(2), MaxLength(35), DisplayName("Team Name")]
        public string TeamName { get; set; }
    }

    public class EditEnumerationTeamMembersViewModel
    {
        [Required, MinLength(2), MaxLength(35), DisplayName("Team Name")]
        public string TeamName { get; set; }

        [Required, DisplayName("Supervisor")]
        public string Supervisor { get; set; }

        [DisplayName("Outreach Officer")]
        public string OutreachOfficer { get; set; }

        [Required, DisplayName("Enumerator 1")]
        public string Enumerator1 { get; set; }
        [Required, DisplayName("Enumerator 2")]
        public string Enumerator2 { get; set; }
        [Required, DisplayName("Enumerator 3")]
        public string Enumerator3 { get; set; }
        [Required, DisplayName("Enumerator 4")]
        public string Enumerator4 { get; set; }
        [Required, DisplayName("Enumerator 5")]
        public string Enumerator5 { get; set; }
        [Required, DisplayName("Enumerator 6")]
        public string Enumerator6 { get; set; }
        [Required, DisplayName("Enumerator 7")]
        public string Enumerator7 { get; set; }
        [Required, DisplayName("Enumerator 8")]
        public string Enumerator8 { get; set; }
    }

    public class EnumerationTeamViewModel
    {
        public int Id { get; set; }

        [Required, MinLength(2), MaxLength(35), DisplayName("Team Name")]
        public string TeamName { get; set; }
    }
    public class CreateEnumerationTeamViewModel : EditEnumerationTeamViewModel {
        [Required, DisplayName("Service Provider")]
        public int PartnerId { get; set; }
    }

    public class CreateEnumerationTeamMembersViewModel : EditEnumerationTeamMembersViewModel
    {
        [Required, DisplayName("Service Provider")]
        public int PartnerId { get; set; }
    }


    public class AddEnumerationTeamAndMembersAndOutreachViewModel : PagerReportField
    {
        [Required, MinLength(2), MaxLength(35), DisplayName("Team Name")]
        public string TeamName { get; set; }

        [DisplayName("User Group")]
        public string RoleId { get; set; }
        [Display(Name = "Access Type")]
        public int? AccessTypeId { get; set; }

        [DisplayName("Username")]
        public string Username { get; set; }

        [DisplayName("Mobile Number"), StringLength(12), MaxLength(12), MinLength(12)]
        public string PhoneNumber { get; set; }

        [DisplayName("Full Name")]
        public string FullName => $"{FirstName} {MiddleName} {LastName}";

        [DisplayName("First Name")]
        public string FirstName { get; set; }

        [DisplayName("Middle Name")]
        public string MiddleName { get; set; }

        [DisplayName("Last Name")]
        public string LastName { get; set; }

        [DisplayName("Email")]
        public string Email { get; set; }

        [Display(Name = "Partner Name ")]
        public int? PartnerId { get; set; }

        [Display(Name = "Created On")]
        public DateTime CreatedOn { get; set; }

        [Display(Name = "Created By")]
        public string CreatedById { get; set; }

        [Display(Name = "Role Name")]
        public string RoleName { get; set; }

        [Display(Name = "Partner Name")]
        public string PartnerName { get; set; }


        [Display(Name = "Expiry Date")]
        public DateTime? ExpiryDate { get; set; }


        [Display(Name = "Last Activity Date")]
        public DateTime? LastActivityDate { get; set; }


        [Display(Name = "Sis Active")]
        public bool? IsActive { get; set; }
    }
   
    public class AddEnumerationTeamAndMembersandOutreachViewModel : PagerReportField
    {
        [Required, MinLength(2), MaxLength(35), DisplayName("Team Name")]
        public string TeamName { get; set; }

        [Required, DisplayName("Service Provider")]
        public int PartnerId { get; set; }

        [Required, MinLength(1), DisplayName("Selected Enumerators")]
        public List<int> SelectedRecordIds { get; set; }

        public IPagedList<EnumerationTeamUsersView> Enumerators { get; set; }

        public EnumerationTeam Team { get; set; }

        [DisplayName("Role")]
        public string RoleId { get; set; }

        public string Name { get; set; }

        public string Username { get; set; }

        [DisplayName("Phone Number")]
        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public ApplicationRole Role { get; set; }
    }

    public class AddEnumerationTeamAndMembersViewModel : PagerReportField
    {
        [Required, MinLength(2), MaxLength(35), DisplayName("Team Name")]
        public string TeamName { get; set; }

        [Required, DisplayName("Service Provider")]
        public int PartnerId { get; set; }

        [Required, MinLength(1), DisplayName("Selected Enumerators")]
        public List<int> SelectedRecordIds { get; set; }

        public IPagedList<Enumerator> Enumerators { get; set; }

        public EnumerationTeam Team { get; set; }

        [DisplayName("Role")]
        public string RoleId { get; set; }

        public string Name { get; set; }

        public string Username { get; set; }

        [DisplayName("Phone Number")]
        public string PhoneNumber { get; set; }

        public string Email { get; set; }
    }


    public class AddEnumerationTeamMembersViewModel : PagerReportField
    {
        [Required, MinLength(2), MaxLength(35), DisplayName("Team Name")]
        public string TeamName { get; set; }

        [Required, DisplayName("Service Provider")]
        public int PartnerId { get; set; }

        [Required, MinLength(1), DisplayName("Selected Enumerators")]
        public List<int> SelectedRecordIds { get; set; }

        public IPagedList<Enumerator> Enumerators { get; set; }

        public EnumerationTeam Team { get; set; }

        [DisplayName("Role")]
        public string RoleId { get; set; }

        public string Name { get; set; }

        public string Username { get; set; }

        [DisplayName("Phone Number")]
        public string PhoneNumber { get; set; }

        public string Email { get; set; }
    }



    public class AddEnumerationTeamMembersWithOutreachViewModel : PagerReportField
    {
        [Required, MinLength(2), MaxLength(35), DisplayName("Team Name")]
        public string TeamName { get; set; }

        [Required, DisplayName("Service Provider")]
        public int? PartnerId { get; set; }

        [Required, MinLength(1), DisplayName("Selected Enumerators/Supervisors")]
        public List<int> SelectedEnumeratorIds { get; set; }
        [Required, MinLength(1), DisplayName("Selected Outreach Officers")]
        public List<string> SelectedOutreachOfficerIds { get; set; }
        public List<UnassignedDCTUsersView> DCTUsers { get; set; }

        public IPagedList<EnumerationTeamUsersView> Enumerators { get; set; }

        public EnumerationTeam Team { get; set; }

        [DisplayName("Role")]
        public string RoleId { get; set; }

        public string Name { get; set; }

        public string Username { get; set; }

        [DisplayName("Phone Number")]
        public string PhoneNumber { get; set; }

        public string Email { get; set; }
    }


    public class RemoveEnumerationTeamMembersViewModel
    {
        [Required, MinLength(1), DisplayName("Selected Enumerators")]
        public List<int> SelectedRecordIds { get; set; }

        // Includes TeamMembers and TeamMember.Enumerator
        public EnumerationTeam Team { get; set; }

        // For team members status updates
        public bool? IsActive { get; set; }
    }

    public class PastEnumerationTeamMembersVm : PagerReportField
    {
        public IPagedList<EnumerationTeamMember> PastMembers { get; set; }

        public EnumerationTeam Team { get; set; }

        [DisplayName("Role")]
        public string RoleId { get; set; }

        public string Name { get; set; }

        public string Username { get; set; }

        [DisplayName("Phone Number")]
        public string PhoneNumber { get; set; }

        public string Email { get; set; }
        [DisplayName("Start Date")]
        public DateTime? StartDate { get; set; }

        [DisplayName("End Date")]
        public DateTime? EndDate { get; set; }
    }

    public class AssignOutreachOfficers : PagerFields
    {
        public string Name { get; set; }
        public string Username { get; set; }
        [DisplayName("ID Number")]
        public string IdNumber { get; set; }
        [DisplayName("Phone Number")]
        public string PhoneNumber { get; set; }

        [DisplayName("Selected Enumerators")]
        public List<string> SelectedRecordIds { get; set; } = new List<string>();
        public IPagedList<ApplicationUser> OutreachOfficers { get; set; }
        public EnumerationTeam EnumerationTeam { get; set; }
    }


    public class TeamRegisterEnumeratorViewModel
    {
        public int Id { get; set; }

        [Display(Name = "User Type")]
        [Required]
        public int UserTypeId { get; set; }


        [Display(Name = "First Name"), Required]
        public string FirstName { get; set; }
        [Display(Name = "Second Name"), Required]
        public string MiddleName { get; set; }
        [Display(Name = "Third Name"), Required]
        public string LastName { get; set; }
        [Display(Name = "Other Name"), Required]
        public string OtherName { get; set; }

        [Display(Name = "ID Number")]
        public string IdNumber { get; set; } = null;

        [Display(Name = "Mobile Number"), Required, StringLength(12), MaxLength(12), MinLength(12)]
        public string PhoneNumber { get; set; }


        [Display(Name = "Email"), Required]
        public string Email { get; set; }


        [DisplayName("Sex"), Required]
        public int? SexId { get; set; }

        [DisplayName("State"), NotMapped]
        public int? StateId { get; set; }
        [DisplayName("Region"), NotMapped]
        public int? RegionId { get; set; }
        [DisplayName("District")]
        public int? DistrictId { get; set; }

        [DisplayName("Service Provider")]
        public int? PartnerId { get; set; }

        [Required, DisplayName("Date Of Birth")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime DateOfBirth { get; set; }

        // @TODO Remove this
        [DisplayName("Attach Qualification Document"), NotMapped]
        public string Document { get; set; }

        // @TODO Remove this
        [DisplayName("Attach Qualification Document"), NotMapped]
        [DataType(DataType.Upload)]
        [FileExtensions(Extensions = "pdf", ErrorMessage = "Only PDF files are allowed.")]
        public IFormFile? File { get; set; }

        [NotMapped]
        public string FullName => $"{FirstName} {MiddleName} {LastName} {OtherName}";


    }
}
