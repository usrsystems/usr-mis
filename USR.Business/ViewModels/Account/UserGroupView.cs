using DbLocalizationProvider.Abstractions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System;
using USR.Business.Models;

namespace USR.ViewModels.Account
{
    [LocalizedModel]
    public class UserGroupView
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        [DisplayName("Date Created")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime CreatedOn { get; set; }

        [DisplayName("Created By")]
        public string CreatedBy { get; set; }

        [DisplayName("Date Modified")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ModifiedOn { get; set; }

        [DisplayName("Modified By")]
        public string ModifiedBy { get; set; }

        [DisplayName("Access Level")]
        public string AccessLevel { get; set; }


        [DisplayName("Date Reviewed")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime ReviewedOn { get; set; }

        [DisplayName("Reviewed By")]
        public string ReviewedBy { get; set; }

        [DisplayName("Review In (Days)")]
        public int? RemainingDays { get; set; }
    }
}