namespace USR.Business.Models
{
    [LocalizedModel]
    public class State:ModifyFields
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public ICollection<Region> Regions { get; set; }
    }
    [LocalizedModel]
    public class Region : ModifyFields
    {
        public int Id { get; set; }
        public string Code { get; set; }
        [DisplayName("Region State")]
        public string Name { get; set; }
        public string OtherName { get; set; }
        [DisplayName("State")]
        public int? StateId { get; set; }
        public State State { get; set; }
        public string DisplayName => $"{Name}-{State?.Name}";
        public ICollection<District> Districts { get; set; }
    }
    [LocalizedModel]
    public class District 
    {
        public int Id { get; set; }
        public string Code { get; set; }
        [DisplayName("District Name")]
        public string Name { get; set; }
        public string OtherName { get; set; }
        [DisplayName("Region")]
        public int? RegionId { get; set; }
        public Region Region { get; set; }
        public ICollection<Community> Communities { get; set; }
    }
    [LocalizedModel]
    public class County : ModifyFields
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }

        public int StateId { get; set; }
        public State State { get; set; }
    }
    [LocalizedModel]
    public class Town : ModifyFields
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }

        public int CountyId { get; set; }
        public County County { get; set; }
    }
    public class Village : ModifyFields
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }

        public int TownId { get; set; }
        public Town Town { get; set; }
    }

    [LocalizedModel]
    public class Community : ModifyFields
    {
        public int Id { get; set; }
        [DisplayName("Village Code")]
        public string Code { get; set; }
        [DisplayName("Community Name")]
        public string Name { get; set; }

        [DisplayName("Village Type")]
        public int? DesignationId { get; set; }

        [DisplayName("Population")]
        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = false)]
        public int? Population { get; set; }

        public SystemCodeDetail Designation { get; set; }

        [DisplayName("District")]
        public int DistrictId { get; set; }

        public District District { get; set; }
    }
    
    public class IDPCamp : ModifyFields
    {
        public int Id { get; set; }

        [DisplayName("IDP Code")]
        public string Code { get; set; }

        [DisplayName("IDP Name")]
        public string Name { get; set; }

        [DisplayName("District")]
        public int DistrictId { get; set; }

        public District District { get; set; }
    }
}