using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class AssignedEnumeratorHousehold: AssignmentFields
    {
         public int Id { get; set; }
        public int EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }
        public int ThirdPartySampleDetailId { get; set; }
        public ThirdPartySampleDetail ThirdPartySampleDetail { get; set; }
        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
    }
}
