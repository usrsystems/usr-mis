using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using USR.Business.Models;

namespace USR.ViewModels.Registration
{
    public class RegistrationPeriodViewModel : ModifyFields
    {
        public int Id { get; set; }
        [DisplayName("Start Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime StartDate { get; set; }

        [DisplayName("End Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime EndDate { get; set; }

        public int StatusId { get; set; }
        public SystemCodeDetail Status { get; set; }
    }
}