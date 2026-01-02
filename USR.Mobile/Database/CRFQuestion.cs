using AutoMapper.Configuration.Annotations;
using SQLite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IgnoreAttribute = SQLite.IgnoreAttribute;

namespace USR.Mobile.Database
{
    public class CRFQuestion
    {
        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }
        public string QuestionCode { get; set; }
        public string QuestionName { get; set; }
        public int QuestionTypeId { get; set; }

        [Ignore]
        public SystemCodeDetail QuestionType { get; set; }

        public int? ResponseOptionId { get; set; }

        [Ignore]
        public List<SystemCodeDetail> ResponseOptions { get; set; }

        public string DatabaseColumn { get; set; }

        public bool IsActive { get; set; }

        public bool IsRandomizable { get; set; }

        public int? SkipQuestionId { get; set; }

        [Ignore]
        public SystemCode ResponseOption { get; set; }

        public int? ParentQuestionId { get; set; }

        [Ignore]
        public CRFQuestion ParentQuestion { get; set; }

        public int QuestionTargetId { get; set; }

        [Ignore]
        public SystemCodeDetail QuestionTarget { get; set; }
    }
}
