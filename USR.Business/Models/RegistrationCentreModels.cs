using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace USR.Business.Models
{
    [LocalizedModel]
    public class RegistrationCentre : ModifyFields
    {
        public int Id { get; set; }
         
        [DisplayName("Point Code")]
        public string Code { get; set; }

        [DisplayName("Point Name")]

        public string Name { get; set; }
        [DisplayName("Supervisor")]

        public int? SupervisorId { get; set; }
        public Enumerator Supervisor { get; set; }

        [DisplayName("State")]
        public int? StateId { get; set; }

        public State State { get; set; }

        [DisplayName("District")]
        public int? DistrictId { get; set; }
        public District District { get; set; }

        [DisplayName("Community")]
        public int? CommunityId { get; set; }
        public Community Community { get; set; }


        [DisplayName("Is Active?")]
        public bool IsActive { get; set; }

        public ICollection<RegistrationPeriodCentre> RegistrationPeriodCentres { get; set; }

    }
    [LocalizedModel]
    public class RegistrationPlan : ModifyFields
    {
        public int Id { get; set; }

        [DisplayName("Registration Plan")]
        public string Name { get; set; }
        [DisplayName("Data Collection Start Date"), DataType(DataType.Text)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime StartDate { get; set; }

        [DisplayName("Data Collection End Date"), DataType(DataType.Text)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime EndDate { get; set; }


       
        [DisplayName("Effective Date (Used for Welfare Score Computation)"), DataType(DataType.Text)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime EffectiveDate { get; set; }

        [DisplayName("Status")]
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
        [DisplayName("No. of Registration Points")]
        public int RegistrationPoints { get; set; }

        [DisplayName("Household Population")]
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int? Target { get; set; }

        [DisplayName("Minimum Daily Forms (Households) Per Enumerator")]
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int? MinimumDailyForms { get; set; }

        [DisplayName("Maximum Daily Forms (Households) Per Enumerator")]
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int? MaximumDailyForms { get; set; }
        public string DisplayName => Name + " - " + StartDate.ToString("MMM") + " - " + EndDate.ToString("MMM yyyy");

        [DisplayName("Average Time Per Household")]
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int? AverageTimeId { get; set; }

        [DisplayName("Average Time Per Household")]
        public SystemCodeDetail AverageTime { get; set; }

        public string Notes { get; set; }

        [DisplayName("Partner Name")]
        public int? PartnerId { get; set; }

        public Partner Partner { get; set; }
        public ICollection<RegistrationPlanCluster> RegistrationPlanClusters { get; set; }
        public ICollection<RegistrationPlanState> RegistrationPlanStates { get; set; }
    }

    [Index(nameof(ClusterName), IsUnique = true)]
    public class Cluster : ModifyFields
    {
        public int Id { get; set; }

        [DisplayName("Cluster Name")]
        public string ClusterName { get; set; }
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
        public ICollection<ClusterCommunity> ClusterCommunities { get; set; }
    }

    public class ClusterView
    {
        public int Id { get; set; }

        [DisplayName("Cluster Name")]
        public string ClusterName { get; set; }
        public int StatusId { get; set; }
        public string Status { get; set; }
        [DisplayName("Cluster Household Population")]
        public int? ClusterHhPopulation { get; set; }
        public string CreatedById { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string ModifiedById { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string ModifiedBy { get; set; }
        public ICollection<ClusterCommunity> ClusterCommunities { get; set; }
        [DisplayName("No. of Districts")]
        public int NumberOfDistricts { get; set; }
        [DisplayName("No. of Communities")]
        public int NumberOfCommunities { get; set; }
    }

    public class ClusterStateView
    {
        [Display(Name = "Cluster ID")]
        public int ClusterId { get; set; }

        [Display(Name = "State ID")]
        public int StateId { get; set; }

        [Display(Name = "State Name")]
        public string Name { get; set; }
    }

    public class ClusterCommunity : ModifyFields
    {
        public int Id { get; set; }
        public int ClusterId { get; set; }
        public Cluster Cluster { get; set; }
        public int CommunityId { get; set; }
        public Community Community { get; set; }
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
    }

    public class CommunityClusterAssignmentView
    {
        public int CommunityId { get; set; }
        public string CommunityName { get; set; }
        public int DistrictId { get; set; }
        public string DistrictName { get; set; }
        public string RegionName { get; set; }
        public string StateName { get; set; }
        public int? ClusterId { get; set; }
    }

    public class ClusterDistrictsView
    {
        public int ClusterId { get; set; }
        public Cluster Cluster { get; set; }
        public int DistrictId { get; set; }
        public District District { get; set; }
        public string DistrictCode { get; set; }
        [DisplayName("District Name")]
        public string DistrictName { get; set; }
        public string DistrictOtherName { get; set; }
        [DisplayName("Region")]
        public int? RegionId { get; set; }
        public Region Region { get; set; }
        [DisplayName("Region")]
        public string RegionName { get; set; }
        public int StateId { get; set; }
        public State State { get; set; }
        [DisplayName("State")]
        public string StateName { get; set; }
        [DisplayName("Number of Communities")]
        public int NumberOfCommunities { get; set; }
    }

    public class RegistrationPlanCluster : ModifyFields
    {
        public int Id { get; set; }
        public int RegistrationPlanId { get; set; }
        public RegistrationPlan RegistrationPlan { get; set; }
        public int ClusterId { get; set; }
        public Cluster Cluster { get; set; }
        [DisplayName("Data Collection Start Date"), DataType(DataType.Text)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime StartDate { get; set; }
        [DisplayName("Data Collection Start Date"), DataType(DataType.Text)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime EndDate { get; set; }
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
        public ICollection<RegistrationPlanState> RegistrationPlanStates { get; set; }
    }

    public class RegistrationPlanClustersView
    {
        public int PlanClusterId { get; set; }
        public int ClusterId { get; set; }
        public int RegistrationPlanId { get; set; }
        [DisplayName("Cluster Name")]
        public string ClusterName { get; set; }

        [DisplayName("Data Collection Start Date")]
        public DateTime StartDate { get; set; }

        [DisplayName("Data Collection End Date")]
        public DateTime EndDate { get; set; }

        public string Status { get; set; }

        [DisplayName("QA Start Date")]
        public DateTime? QAStartDate { get; set; }
        [DisplayName("QA End Date")]
        public DateTime? QAEndDate { get; set; }
    }
    public class RegistrationPlanState : ModifyFields
    {
        public int Id { get; set; }
        public int RegistrationPlanId { get; set; }

        public int? RegistrationPlanClusterId { get; set; }
        public RegistrationPlanCluster RegistrationPlanCluster { get; set; }
        public RegistrationPlan RegistrationPlan { get; set; }
        [DisplayName("Data Collection Service Provider")]
        public int? PartnerId { get; set; }
        public Partner Partner { get; set; }
        [DisplayName("Quality Assurance Service Provider")]
        public int? QAPartnerId { get; set; }
        public Partner QAPartner { get; set; }
        public int StateId { get; set; }
        public State State { get; set; }
        [DisplayName("Data Collection Start Date"), DataType(DataType.Text)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime StartDate { get; set; }
        [DisplayName("Data Collection End Date"), DataType(DataType.Text)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]

        public DateTime EndDate { get; set; }

        [DisplayName("QA Start Date"), DataType(DataType.Text)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? QAStartDate { get; set; }

        [DisplayName("QA End Date"), DataType(DataType.Text)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? QAEndDate { get; set; }
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
        public ICollection<RegistrationPlanDistrict> RegistrationPlanDistricts { get; set; }
    }

    public class RegistrationPlanStatesView
    {
        public int PlanStateId { get; set; }
        public int RegistrationPlanId { get; set; }
        public int StateId { get; set; }
        public string StateName { get; set; }
        public string PlanName { get; set; }
        public DateTime PlanStartDate { get; set; }
        public DateTime PlanEndDate { get; set; }
        public DateTime? QAStartDate { get; set; }
        public DateTime? QAEndDate { get; set; }
        public int PartnerId { get; set; }
        public int QAPartnerId { get; set; }
        public string PartnerName { get; set; }
        public string QAPartnerName { get; set; }
        public string Status { get; set; }
    }

    public class RegistrationPlanDistrict : ModifyFields
    {
        public int Id { get; set; }
        public int? RegistrationPlanStateId { get; set; }
        public RegistrationPlanState RegistrationPlanState { get; set; }
        public int DistrictId { get; set; }
        public District District { get; set; }
        [DisplayName("Start Date")]
        public DateTime? StartDate { get; set; }
        [DisplayName("End Date")]
        public DateTime? EndDate { get; set; }

        [DisplayName("QA Start Date")]
        public DateTime? QAStartDate { get; set; }
        [DisplayName("QA End Date")]
        public DateTime? QAEndDate { get; set; }

        public int? StatusId { get; set; }
        [DisplayName("Household Population")]
        public int? HouseholdPopulation { get; set; }

        [DisplayName("QA Household Sample")]
        public int? QAHouseholdSample { get; set; }
        public SystemCodeDetail Status { get; set; }
        [DisplayName("Proposed Start Date")]
        public DateTime? ProposedStartDate { get; set; }
        [DisplayName("Proposed End Date")]
        public DateTime? ProposedEndDate { get; set; }
        [DisplayName("Proposed Household Population")]
        public int? ProposedHouseholdPopulation { get; set; }

        public SystemCodeDetail Approval { get; set; }

        [DisplayName("Plan Approval Status")]
        [Column("ApprovalId")]
        public int? ApprovalId { get; set; }

        [DisplayName("Plan Approval Comments")]
        public string Comments { get; set; }
        public ICollection<EnumerationArea> EnumerationAreas { get; set; }
    }

    public class DistrictPlanChange : CreateFields
    {
        public int Id { get; set; }
        public int RegistrationPlanDistrictId { get; set; }
        public RegistrationPlanDistrict RegistrationPlanDistrict { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int HouseholdPopulation { get; set; }
        public int ApprovalStatusId { get; set; }
        public SystemCodeDetail ApprovalStatus { get; set; }
        public string ApprovedById { get; set; }
        public ApplicationUser ApprovedBy { get; set; }
        public DateTime? ApprovedOn { get; set; }
        public string Comments { get; set; }
        public string ApprovalRemarks { get; set; }
    }

    public class DistrictPlanQAChange : CreateFields
    {
        public int Id { get; set; }
        public int RegistrationPlanDistrictId { get; set; }
        public RegistrationPlanDistrict RegistrationPlanDistrict { get; set; }
        public DateTime EndDate { get; set; }
        public int ApprovalStatusId { get; set; }
        public SystemCodeDetail ApprovalStatus { get; set; }
        public string ApprovedById { get; set; }
        public ApplicationUser ApprovedBy { get; set; }
        public DateTime? ApprovedOn { get; set; }
        public string Comments { get; set; }
        public string ApprovalRemarks { get; set; }
    }

    public class RegistrationPlanDistrictsView
    {
        public int RegistrationPlanId { get; set; }

        public int RegistrationPlanDistrictId { get; set; }

        public int StateId { get; set; }

        public int RegistrationPlanStateId { get; set; }
        public string StateName { get; set; }

        public int RegionId { get; set; }
        public string RegionName { get; set; }

        public int DistrictId { get; set; }
        public string DistrictName { get; set; }
        [DisplayName("Data Collection Start Date")]
        public DateTime? StartDate { get; set; } = null;
        [DisplayName("Data Collection End Date")]

        public DateTime? EndDate { get; set; } = null;

        [DisplayName("QA Start Date")]
        public DateTime? QAStartDate { get; set; } = null;
        [DisplayName("QA End Date")]

        public DateTime? QAEndDate { get; set; } = null;

        public string CreatedById { get; set; }
        public string CreatedByName { get; set; }

        public DateTime? CreatedOn { get; set; }

        public string Status { get; set; }

        public string Approval { get; set; }

        public int TotalPopulation { get; set; }

        public int? HouseholdPopulation { get; set; }

        public string RegistrationStatus { get; set; }
        [DisplayName("Plan Change Status")]
        public string PlanChangeApprovalStatus { get; set; }
        [DisplayName("QA Plan Change Status")]
        public string QAPlanChangeApprovalStatus { get; set; }
    }


    public class EnumerationArea : ModifyFields
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int RegistrationPlanDistrictId { get; set; }
        public RegistrationPlanDistrict RegistrationPlanDistrict { get; set; }
        [DisplayName("Data Collection Service Provider")]
        public int? PartnerId { get; set; }
        public Partner Partner { get; set; }
        [DisplayName("Quality Assurance Service Provider")]
        public int? QAPartnerId { get; set; }
        public Partner QAPartner { get; set; }
        [DisplayName("Estimated Population")]
        public int EstimatedPopulation { get; set; }
        [DisplayName("Proposed No of Data Collection Teams")]
        public int ProposedNoOfDataCollectionTeams { get; set; }
        [DisplayName("Proposed No of QA Teams")]
        public int ProposedNoOfQATeams { get; set; }
        [DisplayName("Start Date")]
        public DateTime? StartDate { get; set; }
        [DisplayName("End Date")]
        public DateTime? EndDate { get; set; }

        [DisplayName("Outreach Start Date")]
        public DateTime? OutreachStartDate { get; set; }
        [DisplayName("Outreach End Date")]
        public DateTime? OutreachEndDate { get; set; }

        [DisplayName("QA Start Date")]
        public DateTime? QAStartDate { get; set; }
        [DisplayName("QA End Date")]
        public DateTime? QAEndDate { get; set; }

        [DisplayName("QA Outreach Start Date")]
        public DateTime? QAOutreachStartDate { get; set; } = null;
        [DisplayName("QA Outreach End Date")]
        public DateTime? QAOutreachEndDate { get; set; } = null;

        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
        [DisplayName("Security Status")]
        public int? SecurityStatusId { get; set; }
        public SystemCodeDetail SecurityStatus { get; set; }
        [DisplayName("Registration Closed On")]
        public DateTime? RegistrationClosedOn { get; set; }
        [DisplayName("Registration Closed By")]
        public string RegistrationClosedById { get; set; }
        public ApplicationUser RegistrationClosedBy { get; set; }
        [DisplayName("QA Closed On")]
        public DateTime? QAClosedOn { get; set; }
        [DisplayName("QA Closed By")]
        public string QAClosedById { get; set; }
        public ApplicationUser QAClosedBy { get; set; }

       
        public ICollection<EnumerationTeamArea> EnumerationTeamAreas { get; set; }
        public ICollection<EnumerationAreaCommunity> EnumerationAreaCommunities { get; set; }
        public ICollection<EnumerationAreaClosure> EnumerationAreaClosures { get; set; }
        public ICollection<Household> Households { get; set; }
    }
    public class EnumerationAreasView
    {
        public int EnumerationAreaId { get; set; }
        public int RegistrationPlanDistrictId { get; set; }

        public string State { get; set; }
        public int? StateId { get; set; }
        public string Region { get; set; }
        public int RegionId { get; set; }
        public string District { get; set; }
        public int DistrictId { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }

        [DisplayName("Security Status")]
        public string SecurityStatus { get; set; }
        public string SecurityStatusCode { get; set; }

        [DisplayName("Data Collection Start Date"), DataType(DataType.Text)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? StartDate { get; set; }

        [DisplayName("Data Collection End Date"), DataType(DataType.Text)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? EndDate { get; set; }

        [DisplayName("Data Collection Service Provider")]
        public string Partner { get; set; }
        public int? PartnerId { get; set; }

        [DisplayName("Quality Assurance Service Provider")]
        public string QAPartner { get; set; }
        public int? QAPartnerId { get; set; }

        [DisplayName("Estimated Household Members Population")]
        public int EstimatedPopulation { get; set; }

        [DisplayName("Proposed Number of Data Collection Teams")]
        public int ProposedNoOfDataCollectionTeams { get; set; }

        [DisplayName("Proposed Number of QA Teams")]
        public int ProposedNoOfQATeams { get; set; }

        [DisplayName("Number of Data Collection Teams")]
        public int NoOfDataCollectionTeams { get; set; }

        [DisplayName("Number of QA Teams")]
        public int NoOfQualityAssuranceTeams { get; set; }

        [DisplayName("Number of Communities")]
        public int NoOfCommunities { get; set; }

        [DisplayName("Number of Households")]
        public int NoOfHouseholds { get; set; }

        [DisplayName("Number of QA Households")]
        public int? NoOfQAHouseholds { get; set; }

        public ICollection<EnumerationAreaCommunity> Communities { get; set; }

        [DisplayName("Created By")]
        public string CreatedBy { get; set; }

        [DisplayName("Date Created")]
        public DateTime? CreatedOn { get; set; }

        [DisplayName("Modified By")]
        public string ModifiedBy { get; set; }

        [DisplayName("Date Modified")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ModifiedOn { get; set; }

        [DisplayName("Outreach Start Date"), DataType(DataType.Text)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? OutreachStartDate { get; set; } = null;

        [DisplayName("Outreach End Date"), DataType(DataType.Text)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? OutreachEndDate { get; set; } = null;

        [DisplayName("QA Start Date"), DataType(DataType.Text)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? QAStartDate { get; set; } = null;

        [DisplayName("QA End Date"), DataType(DataType.Text)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? QAEndDate { get; set; } = null;
    }


    public class EnumerationAreaCommunity : ModifyFields
    {
        public int Id { get; set; }
        public int EnumerationAreaId { get; set; }
        public EnumerationArea EnumerationArea { get; set; }
        public int ClusterCommunityId { get; set; }
        public ClusterCommunity ClusterCommunity { get; set; }
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
    }

    public class EnumerationTeamArea : ModifyFields
    {
        public int Id { get; set; }
        public int EnumerationAreaId { get; set; }
        public EnumerationArea EnumerationArea { get; set; }
        public int EnumerationTeamId { get; set; }
        public EnumerationTeam EnumerationTeam { get; set; }
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
    }

    public class RegistrationPeriodCentre
    {
        public int Id { get; set; }
        [DisplayName("Registration Plan")]
        public int PeriodId { get; set; }
        public RegistrationPlan Period { get; set; }

        [DisplayName("Registration Point")]
        public int CentreId { get; set; }
        public RegistrationCentre Centre { get; set; }

        [DisplayName("Number of households estimated to be registered")]
        public int Target { get; set; }

        [DisplayName("Start Date")]
        public DateTime StartDate { get; set; }

        [DisplayName("End Date")]
        public DateTime EndDate { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
        public DateTime? ClosedOn { get; set; }
        public string ClosedById { get; set; }
        public ApplicationUser ClosedBy { get; set; }
    }

    public class EnumerationAreaClosure : CreateFields
    {
        public int Id { get; set; }
        public int EnumerationAreaId { get; set; }
        public EnumerationArea EnumerationArea { get; set; }
        public int EstimatedPopulation { get; set; }
        public int TotalHouseholdMembersRegistered { get; set; }
        public int? SupervisorId { get; set; }
        public Enumerator Supervisor { get; set; }
        public string SupervisorName { get; set; }
        public string VillageCommitteeHeadFirstName { get; set; }
        public string VillageCommitteeHeadSecondName { get; set; }
        public string VillageCommitteeHeadThirdName { get; set; }
        public string VillageCommitteeHeadFourthName { get; set; }
        public string VillageCommitteeHeadIdNumber { get; set; }
        public string VillageCommitteeHeadPhoneNumber { get; set; }
    }

    public class RegistrationPlanView
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [DisplayName("Start Date")]
        public DateTime StartDate { get; set; }
        [DisplayName("End Date")]
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public string StatusCode { get; set; }
        [DisplayName("Created By")]
        public string CreatedBy { get; set; }
        [DisplayName("QA Start Date")]
        public DateTime? QAStartDate { get; set; }
        [DisplayName("QA End Date")]
        public DateTime? QAEndDate { get; set; }
        [DisplayName("Created On")]
        public DateTime CreatedOn { get; set; }
    }

    public class HouseholdsVariabilitySummaryView
    {
        public int SampleHeaderId { get; set; }
        public int EnumerationAreaId { get; set; }
        public int VariableId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int HouseholdsTested { get; set; }
        public int HouseholdsWithMismatches { get; set; }
        public int HouseholdsWithoutMismatches { get; set; }
        public int HeaderId { get; set; }
    }

    public class EnumerationAreaVariabilitySummaryView
    {
        public int SampleHeaderId { get; set; }
        public int EnumerationAreaId { get; set; }
        public int HouseholdsTested { get; set; }
        public int HouseholdsWithMismatches { get; set; }
        public int HouseholdsWithoutMismatches { get; set; }
        public decimal MismatchPercentage { get; set; }
        public int HeaderId { get; set; }
    }

}