using DbLocalizationProvider.Abstractions;

namespace USR.ViewModels.Registration
{
    [LocalizedModel]
    public class BlackListDeviceViewModel
    {
        public int Id { get; set; }
        public string Remarks { get; set; }
    }
}