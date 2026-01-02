using DbLocalizationProvider.Abstractions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using USR.Business.Models;
using USR.ViewModels.Reports;
using USR.Business.Views;
using X.PagedList;

namespace USR.ViewModels.Registration
{
    [LocalizedModel]
    public class HouseholdsListViewModel : PagerReportField
    {
        public int Id { get; set; }
        public string Action { get; set; }
        [DisplayName("SRN")] public string Srn { get; set; }
       // [DisplayName("Welfare Score")] public string WelfareRank { get; set; }
        [DisplayName("Applicant Name")] public string Name { get; set; }
        [DisplayName("Phone Number")] public string PhoneNumber { get; set; }
        [DisplayName("Supervisor")] public int? SupervisorId { get; set; }
        public Enumerator Supervisor { get; set; }
        [DisplayName("State")] public int? StateId { get; set; }
        [DisplayName("Region")] public int? RegionId { get; set; }
        [DisplayName("District")] public int? DistrictId { get; set; }
        [DisplayName("Registration Plan")] public int? RegistrationPlanId { get; set; }
        [DisplayName("Registration Point")] public int? RegistrationCentreId { get; set; }
        [DisplayName("Chart Type")] public int? ChartTypeId { get; set; }
        

        [DisplayName("Model")] public int? ModelTypeId { get; set; }
        [DisplayName("Order")] public int? OrderId { get; set; }
        public string OrderBy { get; set; }
        

        [DisplayName(" Enumerator")] public int? EnumeratorId { get; set; }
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
        public List<RegistrationSummaryViewModel>  SummaryData { get; set; }
        public IPagedList<Household> Households { get; set; }
        public IPagedList<UsrHousehold> UsrHouseholds { get; set; }

        [DisplayName("Welfare Score")]
        [DisplayFormat(DataFormatString = "{0:##0.##}")]
        public double WelfareScore { get; set; }
        public IPagedList<HouseholdUpdate> HouseholdUpdates { get; set; }
        [DisplayName("Data Type")]
        public int DataTypeId { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int? Total => SummaryData?.Sum(i => i.Count);

        //hidden field
        public string ValidateSearch { get; set; }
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
        [DisplayName("Registration Point")] public int? RegistrationCentreId { get; set; }
        [DisplayName(" Enumerator")] public int? EnumeratorId { get; set; }
        [DisplayName("Type"),Required]
        public string TypeId { get; set; }

        [DisplayName("Total")]

        public int? Total { get; set; }

        [DisplayName("Start Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? StartDate { get; set; }

        [DisplayName("End Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? EndDate { get; set; }

        
        public EnumeratorStatsViewModel EnumeratorStat { get; set; }
        public List<EnumeratorStatsViewModel> EnumeratorStats { get; set; }

        public StateStatsView StateStat { get; set; }
        public IPagedList<StateStatsView> StateStats { get; set; }

        public NationalStatsView NationalStat { get; set; }
        public IPagedList<NationalStatsView> NationalStats { get; set; }
    }
}