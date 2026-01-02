using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class ClusterStatesDashboardView
    {

        public int ClusterId { get; set; }
        public string StateName { get; set; }
        public int StateId { get; set; }
        public int TotalHouseholds { get; set; }
        public int TotalPopulation { get; set; }
        public double AverageHouseholdSize { get; set; }
        public int SurveyDays { get; set; }
        public double AverageHouseholdsPerDay { get; set; }
    }

    public class ThirdPartyClusterStatesDashboardView
    {
        public string StateName { get; set; }
        public int StateId { get; set; }
        public int ClusterId { get; set; }
        public int? PartnerId { get; set; }
        public int? RegistrationPlanId { get; set; }
        public int TotalSampledHouseholds { get; set; }
        public int TotalRegisteredHouseholds { get; set; }
        public double AverageHouseholdSize { get; set; }
        public int SurveyDays { get; set; }
        public double AverageHouseholdsPerDay { get; set; }
    }

    public class ClustersDistrictsDashboardView
    {

        public int StateId { get; set; }
        public string DistrictName { get; set; }
        public int DistrictId { get; set; }
        public int TotalHouseholds { get; set; }
        public int TotalPopulation { get; set; }
        public double AverageHouseholdSize { get; set; }
        public int SurveyDays { get; set; }
        public double AverageHouseholdsPerDay { get; set; }
    }

    public class ThirdPartyClustersDistrictsDashboardView
    {
        public string DistrictName { get; set; }
        public int DistrictId { get; set; }
        public int StateId { get; set; }
        public int? PartnerId { get; set; }
        public int? RegistrationPlanId { get; set; }
        public int TotalSampledHouseholds { get; set; }
        public int TotalRegisteredHouseholds { get; set; }
        public double AverageHouseholdSize { get; set; }
        public int SurveyDays { get; set; }
        public double AverageHouseholdsPerDay { get; set; }
    }


    public class ClustersEnumerationAreaDashboardView
    {

        public int CommunityId { get; set; }
        public int EnumerationAreaId { get; set; }
        public string EnumerationAreaName { get; set; }
        public int DistrictId { get; set; }
        public int TotalHouseholds { get; set; }
        public int TotalPopulation { get; set; }
        public double AverageHouseholdSize { get; set; }
        public int SurveyDays { get; set; }
        public double AverageHouseholdsPerDay { get; set; }
    }

    public class ThirdPartyClustersEnumerationAreaDashboardView
    {
        public string EnumerationAreaName { get; set; }
        public int CommunityId { get; set; }
        public int DistrictId { get; set; }
        public int EnumerationAreaId { get; set; }
        public int? PartnerId { get; set; }
        public int? RegistrationPlanId { get; set; }
        public int TotalSampledHouseholds { get; set; }
        public int TotalRegisteredHouseholds { get; set; }
        public double AverageHouseholdSize { get; set; }
        public int SurveyDays { get; set; }
        public double AverageHouseholdsPerDay { get; set; }
    }

    public class ClustersEnumerationTeamDashboardView
    {

        public int TeamId { get; set; }
        public int EnumerationAreaId { get; set; }
        public string TeamName { get; set; }
        public int TotalTeamMembers { get; set; }
        public int TotalHouseholds { get; set; }
        public int TotalPopulation { get; set; }
        public double AverageHouseholdSize { get; set; }
        public int SurveyDays { get; set; }
        public double AverageHouseholdsPerDay { get; set; }
    }

    public class ThirdPartyClustersEnumerationTeamDashboardView
    {
        public string TeamName { get; set; }
        public int TeamId { get; set; }
        public int EnumerationAreaId { get; set; }
        public int? PartnerId { get; set; }
        public int? RegistrationPlanId { get; set; }
        public int TotalSampledHouseholds { get; set; }
        public int TotalRegisteredHouseholds { get; set; }
        public int TotalTeamMembers { get; set; }
        public int TotalPopulation { get; set; }
        public double AverageHouseholdSize { get; set; }
        public int SurveyDays { get; set; }
        public double AverageHouseholdsPerDay { get; set; }
    }

    public class ClustersEnumerationTeamMembersDashboardView
    {

        public int TeamId { get; set; }
        public int EnumeratorId { get; set; }
        public string EnumeratorName { get; set; }
        public int TotalHouseholds { get; set; }
        public int TotalPopulation { get; set; }
        public double AverageHouseholdSize { get; set; }
        public int SurveyDays { get; set; }
        public double AverageHouseholdsPerDay { get; set; }
    }

    public class ThirdPartyClustersEnumerationTeamMembersDashboardView
    {
        public int EnumeratorId { get; set; }
        public string EnumeratorName { get; set; }
        public int TeamId { get; set; }
        public int? PartnerId { get; set; }
        public int? RegistrationPlanId { get; set; }
        public int TotalSampledHouseholds { get; set; }
        public int TotalRegisteredHouseholds { get; set; }
        public int TotalPopulation { get; set; }
        public double AverageHouseholdSize { get; set; }
        public int SurveyDays { get; set; }
        public double AverageHouseholdsPerDay { get; set; }
    }
}


