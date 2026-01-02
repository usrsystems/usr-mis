namespace USR.ViewModels.Grievances
{
    [LocalizedModel]
    public class BeneficiaryFilterViewModel : PagerFields
    {
        public int? Id { get; set; }
        [DisplayName("Batch No.")]
        public int? DataRequestId { get; set; }

        [DisplayName("SRN")] public string Srn { get; set; }
        [DisplayName("Applicant Name")] public string Name { get; set; }

        [DisplayName("First Name")] public string FirstName { get; set; }


        [DisplayName("Middle Name")] public string MiddleName { get; set; }

        [DisplayName("Last Name")] public string LastName { get; set; }

        [DisplayName("Fourth Name")] public string OtherNames { get; set; }


        [DisplayName("Phone No")] public string ApplicantTelephone { get; set; }


        [DisplayName("Phone Number")] public string PhoneNumber { get; set; }

        [DisplayName("Programme")]
        public int? ProgrammeId { get; set; }

        [DisplayName("Supervisor")] public int? SupervisorId { get; set; }
        public Enumerator Supervisor { get; set; }

        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }

        [DisplayName("Start Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? StartDate { get; set; }

        [DisplayName("End Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? EndDate { get; set; }

        public Household Household { get; set; }

        public RegistrationSummaryViewModel Summary { get; set; }

        public List<RegistrationSummaryViewModel> SummaryData { get; set; }
        public IPagedList<Household> Households { get; set; }
    }
}
