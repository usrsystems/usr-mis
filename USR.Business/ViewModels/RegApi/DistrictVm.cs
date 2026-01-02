using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace USR.ViewModels.RegApi
{
    public class DistrictVm
    {
        public int Id { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public string OtherName { get; set; }

        public int? RegionId { get; set; }
    }
}
