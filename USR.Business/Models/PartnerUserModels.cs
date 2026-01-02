using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class CreateServiceProviderPartnerVm
    {
        [DisplayName("First Name")]
        public string FirstName { get; set; }
        [DisplayName("Second Name")]
        public string SecondName { get; set; }
        [DisplayName("Third Name")]
        public string ThirdName { get; set; }
        [DisplayName("Fourth Name")]
        public string FourthName { get; set; }
        public string Email { get; set; }
        public string Telephone { get; set; }
        public string IsAdmin { get; set; }
    }
}
