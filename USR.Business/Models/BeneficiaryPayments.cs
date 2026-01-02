namespace USR.Business.Models
{
	public class BeneficiaryPayments:CreateFields
	{
        public int Id { get; set; }
        public string HouseholdSrn { get; set; }
        public string ProgrammeCode { get; set; }
        public string BeneficiaryNo { get; set; }
        public DateTime PayrollDate { get; set; }
        public decimal PayrollAmount { get; set; }
        public DateTime PaymentCreditDate { get; set; }
        public decimal PaymentCharges { get; set; }
        public string FundingSource { get; set; }
        public string PaymentStatusId { get; set; }
    }
    public class BeneficiaryPaymentsView 
    {
        public string Srn { get; set; }
        public int EnrolmentId { get; set; }
        public int HouseholdId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string FourthName { get; set; }
        public string BeneficiaryNo { get; set; }
        public string BenePhoneNumber { get; set; }
        public DateTime? EnrolmentDate { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public string ProgrammeCode { get; set; }
        public string ProgrammeName { get; set; }
        public string PartnerName { get; set; }
        public decimal? Amount { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string BenefitType { get; set; }
    }

    public class BeneficiaryAnalysisView
    {
        public string ProgrammeName { get; set; }
        public string State { get; set; }
        public string Region { get; set; }
        public string District { get; set; }
        public int TotalBeneficiaries { get; set; }
        public int TotalDataRequests { get; set; }
    }
}

