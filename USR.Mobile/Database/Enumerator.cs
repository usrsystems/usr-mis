using SQLite;

namespace USR.Mobile.Database
{
    public class Memory
    {
        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }

        public string MediaPath { get; set; }
        public string CreatedOn { get; set; } = $"{DateTime.Now:O}";
        public string CreatedBy { get; set; }
        public string Notes { get; set; }
    }

    public class Enumerator
    {
        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }
        public int EnumeratorId { get; set; }
        public string EnumerationAreaName { get; set; }
        public string SupervisorUserName { get; set; }
        public int TeamId { get; set; }
        public int EnumerationAreaId { get; set; }
        public int RegistrationPlanId { get; set; }
        public int DistrictId { get; set; }
        public int StateId { get; set; }
        public int RegionId { get; set; }
        public int ProposedNoOfTeams { get; set; }
        public int EstimatedPopulation { get; set; }
        public int CommunityId { get; set; }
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
        public string PasswordHash { get; set; }    
        public bool IsSupervisor { get; set; }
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
        [Ignore]
        public string FullName => $"{FirstName} {MiddleName} {LastName}";
        public int AccessFailedCount { get; set; } = 0;

        public DateTime? DeactivatedOn { get; set; }

        [Ignore]
        public Enumerator Supervisor { get; set; }
        public bool IsLoggedIn { get; set; }

        public bool IsEnumerator { get; set; }
        public int TotalHouseholds { get; set; } = 0;

        public DateTime AppLoginDate { get; set; }

        public DateTime? LastDataSyncDate { get; set; }
    }


    public class MissingEnumeratorFingerPrint
    {
        [PrimaryKey, AutoIncrement, Unique]
        public int Id { get; set; }
        public string? FingerType { get; set; }
        public string? FingerTypeName => $"{FingerType?.Replace("_", " ")}";
        public int? ReasonId { get; set; }
    }


    public class EnumeratorFingerPrint
    {
        [PrimaryKey, AutoIncrement, Unique]
        public int Id { get; set; }
        public int EnumeratorId { get; set; }
        public string? Bmp { get; set; }
        public string? Iso { get; set; }
        public string? Wsq { get; set; }
        public string? FingerType { get; set; }
        public int FingerTypeId { get; set; }
    }
    public class EnumeratorFingerPrintVm
    {
        public int Id { get; set; }
        public int EnumeratorId { get; set; }
        public byte[]? Bmp { get; set; }
        public byte[]? Iso { get; set; }
        public byte[]? Wsq { get; set; }
        public int FingerTypeId { get; set; }

    }
}