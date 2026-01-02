using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class HouseholdApprovalEntry
    {
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public Household Household { get; set; }
        public int EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }
        public DateTime ApprovalDate { get; set; }
        public int RejectionReasonId { get; set; }
        public SystemCodeDetail RejectionReason { get; set; }
        public int SupervisorId { get; set; }
        public Enumerator Supervisor { get; set; }
        public int? RejectionResponseId { get; set; }
        public SystemCodeDetail RejectionResponse { get; set; }
        public DateTime ResponseDate { get; set; }
    }

    public class ThirdPartyHouseholdApprovalEntry
    {
        public int Id { get; set; }
        public int HouseholdId { get; set; }
        public ThirdPartyHousehold Household { get; set; }
        public int EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }
        public DateTime ApprovalDate { get; set; }
        public int RejectionReasonId { get; set; }
        public SystemCodeDetail RejectionReason { get; set; }
        public int SupervisorId { get; set; }
        public Enumerator Supervisor { get; set; }
        public int? RejectionResponseId { get; set; }
        public SystemCodeDetail RejectionResponse { get; set; }
        public DateTime ResponseDate { get; set; }
    }
}
