namespace USR.ViewModels.ApiModels
{
    public class HouseholdAssetVM
    {
        public int? Id { get; set; }
        public int HouseholdId { get; set; }
        public int AssetId { get; set; }
        public int AssetTypeId { get; set; }
        public int AssetNumber { get; set; }
    }
}
