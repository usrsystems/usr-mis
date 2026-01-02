namespace  USR.ViewModels.Registration
{
    [LocalizedModel]
    public class BlackListDeviceViewModel
    {
        public int Id { get; set; }

        [DisplayName("Reason for Blacklisting")]
        public int ReasonForBlackListingId { get; set; }
        public string Remarks { get; set; }
    }

    public class BlackListEnumeratorViewModel
    {
        public int Id { get; set; }
        public string Remarks { get; set; }
    }
}