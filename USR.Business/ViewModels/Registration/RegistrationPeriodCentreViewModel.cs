using System.ComponentModel;
using USR.Business.Models;

namespace USR.ViewModels.Registration
{
    public class RegistrationPeriodCentreViewModel
    {
        public int Id { get; set; }
        [DisplayName("Registration Plan")]
        public int RegistrationPeriodId { get; set; }
        public RegistrationPeriod RegistrationPeriod { get; set; }
        [DisplayName("Registration Point")]
        public int RegistrationCentreId { get; set; }
        public RegistrationCentre RegistrationCentre { get; set; }

        [DisplayName("Target no. of households to be registered")]
        public int Target { get; set; }
    }


}