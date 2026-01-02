using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class EnumerationTeam : ModifyFields
    {
        public int Id { get; set; }

        [DisplayName("Team Name")]
        public string TeamName { get; set; }
        public int PartnerId { get; set; }

        [DisplayName("Service Provider")]
        public Partner Partner { get; set; }
        public ICollection<EnumerationTeamMember> Members { get; set; } = new List<EnumerationTeamMember>();
        public ICollection<EnumerationTeamArea> EnumerationTeamAreas { get; set; } = new List<EnumerationTeamArea>();
    }

    public class EnumerationTeamsView
    {
        public int TeamId { get; set; }
        [DisplayName("Team Name")]
        public string TeamName { get; set; }

        public int StateId { get; set; }
        public int PartnerId { get; set; }

        [DisplayName("Service Provider")]
        public string PartnerName { get; set; }
        public string PartnerTypeCode { get; set; }
        public string PartnerType { get; set; }
        public int? AssignedEnumerationAreaId { get; set; }
        public string SupervisorNames { get; set; }
        public string EnumeratorNames { get; set; }

        public string OutreachOfficerNames { get; set; }

        public int TotalEnumerators { get; set; }

        public int TotalOutreachOfficers { get; set; }

        public int TotalSize { get; set; }


    }


    public class EnumerationTeamMember : ModifyFields
    {
        public int Id { get; set; }
        public int TeamId { get; set; }
        public EnumerationTeam Team { get; set; }
        public int? EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }
        public string ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
        public ICollection<ThirdPartySampleDetail> ThirdPartySampleDetails { get; set; }
    }
}
