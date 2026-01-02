using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using DbLocalizationProvider.Abstractions;

namespace USR.ViewModels.Reports.Registration {
    public class Detailed {
        public string Srn { get; set; }
        public string Identity_Number { get; set; }
        public string Identity_Type { get; set; }
        public string Applicant_Name { get; set; }
        public string Is_Applicant_Head { get; set; }
        public string Phone_Number { get; set; }
        public string Address { get; set; }
        public string District { get; set; }
        public string Region { get; set; }
        public string State { get; set; }
        public string Registration_Point { get; set; }
        public string Registration_Plan { get; set; }
        public string Survey_Date { get; set; }
        public string Status { get; set; }

    }
}
