using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.ViewModels.Registration
{
    public class EnumerationAreaTeamsVm
    {
        // Includes Registration Plan and Enumeration Teams
        public EnumerationArea EnumerationArea { get; set; }
        public List<EnumerationTeamsView> AssignedEnumerationTeams { get; set; } = new List<EnumerationTeamsView>();
        // Teams to be removed
        [Required, MinLength(1)]
        public List<int> SelectedRecordIds { get; set; } = new List<int>();
        // DataCollection or QualityAssurance
        public string TeamType { get; set; } = "DataCollection";
        [DisplayName("Current or Past Teams")]
        public int CurrentOrPastTeams { get; set; } = 0; // 0 for current teams, 1 for past ones

        public string TeamName { get; set; }
       
        public int AssignedTeamsNo { get; set; }
        // Teams to be assigned
        
        // DataCollection or QualityAssurance

    }

    public class AvailableEnumerationTeamVm
    {
        public EnumerationTeam EnumerationTeam { get; set; }
        public int MembersNo { get; set; }
        public Enumerator Supervisor { get; set; }
    }

    public class AssignTeamsToEnumerationAreaVm
    {
        // Includes Registration Plan and Enumeration Teams
        public EnumerationArea EnumerationArea { get; set; }
        public string TeamName { get; set; }
        public List<EnumerationTeam> AvailableEnumerationTeams { get; set; } = new List<EnumerationTeam>();
        public int AssignedTeamsNo { get; set; }
        // Teams to be assigned
        public List<int> SelectedRecordIds { get; set; } = new List<int>();
        // DataCollection or QualityAssurance
        public string TeamType { get; set; } = "DataCollection";
    }
    public class PlanEnumerationAreaVm
    {
        [DisplayName("Quality Assurance Service Provider")]
        public int QAPartnerId { get; set; }
        [DisplayName("Estimated Population")]
        public int EstimatedPopulation { get; set; }
        [DisplayName("Proposed Number of Teams")]
        public int ProposedNoOfTeams { get; set; }
        public EnumerationArea EnumerationArea { get; set; }
    }

    public class PastEnumerationTeamsVm : PagerFields
    {
        [DisplayName("Team Name")]
        public string TeamName { get; set; }
        public IPagedList<EnumerationTeamArea> PastAssignments { get; set; }
        public EnumerationArea EnumerationArea { get; set; }
    }

    public class ManageEnumerationAreaTeams : PagerFields
    {
        public IPagedList<EnumerationAreasView> EnumerationAreas { get; set; }
        public RegistrationPlanDistrict RegistrationPlanDistrict { get; set; }
        // DataCollection or QualityAssurance
        public string TeamType { get; set; } = "DataCollection";
    }
}
