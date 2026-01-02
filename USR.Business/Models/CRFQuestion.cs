using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class CRFQuestion: ModifyFields
    {
        public int Id { get; set; }

        [DisplayName("Question Code")]
        public string QuestionCode { get; set; }

        [DisplayName("Question Name")]
        public string QuestionName { get; set; }

        [DisplayName("Question Type")]
        public int QuestionTypeId { get; set; }

        public SystemCodeDetail QuestionType { get; set; }


        [DisplayName("Response Option")]
        public int? ResponseOptionId { get; set; }

        public SystemCode ResponseOption { get; set; }


        [DisplayName("Database Field Name")]
        public string DatabaseColumn { get; set; }

        [DisplayName("Is Active")]
        public bool IsActive { get; set; }

        [DisplayName("Is Randomizable")]
        public bool IsRandomizable { get; set; }

        [DisplayName("Skip To Question")]
        public int? ParentQuestionId { get; set; }
        public CRFQuestion ParentQuestion { get; set; }

        [DisplayName("Question Target")]
        public int QuestionTargetId { get; set; }
        public SystemCodeDetail QuestionTarget { get; set; }
    }
    public class SurveyVerificationForm :CreateFields
    {
        public int Id { get; set; }

        [DisplayName("Household")]
        public int HouseholdId { get; set; }

        public Household Household { get; set; }

        [DisplayName("Enumerator")]
        public int EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }
    }

    public class SurveyVerificationResponse : CreateFields
    {
        public int Id { get; set; }

        [DisplayName("Household Form")]
        public int HouseholdFormId { get; set; }
        public SurveyVerificationForm HouseholdForm { get; set; }

        [DisplayName("Question")]
        public int QuestionId { get; set; }
        public CRFQuestion Question { get; set; }

        [DisplayName("Response Value")]
        public string ResponseValue { get; set; }
    }
}
