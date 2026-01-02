namespace USR.Business.Views
{
    public class RegisteredThirdPartyEnumeratorHouseholdsView
    {
        public int Id { get; set; }
        public int HeaderId { get; set; }
        public int PartnerId { get; set; }
        public string PartnerName { get; set; }
        public int HouseholdId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string OtherNames { get; set; }
        [DisplayName("Applicant Name")]
        public string ApplicantFullName => $"{FirstName} {MiddleName} {LastName} {OtherNames}";
        [DisplayName("Srn")]
        public string Srn { get; set; }
        public string Address { get; set; }
        public string GpsLongitude { get; set; }
        public string GpsLatitude { get; set; }
        public string GpsAltitude { get; set; }
        public string StateCode { get; set; }
        public string State { get; set; }
        public string DistrictCode { get; set; }
        public string District { get; set; }
        public string RegionCode { get; set; }
        public string Region { get; set; }
        public string Community { get; set; }
        public string PhoneNumber { get; set; }
        /* public string MotherFirstName { get; set; }
         public string MotherMiddleName { get; set; }
         public string MotherLastName { get; set; }
         public string MotherOtherNames { get; set; }*/
        public double? WelfareScore { get; set; }
        public int DistrictId { get; set; }
        public int StateId { get; set; }
        public int CommunityId { get; set; }
        public int RegionId { get; set; }
        public string Status { get; set; }
        public string EnumeratorName { get; set; }
        public int EnumeratorId { get; set; }
    }

    public class EnumeratorHouseholdsView
    {

        public int PartnerId { get; set; }
        public string PartnerName { get; set; }
        public int HouseholdId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string OtherNames { get; set; }
        [DisplayName("Applicant Name")]
        public string ApplicantFullName => $"{FirstName} {MiddleName} {LastName} {OtherNames}";
        [DisplayName("Srn")]
        public string Srn { get; set; }
        public string Address { get; set; }
        public string GpsLongitude { get; set; }
        public string GpsLatitude { get; set; }
        public string GpsAltitude { get; set; }
        public string StateCode { get; set; }
        public string State { get; set; }
        public string DistrictCode { get; set; }
        public string District { get; set; }
        public string RegionCode { get; set; }
        public string Region { get; set; }
        public string Community { get; set; }
        public string PhoneNumber { get; set; }
        /* public string MotherFirstName { get; set; }
         public string MotherMiddleName { get; set; }
         public string MotherLastName { get; set; }
         public string MotherOtherNames { get; set; }*/
        public double? WelfareScore { get; set; }
        public int DistrictId { get; set; }
        public int StateId { get; set; }
        public int CommunityId { get; set; }
        public int RegionId { get; set; }
        public string Status { get; set; }
        public string EnumeratorName { get; set; }
        public int EnumeratorId { get; set; }
        public int? SupervisorId { get; set; }


    }

}