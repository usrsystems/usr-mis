namespace USR.Business.Models
{
    [LocalizedModel]
    public class VerificationVisit:CreateFields
    {
        public int Id { get; set; }
        [DisplayName("Registration Plan")]
        public int? RegistrationPeriodId { get; set; }
        public RegistrationPlan RegistrationPeriod { get; set; }
        [DisplayName("Households Generated")]
        public int? Households { get; set; }

        [DisplayName("Households Captured")]
        public int? Captured { get; set; }

        [DisplayName("District")]
        public int? DistrictId { get; set; }
        public District District { get; set; }

        [DisplayName("Region")]
        public int? RegionId { get; set; }
        public Region Region { get; set; }

        [DisplayName("State")]
        public int? StateId { get; set; }
        public State State { get; set; }
        [DisplayName("Notes")]
        public string Notes { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
        [DisplayName("Verification Type")]
        public int VerificationTypeId { get; set; }
        public SystemCodeDetail VerificationType { get; set; }
    }
    public class VerificationVisitHousehold
    {
        public int Id { get; set; }

        public int VerificationVisitId { get; set; }
        public VerificationVisit VerificationVisit { get; set; }

        public int HouseholdId { get; set; }
        public Household Household { get; set; }

        // Updated on the API
        public int? VerifiedHouseholdId { get; set; }
        public Household VerifiedHousehold { get; set; }

        //Pending
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }

        // Updated on the API
        [DisplayName("Enumerator")]
        public int? EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }
    }

}