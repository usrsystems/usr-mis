using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.ViewModels.Registration
{
    public class DatedOptionVm
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
    public class CreateRegistrationPlanVm
    {
        [DisplayName("Service Provider")]
        public int? PartnerId { get; set; }

        [DisplayName("Registration Plan Name"), Required]
        public string Name { get; set; }

        [DisplayName("Select Start Date"), DataType(DataType.Text), Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? StartDate { get; set; } = null;

        [DisplayName("Select End Date"), DataType(DataType.Text), Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? EndDate { get; set; } = null;

        [NotMapped, Required, MinLength(1), DisplayName("Select Clusters")]
        public List<int> ClusterIds { get; set; }
        public List<DatedOptionVm> Clusters { get; set; }
        public List<Cluster> AvailableClusters { get; set; }
        public List<StateSubVm> States { get; set; }


    }

    public class AddPlanClustersVm
    {
        public RegistrationPlan RegistrationPlan { get; set; }
        [DisplayName("Clusters"), Required, MinLength(1)]
        public List<int> ClusterIds { get; set; }
        public List<DatedOptionVm> Clusters { get; set; }

        public List<int> DistrictIds { get; set; }
        public List<DatedOptionVm> Districts { get; set; }
    }

    public class StateVm
    {
        public int Id { get; set; }
        [DisplayName("Registration Start Date"), Required]
        public DateTime StartDate { get; set; }
        [DisplayName("Registration End Date"), Required]
        public DateTime EndDate { get; set; }
        public int? PartnerId { get; set; }
        public int? QAPartnerId { get; set; }
    }

    public class StateSubVm
    {
        public int Id { get; set; }
        [DisplayName("Registration Start Date"), Required]
        public DateTime StartDate { get; set; }
        [DisplayName("Registration End Date"), Required]
        public DateTime EndDate { get; set; }

        public int? ClusterId { get; set; }
        public int? PartnerId { get; set; }
        public int? QAPartnerId { get; set; }
    }

    public class PlanStatesListVm
    {
        public RegistrationPlan RegistrationPlan { get; set; }
        [DisplayName("Cluster")]
        public int ClusterId { get; set; }
        public int TotalStatesInClusters { get; set; }
        // Total is for cluster level or plan level
        public bool ClusterLevel { get; set; }
        public ICollection<RegistrationPlanStateVm> RegistrationPlanStatesWithQADates { get; set; }
    }

    public class RegistrationPlanStateVm
    {
        public int Id { get; set; }

        // Navigation-related
        public State State { get; set; }
        [DisplayName("Data Collection Service Provider")]
        public Partner Partner { get; set; }
        [DisplayName("QA Service Provider")]
        public Partner QAPartner { get; set; }
        public SystemCodeDetail Status { get; set; }
        public ApplicationUser CreatedBy { get; set; }

        // Dates
        [DisplayName("Start Date")]
        public DateTime StartDate { get; set; }
        [DisplayName("End Date")]
        public DateTime EndDate { get; set; }

        // Calculated QA dates
        [DisplayName("QA Start Date")]
        public DateTime? QAStartDate { get; set; }
        [DisplayName("QA End Date")]
        public DateTime? QAEndDate { get; set; }
    }

    public class AddPlanStatesVm
    {
        public RegistrationPlan RegistrationPlan { get; set; }
        [DisplayName("States"), Required, MinLength(1)]
        public List<int> StateIds { get; set; }
        public List<StateVm> States { get; set; }
        public string ClusterName { get; set; }
    }

    public class ListPlanStatesVm
    {
        public RegistrationPlan RegistrationPlan { get; set; }
        public ICollection<RegistrationPlanState> PlanStates { get; set; }
    }

    public class EditRegistrationPlanVm
    {
        [DisplayName("Registration Plan Name"), Required]
        public string Name { get; set; }

        [DisplayName("Start Date"), DataType(DataType.Text), Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime StartDate { get; set; }

        [DisplayName("End Date"), DataType(DataType.Text), Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime EndDate { get; set; }

        [DisplayName("Effective Date"), DataType(DataType.Text), Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime EffectiveDate { get; set; }
    }

    public class RegistrationPlanDistrictsVm : PagerFields
    {
        [DisplayName("District Name")]
        public string DistrictName { get; set; }
        [DisplayName("State")]
        public int? StateId { get; set; }
        [DisplayName("Approval")]
        public int? ApprovalId { get; set; }
        [DisplayName("Region")]
        public int? RegionId { get; set; }
        public int? DistrictId { get; set; }
        
        public IPagedList<RegistrationPlanDistrictsView> RegistrationPlanDistricts { get; set; }
        public int TotalDistrictsInClusters { get; set; }
        public int AddedDistricts { get; set; }
        // Progress details for state level or plan level
        public bool StateLevel { get; set; } = false;
        public RegistrationPlan Plan { get; set; }
        public int TotalDistrictsInClusterState { get; set; }
    }

    public class AddPlanDistrictsVm : PagerFields
    {
        public RegistrationPlanState RegistrationPlanState { get; set; }
        [DisplayName("Region")]
        public int? RegionId { get; set; }
        [NotMapped, Required, MinLength(1), DisplayName("Districts")]
        public List<int> DistrictIds { get; set; }
        public List<DatedOptionVm> Districts { get; set; }
    }

    public class AddRegistrationPlanEnumerationAreas
    {
        [DisplayName("Name"), Required]
        public string Name { get; set; }
        [DisplayName("Proposed No of Data Collection Teams"), Required]
        public int ProposedNoOfDataCollectionTeams { get; set; }
        //[DisplayName("Proposed No of QA Teams"), Required]
        //public int ProposedNoOfQATeams { get; set; }
        [DisplayName("Estimated Household Population"), Required]
        public int EstimatedPopulation { get; set; }
        [DisplayName("Start Date"), Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? StartDate { get; set; } = null;
        [DisplayName("End Date"), Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? EndDate { get; set; } = null;

        [DisplayName("Outreach Start Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? OutreachStartDate { get; set; } = null;
        [DisplayName("Outreach End Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? OutreachEndDate { get; set; } = null;

        [DisplayName("Security Status")]
        public int? SecurityStatusId { get; set; }
        [NotMapped, Required, MinLength(1), DisplayName("Communities")]
        public List<int> ClusterCommunityIds { get; set; } = new List<int>();
        [NotMapped]
        public RegistrationPlanDistrict RegistrationPlanDistrict { get; set; }
    }

    public class EditEnumerationArea
    {
        [DisplayName("Proposed No of Data Collection Teams"), Required]
        public int? ProposedNoOfDataCollectionTeams { get; set; }
        [DisplayName("Estimated Population"), Required]
        public int? EstimatedPopulation { get; set; }
        [DisplayName("Name"), Required]
        public string Name { get; set; }
        [DisplayName("Registration Start Date"), Required]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? StartDate { get; set; } = null;
        [DisplayName("Registration End Date"), Required]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? EndDate { get; set; } = null;

        [DisplayName("Outreach Start Date"), Required]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? OutreachStartDate { get; set; } = null;
        [DisplayName("Outreach End Date"), Required]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? OutreachEndDate { get; set; } = null;

        [NotMapped]
        public EnumerationArea EnumerationArea { get; set; }
    }

    public class EditQAEnumerationArea
    {


        [DisplayName("Proposed No of QA Teams"), Required]
        public int? ProposedNoOfQATeams { get; set; }


        [DisplayName("QA Start Date"), Required]
        public DateTime? QAStartDate { get; set; } = null;
        [DisplayName("QA End Date"), Required]
        public DateTime? QAEndDate { get; set; } = null;


        [NotMapped]
        public EnumerationArea EnumerationArea { get; set; }

        [DisplayName("QA Outreach Start Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? QAOutreachStartDate { get; set; } = null;
        [DisplayName("QA Outreach End Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? QAOutreachEndDate { get; set; } = null;
    }

    public class EditEnumerationAreaSecurityStatus
    {
        [DisplayName("Security Status")]
        public int? SecurityStatusId { get; set; }
        public EnumerationArea EnumerationArea { get; set; }
    }

    public class EnumerationAreasListVm : PagerFields
    {
        public int Id { get; set; }
        public IPagedList<EnumerationAreasView> EnumerationAreas { get; set; }
        public RegistrationPlanDistrict RegistrationPlanDistrict { get; set; }

        [DisplayName("Community Name")]
        public string CommunityName { get; set; }

        [DisplayName("State")]
        public int? StateId { get; set; }

        [DisplayName("Region")]
        public int? RegionId { get; set; }

        [DisplayName("District")]
        public int? DistrictId { get; set; }
        public int TotalCommunitiesCovered { get; set; }
        public int TotalCommunitiesInDistrict { get; set; }
    }


    public class AddEnumerationAreasSecurityListVm : PagerReportField
    {
        [Required, MinLength(1), DisplayName("Selected Enumerators")]
        public List<int> SelectedRecordIds { get; set; }
        public IPagedList<EnumerationAreasView> EnumerationAreas { get; set; }
        public RegistrationPlan RegistrationPlan { get; set; }

        [DisplayName("Community Name")]
        public string CommunityName { get; set; }

        [DisplayName("State")]
        public int? StateId { get; set; }

        [DisplayName("Region")]
        public int? RegionId { get; set; }

        [DisplayName("District")]
        public int? DistrictId { get; set; }
        public int TotalCommunitiesCovered { get; set; }
        public int TotalCommunitiesInDistrict { get; set; }
    }

    public class EnumerationAreasSecurityListVm : PagerFields
    {
        [Required, MinLength(1), DisplayName("Selected Enumerators")]
        public List<int> SelectedRecordIds { get; set; }
        public IPagedList<EnumerationAreasView> EnumerationAreas { get; set; }
        public RegistrationPlan RegistrationPlan { get; set; }

        public string actionid { get; set; }

        [DisplayName("Community Name")]
        public string CommunityName { get; set; }

        [DisplayName("State")]
        public int? StateId { get; set; }

        [DisplayName("Region")]
        public int? RegionId { get; set; }

        [DisplayName("District")]
        public int? DistrictId { get; set; }
        public int TotalCommunitiesCovered { get; set; }
        public int TotalCommunitiesInDistrict { get; set; }
    }

    public class CreateClusterVm
    {
        [DisplayName("Cluster Name"), Required]
        public string ClusterName { get; set; }

        [DisplayName("Cluster Household Population"), Required]
        public int ClusterHouseholdPolution { get; set; }

        [NotMapped, Required, MinLength(1), DisplayName("States")]
        public List<int> StateIds { get; set; }

        [NotMapped, DisplayName("Regions")]
        public List<int> RegionIds { get; set; }

        [NotMapped, MinLength(1), DisplayName("Districts")]
        public List<int> DistrictIds { get; set; }
        [NotMapped, MinLength(1), DisplayName("Communities")]
        public List<int> CommunityIds { get; set; }
    }

    public class ClusterListVm : PagerFields
    {
        [DisplayName("Cluster Name")]
        public string ClusterName { get; set; }
        public IPagedList<ClusterView> Clusters { get; set; }
    }
    public class ClusterViewVm : PagerFields
    {
        public List<ClusterStateView> States { get; set; }
        public ClusterView Cluster { get; set; }
        public int ClusterHHPpn { get; set; }
    }

    public class ClusterDistrictsListVm : PagerFields
    {
        public Cluster Cluster { get; set; }
        [DisplayName("District Name")]
        public string DistrictName { get; set; }
        [DisplayName("State")]
        public int? StateId { get; set; }
        [DisplayName("Region")]
        public int? RegionId { get; set; }
        [DisplayName("Cluster Name")]
        public IPagedList<ClusterDistrictsView> ClusterDistricts { get; set; }
    }

    public class EditClusterVm
    {
        [NotMapped]
        public int ClusterId { get; set; }
        [DisplayName("Cluster Name")]
        public string ClusterName { get; set; }

        [DisplayName("Status")]
        public int StatusId { get; set; }

        [DisplayName("Cluster Household Population")]
        public int ClusterHouseholdPolution { get; set; }
    }

    public class ClusterCommunitiesListVm : PagerFields
    {
        public Cluster Cluster { get; set; }
        [DisplayName("Community Name")]
        public string CommunityName { get; set; }
        [DisplayName("State")]
        public int? StateId { get; set; }
        [DisplayName("Region")]
        public int? RegionId { get; set; }
        [DisplayName("District")]
        public int? DistrictId { get; set; }
        public IPagedList<ClusterCommunity> ClusterCommunities { get; set; }
    }

    public class AddClusterCommunitiesVm
    {
        public int ClusterId { get; set; }
        [Required, MinLength(1), DisplayName("States")]
        public List<int> StateIds { get; set; }
        [Required, MinLength(1), DisplayName("Regions")]
        public List<int> RegionIds { get; set; }
        [Required, MinLength(1), DisplayName("Districts")]
        public List<int> DistrictIds { get; set; }
        [Required, MinLength(1), DisplayName("Communities")]
        public List<int> CommunityIds { get; set; }
    }

    public class EditClusterCommunityVm
    {
        public int ClusterId { get; set; }
        [DisplayName("Status")]
        public int StatusId { get; set; }
    }

    public class AssignPartnerToEnumerationAreaVm
    {
        [DisplayName("States"), Required, MinLength(1)]
        public List<int> StateIds { get; set; }
        [DisplayName("Data Collection Service Provider"), Required]
        public int PartnerId { get; set; }
        public int RegistrationPlanId { get; set; }
    }

    public class EditPlanStateVm
    {
        public RegistrationPlanState RegistrationPlanState { get; set; }
        [DisplayName("Start Date"), Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime StartDate { get; set; }
        [DisplayName("End Date"), Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime EndDate { get; set; }
        [DisplayName("Data Collection Service Provider")]
        public int? PartnerId { get; set; }
        [DisplayName("Quality Assurance Service Provider")]
        public int? QAPartnerId { get; set; }
        [DisplayName("Status"), Required]
        public int StatusId { get; set; }
    }

    public class EditPlanClusterVm
    {
        public RegistrationPlanCluster RegistrationPlanCluster { get; set; }
        [DisplayName("Start Date"), Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime StartDate { get; set; }
        [DisplayName("End Date"), Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime EndDate { get; set; }
        [DisplayName("Status"), Required]

        public int StatusId { get; set; }
    }

    public class EditPlanDistrictVm
    {
        [NotMapped]
        public RegistrationPlanDistrict RegistrationPlanDistrict { get; set; }
        [DisplayName("Start Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? StartDate { get; set; } = null;
        [DisplayName("End Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? EndDate { get; set; } = null;
        [DisplayName("Status")]
        public int? StatusId { get; set; }

        public int? ApprovalId { get; set; }

        [DisplayName("Household Population")]
        public int? HouseholdPopulation { get; set; }
        [DisplayName("Start Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ProposedStartDate { get; set; } = null;
        [DisplayName("End Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ProposedEndDate { get; set; } = null;

        [DisplayName("Household Population")]
        public int? ProposedHouseholdPopulation { get; set; }

        [DisplayName("Comments")]
        public string Comments { get; set; }
        
    }


    public class ApprovePlanDistrictVm
    {
        [NotMapped]
        public RegistrationPlanDistrict RegistrationPlanDistrict { get; set; }
        [NotMapped]
        public DistrictPlanChange DistrictPlanChange { get; set; }

        [DisplayName("Status")]
        public int StatusId { get; set; }
        [DisplayName("Approve")]
        public int ApprovalId { get; set; }

        [DisplayName("Household Population")]
        public int? HouseholdPopulation { get; set; }

        [DisplayName("Approval Comments")]
        public string Comments { get; set; }

    }

    public class EditQAPlanDistrictVm
    {
        [NotMapped]
        public RegistrationPlanDistrict RegistrationPlanDistrict { get; set; }
        [DisplayName("QA Start Date")]
        public DateTime? QAStartDate { get; set; }
        [DisplayName("QA End Date")]
        public DateTime? QAEndDate { get; set; }
        [DisplayName("Proposed QA Start Date")]
        public DateTime? ProposedQAStartDate { get; set; }
        [DisplayName("Proposed QA End Date")]
        public DateTime? ProposedQAEndDate { get; set; }
        [DisplayName("Status")]
        public int? StatusId { get; set; }

        [DisplayName("QA Household Sample")]
        public int? QAHouseholdSample { get; set; }
        public DateTime EndDate { get; set; }
       

    }

    public class AddEnumerationAreaCommunity
    {
        [Required, DisplayName("Communities"), MinLength(1)]
        public List<int> ClusterCommunityIds { get; set; }
        public int EnumerationAreaId { get; set; }
    }

    public class EditEnumerationAreaCommunity
    {
        [DisplayName("Status"), Required]
        public int StatusId { get; set; }
        [NotMapped]
        public EnumerationAreaCommunity EnumerationAreaCommunity { get; set; }
    }

    public class CloseEnumerationAreaVm
    {
        [NotMapped]
        [JsonIgnore]
        public EnumerationArea EnumerationArea { get; set; }
        public int EnumerationAreaId { get; set; }
        [DisplayName("Estimated Population")]
        public int EstimatedPopulation { get; set; }
        [DisplayName("Surveyed Population (Members)")]
        public int TotalHouseholdMembersRegistered { get; set; }
        [DisplayName("Surveyed Households")]
        public int TotalHouseholdsRegistered { get; set; }
        [Required, DisplayName("Supervisor Full Name")]
        public int SupervisorId { get; set; }
        [DisplayName("First Name"), Required]
        public string VillageCommitteeHeadFirstName { get; set; }
        [DisplayName("Second Name"), Required]
        public string VillageCommitteeHeadSecondName { get; set; }
        [DisplayName("Third Name")]
        public string VillageCommitteeHeadThirdName { get; set; }
        [DisplayName("Fourth Name")]
        public string VillageCommitteeHeadFourthName { get; set; }
        [DisplayName("ID Number")]
        [RegularExpression(@"^\d{14}$", ErrorMessage = "ID number must be exactly 14 digits.")]
        public string VillageCommitteeHeadIdNumber { get; set; }
        [DisplayName("Phone Number")]
        [RegularExpression(@"^\d{9}$", ErrorMessage = "Phone number must be 9 digits excluding country code, with no spaces or letters.")]
        public string VillageCommitteeHeadPhoneNumber { get; set; }
        [Required(ErrorMessage = "Supervisor must agree before submitting.")]
        [JsonIgnore]
        public bool SupervisorCertification { get; set; }
        [Required(ErrorMessage = "Village Committee Head must agree before submitting.")]
        public bool VillageCommitteeHeadCertification { get; set; }
        public string UserId { get; set; }
        }
}
