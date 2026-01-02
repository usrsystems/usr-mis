using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class RandomSurveyResponse
    {
        public int Id { get; set; }
        public int QuestionId { get; set; }
        public CRFQuestion Question { get; set; }
        public string ResponseValue { get; set; }
        public int HouseholdId { get; set; }
        public Household Household { get; set; }
        public DateTime CreatedOn { get; set; }
    }

    public class ThirdPartyRandomSurveyResponse
    {
        public int Id { get; set; }
        public int QuestionId { get; set; }
        public CRFQuestion Question { get; set; }
        public string ResponseValue { get; set; }
        public int HouseholdId { get; set; }
        public ThirdPartyHousehold Household { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
