using SQLite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Mobile.Database
{
    public class RandomSurveyResponse
    {
        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }
        public int QuestionId { get; set; }
        [Ignore]
        public CRFQuestion Question { get; set; }
        public string ResponseValue { get; set; }
        public int HouseholdId { get; set; }

        public string CorrectValue { get; set; }
        public bool IsAccurate { get; set; }

        [Ignore]
        public Registration Household { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
