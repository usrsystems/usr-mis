using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.ViewModels.Dashboards;

namespace USR.ViewModels.Registration
{
    public class RegistrationClustersDashboardViewModel
    {
        public List<ClustersDashboardView> Clusters { get; set; }
        public List<ThirdPartyClustersDashboardView> ThirdPartyClusters { get; set; }

        [DisplayName("Registration Plan")]
        public int RegistrationPlanId { get; set; }

        public List<DashboardRegistrationsByCluster> RegistrationsByCluster { get; set; }

    }
}
