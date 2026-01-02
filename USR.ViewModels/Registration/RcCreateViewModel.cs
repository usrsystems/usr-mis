using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using USR.Business.Models;

namespace  USR.ViewModels.Registration
{
    [LocalizedModel]
    public class RcCreateViewModel 
    {
        public int Id { get; set; }

        [DisplayName("Code")] 
        public string Code { get; set; }

        [DisplayName("Name"),Required] 
        public string Name { get; set; }

        [DisplayName("Supervisor")] 
        public int? SupervisorId { get; set; }
        public Enumerator Supervisor { get; set; }
        [DisplayName("State"), Required] 
        public int? StateId { get; set; }

        [DisplayName("Region"), Required] 
        public int? RegionId { get; set; }

        [DisplayName("District"), Required] 
        public int? DistrictId { get; set; }

        [DisplayName("Community"), Required] 
        public int? CommunityId { get; set; }

        [DisplayName("Is Active?")] 
        public bool IsActive { get; set; }

        [DisplayName("Start Date"), Required] 
        public DateTime StartDate { get; set; }

        [DisplayName("End Date"), Required] 
        public DateTime EndDate { get; set; }

    }
}