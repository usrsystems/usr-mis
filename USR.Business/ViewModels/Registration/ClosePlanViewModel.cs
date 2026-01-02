using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using DbLocalizationProvider.Abstractions;
using USR.Business.Models;

namespace USR.ViewModels.Registration
{
    [LocalizedModel]
    public class ClosePlanViewModel
    {
        public int Id { get; set; }
        public RegistrationPeriod RegistrationPlan { get; set; }
        [DisplayName("Registered")]
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int Registered { get; set; }
        [DisplayName("Awaiting Review")]
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int PendingReview { get; set; }
        [DisplayName("Sorry, plan cannot be closed as there are households awaiting review")]
        public string PendingReviewText { get; set; }
        [Required]
        [DisplayName("Proceed to close registration plan?")]
        public bool Close { get; set; } 
        [DisplayName("Proceed to reopen registration plan?")]
        public bool Open { get; set; }
        public string Notes { get; set; }
    }

    [LocalizedModel]
    public class SynchronizeViewModel
    {
        public int? Id { get; set; }
        public RegistrationPeriod RegistrationPlan { get; set; }
        [DisplayName("Approved Households")]
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int Registered { get; set; }
        public int Rejected { get; set; }

        [DisplayName("Awaiting Review")]
        [DisplayFormat(DataFormatString = "{0:###,##0}")]
        public int AwaitingReview { get; set; }
        public string Notes { get; set; }
    }

}