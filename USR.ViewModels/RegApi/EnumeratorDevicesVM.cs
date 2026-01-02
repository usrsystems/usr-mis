namespace USR.ViewModels.RegApi
{
    public class EnumeratorDevicesVM
    {
        public int Id { get; set; }
        public int EnumeratorId { get; set; }
        public int DeviceId { get; set; }
        public DateTime IssuedOn { get; set; }
        public DateTime ReturnedOn { get; set; }
        public string Remarks { get; set; }
    }
}
