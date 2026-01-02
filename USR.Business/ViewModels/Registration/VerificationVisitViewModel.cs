using System.ComponentModel;
using DbLocalizationProvider.Abstractions;
using USR.Business.Models;
using X.PagedList;

namespace USR.ViewModels.Registration
{
    [LocalizedModel]
    public class VerificationVisitViewModel : PagerFields
    {
        public int Id { get; set; }

        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public VerificationVisit Visit { get; set; }
        public IPagedList<VerificationVisit> Visits { get; set; }

    }
    [LocalizedModel]
    public class SampleDetailsViewModel : PagerFields
    {
        public int? Id { get; set; }

        [DisplayName("Applicant Name")] public string Name { get; set; }
        [DisplayName("Supervisor")] public int? SupervisorId { get; set; }
        public Enumerator Supervisor { get; set; }
        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }
        [DisplayName("Registration Point")] public int? RegistrationCentreId { get; set; }
        [DisplayName(" Enumerator")] public int? EnumeratorId { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public VerificationVisitHousehold Sample { get; set; }
        public IPagedList<VerificationVisitHousehold> Samples { get; set; }

    }

}