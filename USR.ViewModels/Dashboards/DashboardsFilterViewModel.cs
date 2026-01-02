

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using USR.Business.Models;

namespace USR.ViewModels.Dashboards
{
    public class DashboardsFilterViewModel
    {
        [DisplayName("Grievance")] public int? GrievanceId { get; set; }
        [DisplayName("Period")] public int? MonitoringPeriodId { get; set; }
        [DisplayName("Period")] public int? IndicatorId { get; set; }
        [DisplayName("Category")] public int? CategoryId { get; set; }
        [DisplayName("Category")] public string Category { get; set; }
        [DisplayName("Status")] public string Status { get; set; }
        [DisplayName("Period")] public int? PeriodId { get; set; }
        [DisplayName("Open")] public int? Open { get; set; }
        [DisplayName("Resolved")] public int? Resolved { get; set; }
        [DisplayName("Closed")] public int? Closed { get; set; }
        [DisplayName("Escalated")] public int? Escalated { get; set; }
        [DisplayName("Total")] public int? Total { get; set; }
        [DisplayName("Registered")] public int? Registered { get; set; }
        [DisplayName("Enrolled")] public int? Enrolled { get; set; }
        [DisplayName("Assigned To")] public int? AssignedToId { get; set; }
        [DisplayName("Closed Within SLA")] public int? ClosedWithin { get; set; }
        [DisplayName("Closed Outside SLA")] public int? ClosedOutside { get; set; }
        public List<AllocatedToViewModel> Allocations { get; set; }
        public ApplicationUser AssignedTo { get; set; }
        public DashboardSummaryData SummaryData { get; set; }

        public List<DashboardRegistrationsByState> RegistrationsByState { get; set; }

        //public DashboardRegistrationsNational NationalSummaryData { get; set; }

        public DashboardStatisticsViewModel DashboardStats { get; set; }
    }

    public class DeviceDashboardsFilterViewModel
    {
        public DevicesViewModel Devices { get; set; }
        public DCTTeamViewModel DCTTeam { get; set; }
    }

    public class DevicesViewModel
    {
        public int TotalDevices { get; set; }
        public int ActiveDevices { get; set; }
        public int InactiveDevices { get; set; }
    }
    public class DCTTeamViewModel
    {
        public int ActiveEnumerators { get; set; }
        public int InactiveEnumerators { get; set; }
        public int ActiveSupervisors { get; set; }
        public int InactiveSupervisors { get; set; }
        public int TotalDCTTeam => ActiveEnumerators + +ActiveSupervisors;
    }
    public class PartnerDashboardsFilterViewModel
    {
        [DisplayName("Approved requests")] public int? ApprovedRequestId { get; set; }
        [DisplayName("Rejected Requests")] public int? RejectedRequestId { get; set; }
        [DisplayName("Pending Requests")] public int? PendingRequestId { get; set; }
        [DisplayName("TotalRequests")] public int? TotalRequests { get; set; }
        public DashboardPartnerSummaryData SummaryData { get; set; }
    }

    public class AllocatedToViewModel
    {
        public string Status { get; set; }
        public string Assignee { get; set; }
        public int GrievancesAssigned { get; set; }
    }

    public class DashboardSummaryData
    {
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int Households { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int Districts { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int Grievances { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int Closed { get; set; }
    }


    public class DashboardRegistrationsByCluster
    {
        public int TotalHouseholds { get; set; }
        public int TotalPopulation { get; set; }
        public double AverageHouseholdSize { get; set; }
        public int SurveyDays { get; set; }
        public double AverageHouseholdsPerDay { get; set; }
        public int ClusterId { get; set; }
        public string ClusterName { get; set; }
        public int? RegistrationPlanId { get; set; }
        public string StateName { get; set; }
        public int StateId { get; set; }
        public int TotalTodayForms { get; set; }
        public int PendingRegistration { get; set; }
        public double AvgHouseholdsCoverage { get; set; }
    }

    public class DashboardRegistrationsByClusterStates
    {
        public int TotalHouseholds { get; set; }
        public int TotalPopulation { get; set; }
        public double AverageHouseholdSize { get; set; }
        public int SurveyDays { get; set; }
        public double AverageHouseholdsPerDay { get; set; }
        public int ClusterId { get; set; }
        public string ClusterName { get; set; }
        public int? RegistrationPlanId { get; set; }
        public string StateName { get; set; }
        public int StateId { get; set; }
        public string DistrictName { get; set; }
        public int DistrictId { get; set; }
        public int PendingRegistration { get; set; }
        public int TotalTodayForms { get; set; }
        public double AvgHouseholdsCoverage { get; set; }
        
    }


    public class EnumeratorMovement
    {
        public string Longitude { get; set; }
        public string Latitude { get; set; }
        public int EnumeratorId { get; set; }
        public int DeviceId { get; set; }
        public DateTime SurveyDate { get; set; }

    }
    public class DashboardRegistrationsByClusterDistricts
    {
        public int TotalHouseholds { get; set; }
        public int TotalPopulation { get; set; }
        public double AverageHouseholdSize { get; set; }
        public int SurveyDays { get; set; }
        public double AverageHouseholdsPerDay { get; set; }
        public int ClusterId { get; set; }
        public string ClusterName { get; set; }
        public int? RegistrationPlanId { get; set; }
        public string StateName { get; set; }
        public int StateId { get; set; }
        public string DistrictName { get; set; }
        public int DistrictId { get; set; }
        public int EnumerationAreaId { get; set; }
        public string EnumerationAreaName { get; set; }
        public int TotalTodayForms { get; set; }
        public int PendingRegistration { get; set; }
        public double AvgHouseholdsCoverage { get; set; }
        
    }
    public class DashboardRegistrationsByClusterEnumerationArea
    {
        public int TotalHouseholds { get; set; }
        public int TotalPopulation { get; set; }
        public double AverageHouseholdSize { get; set; }
        public int SurveyDays { get; set; }
        public double AverageHouseholdsPerDay { get; set; }
        public int TeamId { get; set; }
        public string TeamName { get; set; }
        public int? RegistrationPlanId { get; set; }
        public string DistrictName { get; set; }
        public int DistrictId { get; set; }
        public int EnumerationAreaId { get; set; }
        public string EnumerationAreaName { get; set; }
        public int TotalTodayForms { get; set; }
        public int PendingRegistration { get; set; }

        public double AvgHouseholdsCoverage { get; set; }
        
    }

    public class DashboardRegistrationsByClusterEnumerationAreaTeam
    {
        public int TotalHouseholds { get; set; }
        public int TotalPopulation { get; set; }
        public double AverageHouseholdSize { get; set; }
        public int SurveyDays { get; set; }
        public double AverageHouseholdsPerDay { get; set; }
        public string EnumeratorName { get; set; }
        public int? RegistrationPlanId { get; set; }
        public int TeamId { get; set; }
        public string TeamName { get; set; }
        public int TotalTeamMembers { get; set; }
        public int EnumerationAreaId { get; set; }
        public string EnumerationAreaName { get; set; }
        public int EnumeratorId { get; set; }
        public int TotalTodayForms { get; set; }
        public double AvgHouseholdsCoverage { get; set; }
    }
    public class DashboardRegistrationsByClusterEnumerationAreaTeamMembers
    {
        public int TotalHouseholds { get; set; }
        public int TotalPopulation { get; set; }
        public double AverageHouseholdSize { get; set; }
        public int SurveyDays { get; set; }
        public double AverageHouseholdsPerDay { get; set; }
        public int? RegistrationPlanId { get; set; }
        public int TeamId { get; set; }
        public string EnumeratorName { get; set; }
        public int TotalTodayForms { get; set; }
        public int EnumeratorId { get; set; }
        public decimal AvgRegistrationTimeMinutes { get; set; }
    }
    public class DashboardRegistrationsByState
    {
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int Households { get; set; }
        public string State { get; set; }
        public string StateCode { get; set; }
    }

    public class DashboardRegistrationsNational
    {
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalHouseholds { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalMale { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalFemale { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalHouseholdMembers => TotalMale + TotalFemale;
        public decimal AvgHouseholdSize { get; set; }
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int MaxHouseholdSize { get; set; }
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int MinHouseholdSize { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalWidowed { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalDisabled { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalRefugees { get; set; }


        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalElderly { get; set; }


        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalChildren { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalYouth { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalDuplicateHouseholds { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalMaleHeadedHouseholds { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalChildHeadedHouseholds { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalFemaleHeadedHouseholds { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalChronicallyIll { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int AvgChildrenUnder5PerHousehold { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalPolygamousHouseholds { get; set; }
    }
    public class DashboardPartnerSummaryData
    {
        public string Approved { get; set; }
        public string Pending { get; set; }
        public string Rejected { get; set; }
        public int TotalRequests { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalHouseholdRequested { get; set; }
    }


    public class HouseholdStatusSummaryData
    {
        public string Status { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int HouseholdCount { get; set; }
    }

    public class MemberStatisticsViewModel
    {
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalMale { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalFemale { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalWidowed { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalDisabled { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalRefugees { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalChronicallyIll { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalReceivedFormalEducation { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalMaleLiterate { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalFemaleLiterate { get; set; }
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalLiterate => TotalMaleLiterate + TotalFemaleLiterate;

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalEmployed { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalUnemployedAdults { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalElderly { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalChildren { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalYouth { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int Total { get; set; }
    }

    public class HouseholdStatisticsViewModel
    {
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalHouseholds { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int TotalMembers { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int MinHouseholdSize { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int MaxHouseholdSize { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public decimal AvgHouseholdSize { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public decimal ChildrenUnder5PerHousehold { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int MaleHeadedHouseholds { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int FemaleHeadedHouseholds { get; set; }
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int ChildHeadedHouseholds { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int IdpHouseholds { get; set; }
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int ReturneeHouseholds { get; set; }
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int RefugeeHouseholds { get; set; }
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int DuplicatedHouseholds { get; set; }
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int PolygamousHouseholds { get; set; }
    }

    public class EducationDistributionViewModel
    {
        public int SchoolLevelId { get; set; }
        public string SchoolLevelCode { get; set; }
        public string SchoolLevelName { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int MemberCount { get; set; }
    }

    public class EconomicSectorDistributionViewModel
    {
        public int SectorId { get; set; }
        public string SectorCode { get; set; }
        public string SectorName { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int MemberCount { get; set; }
    }

    public class HouseholdIncomeDistributionViewModel
    {
        public int IncomeTypeId { get; set; }
        public string IncomeTypeCode { get; set; }
        public string IncomeType { get; set; }

        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int MemberCount { get; set; }
    }

    public class DashboardStatisticsViewModel
    {
        public MemberStatisticsViewModel MemberStatistics { get; set; }
        public HouseholdStatisticsViewModel HouseholdStatistics { get; set; }
        public List<EducationDistributionViewModel> EducationDistribution { get; set; }
        public List<EconomicSectorDistributionViewModel> EconomicSectorDistribution { get; set; }
        public List<HouseholdIncomeDistributionViewModel> HouseholdIncomeDistribution { get; set; }
    }


}