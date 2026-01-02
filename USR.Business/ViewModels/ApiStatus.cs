using System.ComponentModel.DataAnnotations;

namespace USR.ViewModels
{
    public class ApiStatus
    {
        public string Description { get; set; }
        [Display(Name = "Status ID")]
        public int? StatusId { get; set; }
        public string Code { get; set; }
        public string Error { get; set; }
        public string ErrorDescription { get; set; }
    }
}