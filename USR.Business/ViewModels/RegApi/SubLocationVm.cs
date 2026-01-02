using System;
using System.ComponentModel.DataAnnotations;
using USR.Business.Models;

namespace USR.ViewModels.RegApi
{
    public class SubLocationVm : RegionVm
    {
        public int LocationId { get; set; }
    }

    public class EnumeratorVm
    {

        public int Id { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public bool IsSupervisor { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public DateTime? LastActivityDate { get; set; }
        public int AccessFailedCount { get; set; } = 0;
        public bool IsActive { get; set; }
        public string Username { get; set; }
        public int ConstituencyId { get; set; }
        public string SecurityStamp { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Surname { get; set; }
        public string NationalIdNo { get; set; }
        public string MobileNo { get; set; }
        public DateTime? LoginDate { get; set; }
        public DateTime? ActivityDate { get; set; }
        public bool IsLocked { get; set; }
        public string DeactivatedBy { get; set; }
        public DateTime? DeactivatedOn { get; set; }
        public DateTime? PasswordChangeDate { get; set; }
        public bool LockoutEnabled { get; set; }
        public DateTime? LockoutEndDateUtc { get; set; }
        public string DeactivatedById { get; set; }
        public DateTime? PasswordChangedOn { get; set; }
        public DateTime? ApprovedOn { get; set; }
        public string ApprovedById { get; set; }
        public int? SupervisorId { get; set; }
        public string RoleName { get; set; }
        public string RoleId { get; set; }
        public int? RegistrationCentreId { get; set; }

    }


    public class ProgrammeVm : RegionVm
    {
        public int BeneficiaryTypeId { get; set; }
        public string Code { get; set; }
        public int PrimaryRecipientId { get; set; }
        public int? SecondaryRecipientId { get; set; }
        public bool SecondaryRecipientMandatory { get; set; }
        public bool IsActive { get; set; }

    }
    public class EnumeratorLocationVm
    {
        public int Id { get; set; }
        public int EnumeratorId { get; set; }
        public int LocationId { get; set; }
        public bool IsActive { get; set; }
    }

}