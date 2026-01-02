using System.ComponentModel;

namespace  USR.ViewModels.RegApi
{
    public class RegistrationPeriodCentresVM
    {
        public int Id { get; set; }
        [DisplayName("Registration Plan")]
        public int PeriodId { get; set; }

        [DisplayName("Registration Point")]
        public int CentreId { get; set; }

        [DisplayName("Target no. of households to be registered")]
        public int Target { get; set; }
    }
}
