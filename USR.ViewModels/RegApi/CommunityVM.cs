namespace  USR.ViewModels.RegApi
{
    public class CommunityVM
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int? DesignationId { get; set; }
        public int DistrictId { get; set; }
    }

    public class EnumerationAreaCommunityVM
    {
        public int Id { get; set; }
        public int CommunityId { get; set; }
        public int ClusterCommunityId { get; set; }
        public int EnumerationAreaId { get; set; }
        public int DistrictId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int? DesignationId { get; set; }

    }
}
