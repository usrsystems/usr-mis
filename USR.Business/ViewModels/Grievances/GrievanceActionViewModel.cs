using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using DbLocalizationProvider.Abstractions;
using USR.Business.Models;

namespace USR.ViewModels.Grievances
{
    [LocalizedModel]
    public class GrievanceActionViewModel
    {
        public int Id { get; set; }
        public int GrievanceId { get; set; }
        public int ActionTypeId { get; set; }
        [DisplayName("Responsible Person")]
        public string ResponsiblePerson { get; set; }

        [DisplayName("Expected Resolution Date")]
        public DateTime? ExpectedResolutionDate { get; set; }

        [DisplayName("Date Claimant Informed")]
        public DateTime? DateClaimantInformed { get; set; }
        [DisplayName("Document Type")]
        public int? DocumentTypeId { get; set; }
        [DisplayName("Upload Document")]
        public string Document { get; set; }

        [DisplayName("Comment")]
        [DataType(DataType.MultilineText)]
        public string Comment { get; set; }

        [DisplayName("Grievance Task")]
        public int? GrievanceTaskId { get; set; }
        
        [DisplayName("Allocated To")]
        public string AllocatedToId { get; set; }

        [DisplayName("Satisfied?")]
        public int? FeedbackOutcomeId { get; set; }

        [DisplayName("Feedback Date")]
        public DateTime? FeedbackDate { get; set; }

        public Grievance Grievance { get; set; }
        //public Change Change { get; set; }
    }
}
