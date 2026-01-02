using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using DbLocalizationProvider.Abstractions;

namespace USR.ViewModels.Reports.Updates {
    public class Detailed {
       
        public string Update_Type { get; set; }
        public string Status { get; set; }
        public string Created_On { get; set; }
        public string Approved_On { get; set; }
        public string Srn { get; set; }
        public string Applicant_Name { get; set; }
        public string Phone_Number { get; set; }

        public string State { get; set; }
        public string Region { get; set; }
        public string District { get; set; }
    
     

    }
}
