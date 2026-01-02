using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Business.Models;
using X.PagedList;

namespace USR.ViewModels.Registration
{
    public class RegistrationPlanListVm : PagerFields
    {
        [DisplayName("Plan name")]
        public string PlanName { get; set; }
        public IPagedList<RegistrationPlan> RegistrationPlans { get; set; }
        public IPagedList<RegistrationPlanView> RegistrationPlansWithQADates { get; set; }
        [DisplayName("State")]
        public int? StateId { get; set; }
        [DisplayName("Region")]
        public int? RegionId { get; set; }
        [DisplayName("District")]
        public int? DistrictId { get; set; }
    }

    public class RegistrationPlanListItemVm
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [DisplayName("Start Date")]
        public DateTime StartDate { get; set; }
        [DisplayName("End Date")]
        public DateTime EndDate { get; set; }
        public SystemCodeDetail Status { get; set; }

        // New fields
        [DisplayName("QA Start Date")]
        public DateTime? QAStartDate { get; set; }
        [DisplayName("QA Start Date")]
        public DateTime? QAEndDate { get; set; }
    }

    public class RegistrationPlanDetailsVm
    {
        public int ActiveClustersNo { get; set; }
        public RegistrationPlanView RegistrationPlan { get; set; }
        public List<RegistrationPlanClustersView> PlanClusters { get; set; }
    }

    public class RegistrationPlansPerformanceViewModel : PagerFields
    {
       public int Id { get; set; }


        [DisplayName("Code")]
        public string Code { get; set; }


        [DisplayName("Description")]
        public string Description { get; set; }


        [DisplayName("Color Code")]
        public string ColorCode { get; set; }


        [DisplayName("Registration Plan")]
        public int RegistrationPeriodId { get; set; }
        public RegistrationPlan RegistrationPeriod { get; set; }

        [DisplayName("Minimum Value")]
        public string MinValue { get; set; }

        [DisplayName("Maximum Value")]
        public string MaxValue { get; set; }

        public RegistrationPlanPerformance PlanPerformance { get; set; }

        public IPagedList<RegistrationPlanPerformance> PlanPerformances { get; set; }
    }
}
