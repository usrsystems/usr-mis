using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace USR.ViewModels.RegApi
{
    public class RegistrationPeriodVM
    {
        public int Id { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public int StatusId { get; set; }

        public int Centres { get; set; }
    }
}
