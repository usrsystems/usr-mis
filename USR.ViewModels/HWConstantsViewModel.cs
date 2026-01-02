using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Business.Models;
using X.PagedList;

namespace USR.ViewModels
{
    public class HWConstantsViewModel :PagerFields
    {
        [DisplayName("No")]
        public int Id { get; set; }

        [DisplayName("Constant Name")]
        public string Name { get; set; }


        [DisplayName("Constant Description")]
        public string Description { get; set; }

        public SystemCodeDetail PMTParameter { get; set; }

        public IPagedList<HWSConstant> HWSConstants { get; set; }
    }
}
