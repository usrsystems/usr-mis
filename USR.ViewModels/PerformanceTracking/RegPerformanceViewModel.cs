using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Business.Models;
using USR.Business.Views;
using USR.ViewModels.Registration;
using X.PagedList;

namespace USR.ViewModels.PerformanceTracking
{
    public class RegPerformanceViewModel : PagerFields
    {
        public int Id { get; set; }

        [DisplayName("Applicant Name")] 
        public string Name { get; set; }

        [DisplayName("Supervisor")] 
        public int? SupervisorId { get; set; }

        public Enumerator Supervisor { get; set; }

        [DisplayName("Partner Name")]
        public int? PartnerId { get; set; }

        public Partner Partner { get; set; }

        [DisplayName("State")] 
        public int? StateId { get; set; }

        [DisplayName("Region")] 
        public int? RegionId { get; set; }

        [DisplayName("District")] 
        public int? DistrictId { get; set; }

        [DisplayName("Registration Point")] 
        public int? RegistrationCentreId { get; set; }

        [DisplayName("Enumerator")] 
        public int? EnumeratorId { get; set; }

        [DisplayName("Type")]
        public string TypeId { get; set; }

        [DisplayName("Total")]
        public long? Total { get; set; }

        [DisplayName("Start Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? StartDate { get; set; }

        [DisplayName("End Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? EndDate { get; set; }


        [DisplayName("Report Type")]
        public int ReportTypeId { get; set; } = 1;
        

        [DisplayName("Report Group Type")]
        public int ReportGroupTypeId { get; set; } = 1;

        [DisplayName("Community")]
        public int? CommunityId { get; set; }

        [DisplayName("Registration Plan")]
        public int? RegistrationPeriodId { get; set; }


        [DisplayName("Enumeration Area")]
        public int? EnumerationAreaId { get; set; }

        [DisplayName("Registration Plan")]
        public int? RegistrationPlanId { get; set; }

        public HouseholdsByState HouseholdsByState { get; set; }

        public IPagedList<HouseholdsByState> HouseholdsByStates { get; set; }

        public List<HouseholdsByState> HouseholdsByStatesList { get; set; }

        public HouseholdsByRegion HouseholdsByRegion { get; set; }

        public IPagedList<HouseholdsByRegion> HouseholdsByRegions { get; set; }

        public List<HouseholdsByRegion> HouseholdsByRegionsList { get; set; }

        public HouseholdsByDistrict HouseholdsByDistrict { get; set; }

        public IPagedList<HouseholdsByDistrict> HouseholdsByDistricts { get; set; }

        public List<HouseholdsByDistrict> HouseholdsByDistrictsList { get; set; }

        public HouseholdsByCommunity HouseholdsByCommunity { get; set; }

        public IPagedList<HouseholdsByCommunity> HouseholdsByCommunitys { get; set; }

        public List<HouseholdsByCommunity> HouseholdsByCommunitysList { get; set; }

        public IPagedList<dynamic> HouseholdsProductivity { get; set; }

        public SummaryEnumeratorPerformanceViewModel EnumeratorPerformanceStat{ get; set; }

        public IPagedList<SummaryEnumeratorPerformanceViewModel> EnumeratorPerformanceStats { get; set; }

        public List<SummaryEnumeratorPerformanceViewModel> EnumeratorPerformanceStatsList { get; set; }

        public SummarySupervisorPerformanceViewModel SupervisorPerformanceStat { get; set; }

        public IPagedList<SummarySupervisorPerformanceViewModel> SupervisorPerformanceStats { get; set; }

        public List<SummarySupervisorPerformanceViewModel> SupervisorPerformanceStatsList { get; set; }

        public DetailEnumeratorPerformanceViewModel DetailEnumeratorPerformanceStat { get; set; }

        public IPagedList<DetailEnumeratorPerformanceViewModel> DetailEnumeratorPerformanceStats { get; set; }

        public List<DetailEnumeratorPerformanceViewModel> DetailEnumeratorPerformanceStatsList { get; set; }

        public DetailSupervisorPerformanceViewModel DetailSupervisorPerformanceStat { get; set; }

        public IPagedList<DetailSupervisorPerformanceViewModel> DetailSupervisorPerformanceStats { get; set; }

        public List<DetailSupervisorPerformanceViewModel> DetailSupervisorPerformanceStatsList { get; set; }

        public EnumeratorProductivityViewModel EnumeratorProductivity { get; set; }
        public IPagedList<EnumeratorProductivityViewModel> EnumeratorProductivityStat { get; set; }

        public List<EnumeratorProductivityViewModel> EnumeratorProductivityStatsList { get; set; }

        public List<SystemSetting> HouseholdsProductivityGauges { get; set; }

    }
}
