using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.ViewModels
{
    public class RandomCRFQuestionViewModel : PagerFields
    {
        public int Id { get; set; }

        [DisplayName("Question Code")]
        public string QuestionCode { get; set; }

        [DisplayName("Question Name")]
        public string QuestionName { get; set; }

        [DisplayName("Question Type")]
        public int QuestionTypeId { get; set; }

        [DisplayName("Response Option")]
        public int? ResponseOptionId { get; set; }

        [DisplayName("Database Field Name")]
        public string DatabaseColumn { get; set; }

        [DisplayName("Is Active")]
        public bool IsActive { get; set; }

        [DisplayName("Is Randomizable")]
        public bool IsRandomizable { get; set; }

        [DisplayName("Skip To Question")]
        public int? ParentQuestionId { get; set; }

        [DisplayName("Question Target")]
        public int QuestionTargetId { get; set; }

        public CRFQuestion CRFQuestion { get; set; }
        public IPagedList<CRFQuestion> CRFQuestions { get; set; }
    }
}
