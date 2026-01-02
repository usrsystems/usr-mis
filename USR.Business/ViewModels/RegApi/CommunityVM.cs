using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.ViewModels.RegApi
{
    public class CommunityVM
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int? DesignationId { get; set; }
        public int DistrictId { get; set; }
    }
}
