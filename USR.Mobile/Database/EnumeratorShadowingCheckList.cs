using Android.Locations;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Mobile.ViewModels.DataDownload;

namespace USR.Mobile.Database
{
    public class EnumeratorShadowingCheckList
    {
        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }

        public string UniqueId { get; set; }
        public int EnumeratorId { get; set; }

        [Ignore]
        public Enumerator Enumerator { get; set; }
        public string  TrackingNumber { get; set; }

        public int AgreedToProvideInfoId { get; set; }

        public string ReasonForNotAgreeing { get; set; }

        public string InterviewLocation { get; set; }

        public int EnumeratorIntroducedId { get; set; }

        public int ExplainedObjectiveId { get; set; }

        public int AllowedQuestionsId { get; set; }

        public int? AnsweredQuestionsWellId { get; set; }

        public int AppliedHouseholdDefinitionId { get; set; }
        public string HouseholdDefinition { get; set; }

        public int RespondentIsAdultId { get; set; }

        public int RespondentIsHouseholdMemberId { get; set; }

        public int AskedForIDDocumentsId { get; set; }


        public int UsedIDCardsForDataId { get; set; }

        public int AskedAllQuestionsId { get; set; }

        public int EffortToGetPhoneNumberId { get; set; }

        public int AskedLeadingQuestionsId { get; set; }
        public int VerifiedAssetsId { get; set; }
        public int PleasantThroughoutId { get; set; }
        public int RespondentUncomfortableId { get; set; }
        public string ReasonUncomfortable { get; set; }
        public int ReadBiometricConsentScriptId { get; set; }

        public int ProvidedReceiptId { get; set; }

        public int SatisfiedWithDataQualityId { get; set; }

        public decimal InterviewDurationInMinutes { get; set; }

        public int EnumeratorAssessmentRatingId { get; set; }

        public int ExplainedAnotherEnuemratorVisitId { get; set; }

        public string SupervisorComments { get; set; }

        public string GpsLongitude { get; set; }

        public string GpsLatitude { get; set; }

        public string GpsAltitude { get; set; }

        public DateTime ShadowingDate { get; set; }


        private const string delimiter = " ";

        private string haystack;

        [Newtonsoft.Json.JsonIgnore]
        public string Haystack
        {
            get
            {
                if (haystack != null)
                    return haystack;
                var builder = new StringBuilder();
                builder.Append(delimiter);
                builder.Append(Enumerator.FirstName);
                builder.Append(delimiter);
                builder.Append(Enumerator.MiddleName);
                builder.Append(delimiter);
                builder.Append(Enumerator.LastName);
                builder.Append(delimiter);
                builder.Append(Enumerator.FullName);
                builder.Append(delimiter);
                builder.Append(TrackingNumber);
                builder.Append(delimiter);
                haystack = builder.ToString();
                return haystack;
            }
        }
    }
}
