
namespace  USR.ViewModels.RegApi
{
    public class RegionVm
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string OtherName { get; set; }

        public int? StateId { get; set; }
    }
}