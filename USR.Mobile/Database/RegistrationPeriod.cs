using SQLite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace USR.Mobile.Database
{
    public class RegistrationPeriod
    {
        [PrimaryKey, AutoIncrement, Unique]
        public int Id { get; set; }

        [DisplayName("Start Date"), DataType(DataType.Text)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime StartDate { get; set; }

        [DisplayName("End Date"), DataType(DataType.Text)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime EndDate { get; set; }

        [DisplayName("Status")]
        public int StatusId { get; set; }

        public int Centres { get; set; }

        public string DisplayName => StartDate.ToString("MM") + " - " + EndDate.ToString("MM yyyy");

    }
}
