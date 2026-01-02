using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.Database;

namespace USR.Mobile.ViewModels
{
    public class EnumeratorDeviceStatisticsVM
    {
        public EnumeratorHouseholdsStatistic EnumeratorDeviceHouseholdsStatistics { get; set; }
        public SecurityCheckVM SecurityDetails { get; set; }
    }
    public class SupervisorDeviceStatisticsVM
    {
        public SupervisorHouseholdsStatistic SupervisorDeviceHouseholdsStatistics { get; set; }
        public SecurityCheckVM SecurityDetails { get; set; }
    }
}
