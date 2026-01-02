using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using USR.Business.Models;
using  USR.ViewModels.Reports;
using USR.Business.Views;
using X.PagedList;

namespace  USR.ViewModels.Registration
{
    public class HouseholdsListViewModel : PagerReportField
    {
        public int Id { get; set; }
        public string Action { get; set; }

        public List<int> SelectedRecordIds { get; set; }
        [DisplayName("SRN")] public string Srn { get; set; }

        [DisplayName("Unique ID Number")] public string UniqueIDNumber { get; set; }
        [DisplayName("Applicant Name")] public string Name { get; set; }
        [DisplayName("Phone Number")] public string PhoneNumber { get; set; }
        [DisplayName("Supervisor")] public int? SupervisorId { get; set; }
        public Enumerator Supervisor { get; set; }
        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("States")] public List<int> StateIds { get; set; } = new List<int>();
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("Regions")] public List<int> RegionIds { get; set; } = new List<int>();
        [DisplayName("District")] public int? DistrictId { get; set; }
        [DisplayName("Districts")] public List<int> DistrictIds { get; set; } = new List<int>();
        [DisplayName("Communities")] public List<int> CommunityIds { get; set; } = new List<int>();
        [DisplayName("Registration Plan")] public int? RegistrationPlanId { get; set; }
        [DisplayName("Registration Plans")] public List<int> RegistrationPlanIds { get; set; } = new List<int>();
        [DisplayName("Enumeration Areas")] public List<int> EnumerationAreaIds { get; set; } = new List<int>();
        [DisplayName("Chart Type")] public int? ChartTypeId { get; set; }
        [DisplayName("Community Type")] public int? ModelTypeId { get; set; }
        [DisplayName("Order")] public int? OrderId { get; set; }
        public string OrderBy { get; set; }
        [DisplayName(" Enumerator")] 
        public int? EnumeratorId { get; set; }

        [DisplayName("Status")]
        public int? StatusId { get; set; }


        [DisplayName("No Of Members")]
        public string NoOfMembers { get; set; }

        [DisplayName("Parner Name")]
        public int? PartnerId { get; set; }

        [DisplayName("Start Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? StartDate { get; set; }

        [DisplayName("End Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? EndDate { get; set; }
        public Household Household { get; set; }
        public RegistrationSummaryViewModel Summary { get; set; }
        public List<RegistrationSummaryViewModel> SummaryData { get; set; }

        public List<Household> HouseholdsList { get; set; }
        public IPagedList<Household> Households { get; set; }
        public IPagedList<UsrHousehold> UsrHouseholds { get; set; }
        public List<UsrHousehold> UsrHouseholdsList { get; set; }

        public IPagedList<DataRequestSharedHouseholdsView> DataRequestSharedHouseholds { get; set; }

        public List<DataRequestSharedHouseholdsView> DataRequestSharedHouseholdsList { get; set; }

        public IPagedList<HouseholdsPendingSharingView> HouseholdsPendingSharing { get; set; }

        public List<HouseholdsPendingSharingView> HouseholdsPendingSharingList { get; set; }

        public IPagedList<SharedHouseholdsPendingFeedBackView> SharedHouseholdsPendingFeedBack { get; set; }

        public List<SharedHouseholdsPendingFeedBackView> SharedHouseholdsPendingFeedBackList { get; set; }

        public IPagedList<SharedHouseholdsWithFeedBackView> SharedHouseholdsWithFeedBack { get; set; }

        public List<SharedHouseholdsWithFeedBackView> SharedHouseholdsWithFeedBackList { get; set; }

        [DisplayName("Welfare Score")]
        [DisplayFormat(DataFormatString = "{0:##0.##}")]
        public double? WelfareScore { get; set; }
        public IPagedList<HouseholdUpdate> HouseholdUpdates { get; set; }
        [DisplayName("Data Type")]
        public int DataTypeId { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int? Total => SummaryData?.Sum(i => i.Count);

        //hidden field
        public string ValidateSearch { get; set; }

        [DisplayName("Household Type")]
        public int TypeId { get; set; }

        [DisplayName("Community")]
        public int? CommunityId { get; set; }


        [DisplayName("Has Pregnant Women")]
        public int? PregnantId { get; set; }

        [DisplayName("Has Lactating Women")]
        public int? LactatingId { get; set; }


        [DisplayName("Has Both Pregant and Lactating Women")]
        public int? PrengantLactatingId { get; set; }


        [DisplayName("Percentile")]
        public float? Percentile { get; set; }

        [DisplayName("End Age in Years")]
        public int? EndAgeInYears { get; set; }

        [DisplayName("End Age in Months")]
        public int? EndAgeInMonths { get; set; }

        [DisplayName("Age in Years")]
        public int? AgeInYears { get; set; }

        [DisplayName("Current Age in Years")]
        public int? CurrentAgeYears { get; set; }

        [DisplayName("Age in Months")]
        public int? AgeInMonths { get; set; }

        [DisplayName("Current Age in Months")]
        public int? CurrentAgeMonths { get; set; }

        [DisplayName("Gender")]
        public int? GenderId { get; set; }


        [DisplayName("Age in Years Expression")]
        public string AgeInyearsExpressionId { get; set; }


        [DisplayName("Current Age in Years Expression")]
        public string CurrentAgeInyearsExpressionId { get; set; }

        [DisplayName("Age in Years Expression")]
        public string AgeInMonthssExpressionId { get; set; }


        [DisplayName("Current Age in Years Expression")]
        public string CurrentAgeInMonthsExpressionId { get; set; }

        [DisplayName("Report Category")]
        public string ReportCategory { get; set; }

        [DisplayName("Displacement Status")]
        public string DisplacementStatus { get; set; }
        [DisplayName("Has Persons With Disabilities")]
        public string HasPWDsId { get; set; }
    }


    public class ThirdPartyHouseholdDetailViewModel
    {
        public int Id { get; set; }
        public ThirdPartyHousehold Household { get; set; }
        public ThirdPartyHouseholdMember Member { get; set; }
        public List<ThirdPartyHouseholdMember> Members { get; set; }
        public ThirdPartyHouseholdCharacteristic HouseholdCharacteristic { get; set; }
        public ThirdPartyHouseholdIncome HouseholdIncome { get; set; }
        [DisplayName("What are the sources of income of this household?")]
        public List<ThirdPartyHouseholdIncome> Incomes { get; set; }
        public List<ThirdPartyHouseholdAsset> Assets { get; set; }
        public ThirdPartyHouseholdService Service { get; set; }


        [DisplayName("FingerPrints")]
        public int? FingerPrints { get; set; }

        [DisplayName("Status")]
        public int? StatusId { get; set; }

        [DisplayName("Reason")]
        public int? RejectionReasonId { get; set; }
        [DisplayName("Specify the reason")]
        public string OtherRejectionReason { get; set; }
        [DisplayName("Notes")]
        public string Notes { get; set; }
        [DisplayName("Consent Statement")]
        public string Section0 { get; set; }

        [DisplayName("Section 1: Applicant Data")]
        public string Section1 { get; set; }
        [DisplayName("Section 2a: Household roster ")]
        public string Section2 { get; set; }

        [DisplayName("Section 2b: Household member data")]
        public string Section2b { get; set; }

        [DisplayName("Section 3: Education")]
        public string Section3 { get; set; }
        [DisplayName("Section 4: Health, Nutrition and Disability")]
        public string Section4 { get; set; }
        [DisplayName("Section 5: Employment")]
        public string Section5 { get; set; }

        [DisplayName("Section 6a: Displacement")]
        public string Section6 { get; set; }

        [DisplayName("Section 6b: Housing")]
        public string Section6b { get; set; }


        [DisplayName("Section 7: Household livelihood and sources of income")]
        public string Section7 { get; set; }
        [DisplayName("Section 8: Households assets (agricultural land, non-agricultural land, real estate, livestock ownership)")]
        public string Section8 { get; set; }
        [DisplayName("Section 9: Access to services")]
        public string Section9 { get; set; }

        [DisplayName("How many of the following type of livestock or poultry does your household currently raise?")]
        public string LiveStock { get; set; }

        [DisplayName("Does any member of your household own the following types of durable goods?")]
        public string DurableGoods { get; set; }

        [DisplayName("Member Serial number")]
        public string MemberSerialNumber { get; set; }
        [DisplayName("FOR CHILDREN UNDER 5")]
        public string ChildUnder5 { get; set; }
        [DisplayName("FOR CHILDREN UNDER 5 AND PREGNANT WOMEN")]
        public string ChildUnder5PW { get; set; }
        [DisplayName("FOR PREGNANT/LACTATING WOMEN")]
        public string Lactating { get; set; }
        [DisplayName("FOR ALL MEMBERS")]
        public string ForAll { get; set; }

        [DisplayName("Welfare Score")]
        [DisplayFormat(DataFormatString = "{0:##0.##}")]
        public double? WelfareScore { get; set; }

    }
    [LocalizedModel]
    public class HouseholdDetailViewModel
    {
        public int Id { get; set; }
        public Household Household { get; set; }
        public HouseholdMember Member { get; set; }
        public List<HouseholdMember> Members { get; set; }

        public HouseholdUpdate HouseholdUpdate { get; set; }

        public HouseholdCharacteristic HouseholdCharacteristic { get; set; }
        public HouseholdIncome HouseholdIncome { get; set; }
        [DisplayName("What are the sources of income of this household?")]
        public List<HouseholdIncome> Incomes { get; set; }
      
        [DisplayName("In the year, what are the months when ALL members of your household move to another living arrangement at the same time?")]
        public int? MonthsAwayId { get; set; }
        public List<HouseholdMonthAway> MonthsAway { get; set; }
        public List<HouseholdAsset> Assets { get; set; }
        public HouseholdService Service { get; set; }


        [DisplayName("FingerPrints")]
        public int? FingerPrints { get; set; }

        [DisplayName("Status")]
        public int? StatusId { get; set; }

        [DisplayName("Reason")]
        public int? RejectionReasonId { get; set; }
        [DisplayName("Specify the reason")]
        public string OtherRejectionReason { get; set; }
        [DisplayName("Notes")]
        public string Notes { get; set; }
        [DisplayName("Consent Statement")]
        public string Section0 { get; set; }

        [DisplayName("Section 1: Applicant Data")]
        public string Section1 { get; set; }
        [DisplayName("Section 2a: Household roster ")]
        public string Section2 { get; set; }

        [DisplayName("Section 2b: Household member data")]
        public string Section2b { get; set; }

        [DisplayName("Section 3: Education")]
        public string Section3 { get; set; }
        [DisplayName("Section 4: Health, Nutrition and Disability")]
        public string Section4 { get; set; }
        [DisplayName("Section 5: Employment")]
        public string Section5 { get; set; }

        [DisplayName("Section 6a: Displacement")]
        public string Section6 { get; set; }

        [DisplayName("Section 6b: Housing")]
        public string Section6b { get; set; }


        [DisplayName("Section 7: Household livelihood and sources of income")]
        public string Section7 { get; set; }
        [DisplayName("Section 8: Households assets (agricultural land, non-agricultural land, real estate, livestock ownership)")]
        public string Section8 { get; set; }
        [DisplayName("Section 9: Access to services")]
        public string Section9 { get; set; }

        [DisplayName("How many of the following type of livestock or poultry does your household currently raise?")]
        public string LiveStock { get; set; }

        [DisplayName("Does any member of your household own the following types of durable goods?")]
        public string DurableGoods { get; set; }

        [DisplayName("Member Serial number")]
        public string MemberSerialNumber { get; set; }
        [DisplayName("FOR CHILDREN UNDER 5")]
        public string ChildUnder5 { get; set; }
        [DisplayName("FOR CHILDREN UNDER 5 AND PREGNANT WOMEN")]
        public string ChildUnder5PW { get; set; }
        [DisplayName("FOR PREGNANT/LACTATING WOMEN")]
        public string Lactating { get; set; }
        [DisplayName("FOR ALL MEMBERS")]
        public string ForAll { get; set; }

        [DisplayName("Welfare Score")]
        [DisplayFormat(DataFormatString = "{0:##0.##}")]
        public double? WelfareScore { get; set; }

    }
    [LocalizedModel]
    public class RegDashboardViewModel : PagerFields
    {
        public int Id { get; set; }

        [DisplayName("Applicant Name")] public string Name { get; set; }
        [DisplayName("Supervisor")] public int? SupervisorId { get; set; }
        public Enumerator Supervisor { get; set; }
        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }
        [DisplayName("Enumeration Area")] public string EnumerationArea { get; set; }
        [DisplayName(" Enumerator")] public int? EnumeratorId { get; set; }
        [DisplayName("Type"),Required]
        public string TypeId { get; set; }

        [DisplayName("Total")]

        public long? Total { get; set; }

        [DisplayName("Start Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? StartDate { get; set; }

        [DisplayName("End Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? EndDate { get; set; }

        
        public EnumeratorStatsViewModel EnumeratorStat { get; set; }
        public IPagedList<EnumeratorStatsViewModel> EnumeratorStats { get; set; }

        public StateStatsView StateStat { get; set; }
        public IPagedList<StateStatsView> StateStats { get; set; }

        public NationalStatsView NationalStat { get; set; }
        public IPagedList<NationalStatsView> NationalStats { get; set; }

        public EnumeratorHouseholdsStatsViewModel EnumeratorStatistict { get; set; }
        public IPagedList<EnumeratorHouseholdsStatsViewModel> EnumeratorStatisticts { get; set; }
    }
}