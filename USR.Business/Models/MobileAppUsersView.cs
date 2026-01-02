using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class MobileAppUsersView
    {
        public int Id { get; set; }
        public int EnumeratorId { get; set; }
        public int TeamId { get; set; }
        public int EnumerationAreaId { get; set; }
        public int RegistrationPlanId { get; set; }
        public int DistrictId { get; set; }
        public int StateId { get; set; }
        public int RegionId { get; set; }
        public int ProposedNoOfTeams { get; set; }
        public int EstimatedPopulation { get; set; }
        public int ClusterId { get; set; }
        public int StatusId { get; set; }
        public string StatusCode { get; set; }
        public string StatusDescription { get; set; }
        public string TeamName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string IdNumber { get; set; }
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? LastActivityDate { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public bool IsActive { get; set; }
        public DateTime? PasswordChangedOn { get; set; }
        public bool IsApproved { get; set; }
        public int? SupervisorId { get; set; }
        public string RoleId { get; set; }
        public int UserTypeId { get; set; }
        public int PartnerId { get; set; }
        public string RoleName { get; set; }
        public string EnumerationAreaName { get; set; }
        public string PasswordHash { get; set; }
    }
}
