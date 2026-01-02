using SQLite;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace USR.Mobile.Database
{
    public class HouseholdEnrollment
    {
        public int Id { get; set; }
        public int HouseholdId { get; set; }

        [Ignore]
        public RegistrationMember Household { get; set; }

        public int ProgrammeId { get; set; }

        [Ignore]
        public Programme Programme { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime EnrollmentDate { get; set; }
    }
}
