using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using DbLocalizationProvider.Abstractions;

namespace USR.ViewModels.Reports.Grievances {
    public class Detailed {
        public string Date_Received { get; set; }
        public string Receiver_Name { get; set; }
        public string Receiver_Address { get; set; }
        public string Receiver_Telephone { get; set; }
        public string Sex { get; set; }
        public string National_ID { get; set; }
        public string Admissibility { get; set; }
        public string Claimant_FullName { get; set; }
        public string Claimant_Address { get; set; }
        public string ClaimantTelephone { get; set; }
        public string Claimant_Gender { get; set; }
        public string Grievance_Category { get; set; }
        public string Grievance_Description { get; set; }
        public string Status { get; set; }
        public string Grievance_Status { get; set; }
        public string State { get; set; }
        public string Region { get; set; }
        public string District { get; set; }
       
        

    }
    
}
