namespace USR.Business.Models
{
    public class UnAssignedDevicesView
    {
        [Display(Name = "ID")]
        public int Id { get; set; }

        [Display(Name = "Display Name")]
        public string DisplayName { get; set; }

        [Display(Name = "Serial Number")]
        public string SerialNumber { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }

        [Display(Name = "Blacklisted")]
        public bool Blacklisted { get; set; }

        [Display(Name = "Type")]
        public int TypeId { get; set; }

        [Display(Name = "Partner")]
        public int PartnerId { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; }

        [Display(Name = "Type")]
        public string Type { get; set; }
    }
}
