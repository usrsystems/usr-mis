using System.ComponentModel.DataAnnotations;

namespace  USR.ViewModels.Reports.Welfare {
    public class Detailed
    {

        [DisplayFormat(DataFormatString = "{0:##0.##}")]
        public float WelfareScore { get; set; }
        public string Designation { get; set; }
        public string Srn { get; set; }
        public string IdentityNumber { get; set; }
        public string IdentityType { get; set; }
        public string ApplicantName { get; set; }
        public string IsApplicantHead { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string State { get; set; }
        public string Region { get; set; }
        public string District { get; set; }
        public string Community { get; set; }
        public string RegistrationPoint { get; set; }
        public string RegistrationPlan { get; set; }
        public string SurveyDate { get; set; }
        public string Status { get; set; }


    }
    public class MembersDetailed
    {

        [DisplayFormat(DataFormatString = "{0:##0.##}")]
        public float WelfareScore { get; set; }
        public string Designation { get; set; }
        public string Srn { get; set; }
        public string IdentityNumber { get; set; }
        public string IdentityType { get; set; }
        public string ApplicantName { get; set; }
        public string IsApplicantHead { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string State { get; set; }
        public string Region { get; set; }
        public string District { get; set; }
        public string RegistrationPoint { get; set; }
        public string RegistrationPlan { get; set; }
        public string SurveyDate { get; set; }
        public string Status { get; set; }
        public string Sex { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public decimal AgeInMonths { get; set; }
        public decimal AgeInYears { get; set; }
        public decimal CurrentAgeYears { get; set; }
        public decimal CurrentAgeMonths { get; set; }
        public string IsPregnant { get; set; }
        public string IsLactating { get; set; }
        public string IsPregantLactating { get; set; }

    }
}