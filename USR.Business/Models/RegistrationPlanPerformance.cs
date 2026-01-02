using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class RegistrationPlanPerformance :ModifyFields
    {
        public int  Id { get; set; }

        [DisplayName("Code")]
        public string Code { get; set; }


        [DisplayName("Description")]
        public string Description { get; set; }



        [DisplayName("Color Code")]
        public int  ColorCodeId { get;set; }

        public SystemCodeDetail ColorCode { get; set; }


        [DisplayName("Registration Plan")]
        public int RegistrationPeriodId { get; set; }
        public RegistrationPlan RegistrationPeriod { get; set; }

        [DisplayName("Minimum Value")]
        public string MinValue { get; set; }

        [DisplayName("Maximum Value")]
        public string MaxValue { get; set; }
    }
}
