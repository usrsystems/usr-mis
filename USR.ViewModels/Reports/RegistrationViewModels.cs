using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using USR.Business.Migrations;
using USR.Business.Models;
using X.PagedList;

namespace  USR.ViewModels.Reports
{
    public class RegistrationViewModel
    {
        public int Id { get; set; }

        [DisplayName("Centre Code")] public string Code { get; set; }
        [DisplayName("Centre Name")] public string Name { get; set; }
        [DisplayName("Supervisor")] public int? SupervisorId { get; set; }
        public Enumerator Supervisor { get; set; }
        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }
        public RegistrationCentre Centre { get; set; }
        public IPagedList<RegistrationCentre> Centres { get; set; }
        public int[] Ids { get; set; }
        public int[] Targets { get; set; }

      // public WebReport WebReport { get; set; }
    }

    [LocalizedModel]
    public class RegistrationSummaryViewModel
    {
        [DisplayName("No. of Records")]
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int Count { get; set; }
        public string District { get; set; }
        public string Region { get; set; }
        public string State { get; set; }
        public string Total { get; set; }
    }
    [LocalizedModel]
    public class EnrolmentViewModel : PagerReportField
    {
        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("States")] public List<int> StateIds { get; set; }
        [DisplayName("Programme")] public int? ProgrammeId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("Regions")] public List<int> RegionIds { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }
        [DisplayName("Districts")] public List<int> DistrictIds { get; set; }
        [DisplayName("Registration Point")] public int? RegistrationCentreId { get; set; }
        [DisplayName(" Enumerator")] public int? EnumeratorId { get; set; }
        [DisplayName("Status")] public int? StatusId { get; set; }
        [DisplayName("Programmes")] public List<int> ProgrammeIds { get; set; }
        public Household Household { get; set; }
        public HouseholdEnrolment EnrolmentHousehold { get; set; }
        public RegistrationSummaryViewModel Summary { get; set; }
        public List<RegistrationSummaryViewModel> SummaryData { get; set; }
        public IPagedList<HouseholdEnrolment> EnrolmentsHouseholds { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int? Total => SummaryData?.Sum(i => i.Count);

    }

}