namespace USR.ViewModels.ApiModels
{
    public class HouseholdVM
    {
        public int? Id { get; set; }
        public string Srn { get; set; }
        public int RegistrationPeriodId { get; set; }
        public  int RegistrationCentreId { get; set; }
        public int DistrictId { get; set; }
        public int IdentityTypeId { get; set; }
        public string IdentityNumber { get; set; }
        public string ApplicantFullName { get; set; }
        public int IsApplicantHeadId { get; set; }
        public string TelephoneNumber { get; set; }
        public string Address { get; set; }
        public string GpsLongitude { get; set; }
        public string GpsLatitude { get; set; }
        public int SurveyConsentedId { get; set; }
        public string SurveyLocation { get; set; }
        public string SurveyDate { get; set; }
        public bool IsActive { get; set; }
        public int? StatusId { get; set; }
        public int? RejectionReasonId { get; set; }
        public string OtherRejectionReason { get; set; }
    }
}
