using System.ComponentModel;

namespace  USR.ViewModels.RegApi
{
    public class RegistrationCentresVM
    {
        public int Id { get; set; }

        [DisplayName("Centre Code")] 
        public string Code { get; set; }

        [DisplayName("Centre Name")] 
        public string Name { get; set; }

        [DisplayName("Supervisor")] 
        public int? SupervisorId { get; set; }

        [DisplayName("District Id")] 
        public int? DistrictId { get; set; }

        [DisplayName("Is Active?")] 
        public bool IsActive { get; set; }

        [DisplayName("Community Id")]
        public int? CommunityId { get; set; }
        public int? StateId { get; set; }

    }
}
