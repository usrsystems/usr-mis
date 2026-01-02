using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class VariabilityVariable
    {

        public int Id { get; set; }

        [DisplayName("Variable Code")]

        public string Code { get; set; }

        [DisplayName("Variable Name")]
        public string Name { get; set; }


        [DisplayName("Created By")]
        public string CreatedById { get; set; }

        public ApplicationUser CreatedBy { get; set; }

        [DisplayName("Created On")]

        public DateTime CreatedOn { get; set; }

        [DisplayName("Comparison Type")]

        public int ComparisonTypeId { get; set; }

        public SystemCodeDetail ComparisonType { get; set; }

        [DisplayName("Target Type")]

        public int TargetTypeId { get; set; }

        public SystemCodeDetail TargetType { get; set; }

        [DisplayName("Status")]

        public int StatusId { get; set; }

        public SystemCodeDetail Status { get; set; }
    }

    public class VariabilityCheckHeader
    {
        public int Id { get; set; }

        public int DistrictId { get; set; }

        public District District { get; set; }

        public decimal Variance { get; set; }

        public int StatusId { get; set; }

        public SystemCodeDetail Status { get; set; }

        public int? ActionId { get; set; }

        public SystemCodeDetail Action { get; set; }

        public string CreatedById { get; set; }

        public ApplicationUser CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; }

        public string ApprovedById { get; set; }

        public ApplicationUser ApprovedBy { get; set; }

        public DateTime? ApprovedOn { get; set; }

        public string ActionedById { get; set; }

        public string ApprovalComments { get; set; }

        public ApplicationUser ActionedBy { get; set; }

        public DateTime? ActionedOn { get; set; }

        public string ActionComments { get; set; }

        public int SampleHeaderId { get; set; }

        public ThirdPartySampleHeader SampleHeader { get; set; }

    }

    public class VariabilityCheckDetail
    {
        public int Id { get; set; }

        public int HeaderId { get; set; }

        public VariabilityCheckHeader Header { get; set; }

        public int HouseholdId { get; set; }

        public Household Household { get; set; }

        public decimal Variance { get; set; }

        public int? ActionId { get; set; }

        public SystemCodeDetail Action { get; set; }
    }
    public class VariabilityVariablesResult
    {
        public int Id { get; set; }

        public int HeaderId { get; set; }

        public VariabilityCheckHeader Header { get; set; }

        public int VariableId { get; set; }

        public VariabilityVariable Variable { get; set; }

        public int HouseholdId { get; set; }

        public Household Household { get; set; }

        public int MismatchResult { get; set; }
    }
}
