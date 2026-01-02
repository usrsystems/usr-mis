namespace  USR.ViewModels.RegApi
{
    public class LoginVM
    {
        public string UserId { get; set; }
        public string Pin { get; set; }
        public string Id { get; set; }
        public string Wsq { get; set; }
        public string Bmp { get; set; }
        public string Iso { get; set; }
        public string SerialNumber { get; set; }
    }
    public class EnumeratorFingerPrintVM
    {
        public int Id { get; set; }
        public int EnumeratorId { get; set; }
        public byte[] Bmp { get; set; }
        public byte[] Iso { get; set; }
        public byte[] Wsq { get; set; }
        public int FingerTypeId { get; set; }
        public SystemCodeDetail FingerType { get; set; }
    }
    public class ResetPasswordVm
    {
        public string UserId { get; set; }
        public string OldPin { get; set; }
        public string NewPin { get; set; }
    }

    public class DeviceLinkageVm
    {
        public string DeviceIMEI { get; set; }
        public string UserName { get; set; }
    }
}
