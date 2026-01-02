namespace USR.Business.Models
{
	public class BeneficiaryComplaint:CreateFields
    {
        public int Id { get; set; }
        public string HouseholdSrn { get; set; }
        public string ProgrammeCode { get; set; }
        public string BeneficiaryNo { get; set; }
        public string ComplaintNo { get; set; }
        public string ComplaintTypeCode { get; set; }
        public DateTime ComplaintDate { get; set; }
        public DateTime ResolutionDate { get; set; }
        public DateTime DateClosed { get; set; }
        public string ResolvedWithinSLA { get; set; }
    }
}

