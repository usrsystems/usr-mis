using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Business.Models
{
    public class EnumeratorShadowingCheckList :ModifyFields
    {
        public int Id { get; set; }
        public int EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }
        public string UniqueHouseholdId { get; set; }

        public int AgreedToProvideInfoId { get; set; }
        public SystemCodeDetail AgreedToProvideInfo { get; set; }

        public string ReasonForNotAgreeing { get; set; }

        public string InterviewLocation { get; set; }

        public int EnumeratorIntroducedId { get; set; }
        public SystemCodeDetail EnumeratorIntroduced { get; set; }

        public int ExplainedObjectiveId { get; set; }
        public SystemCodeDetail ExplainedObjective { get; set; }

        public int AllowedQuestionsId { get; set; }
        public SystemCodeDetail AllowedQuestions { get; set; }

        public int? AnsweredQuestionsWellId { get; set; }
        public SystemCodeDetail AnsweredQuestionsWell { get; set; }

        public int AppliedHouseholdDefinitionId { get; set; }
        public SystemCodeDetail AppliedHouseholdDefinition { get; set; }
        public string HouseholdDefinition { get; set; }

        public int RespondentIsAdultId { get; set; }
        public SystemCodeDetail RespondentIsAdult { get; set; }

        public int RespondentIsHouseholdMemberId { get; set; }
        public SystemCodeDetail RespondentIsHouseholdMember { get; set; }

        public int AskedForIDDocumentsId { get; set; }
        public SystemCodeDetail AskedForIDDocuments { get; set; }

        public int UsedIDCardsForDataId { get; set; }
        public SystemCodeDetail UsedIDCardsForData { get; set; }

        public int AskedAllQuestionsId { get; set; }
        public SystemCodeDetail AskedAllQuestions { get; set; }

        
        public int EffortToGetPhoneNumberId { get; set; }
        public SystemCodeDetail EffortToGetPhoneNumber { get; set; }

        public int AskedLeadingQuestionsId { get; set; }
        public SystemCodeDetail AskedLeadingQuestions { get; set; }

        public int VerifiedAssetsId { get; set; }
        public SystemCodeDetail VerifiedAssets { get; set; }

        public int PleasantThroughoutId { get; set; }
        public SystemCodeDetail PleasantThroughout { get; set; }
        public int RespondentUncomfortableId { get; set; }
        public SystemCodeDetail RespondentUncomfortable { get; set; }
        public string ReasonUncomfortable { get; set; }

        public int ReadBiometricConsentScriptId { get; set; }
        public SystemCodeDetail ReadBiometricConsentScript { get; set; }

        public int ProvidedReceiptId { get; set; }
        public SystemCodeDetail ProvidedReceipt { get; set; }

        public int SatisfiedWithDataQualityId { get; set; }
        public SystemCodeDetail SatisfiedWithDataQuality { get; set; }

        public decimal InterviewDurationInMinutes { get; set; }

        public int EnumeratorAssessmentRatingId { get; set; }
        public SystemCodeDetail EnumeratorAssessmentRating { get; set; }

        public string SupervisorComments { get; set; }

        public string GpsLongitude { get; set; }

        public string GpsLatitude { get; set; }

        public string GpsAltitude { get; set; }

        public DateTime ShadowingDate { get; set; }

        public int ExplainedAnotherEnuemratorVisitId { get; set; }
        public SystemCodeDetail ExplainedAnotherEnuemratorVisit { get; set; }


    }
    public class ThirdPartyEnumeratorShadowingCheckList :ModifyFields
    {
        public int Id { get; set; }
        public int EnumeratorId { get; set; }
        public Enumerator Enumerator { get; set; }
        public string UniqueHouseholdId { get; set; }

        public int AgreedToProvideInfoId { get; set; }
        public SystemCodeDetail AgreedToProvideInfo { get; set; }

        public string ReasonForNotAgreeing { get; set; }

        public string InterviewLocation { get; set; }

        public int EnumeratorIntroducedId { get; set; }
        public SystemCodeDetail EnumeratorIntroduced { get; set; }

        public int ExplainedObjectiveId { get; set; }
        public SystemCodeDetail ExplainedObjective { get; set; }

        public int AllowedQuestionsId { get; set; }
        public SystemCodeDetail AllowedQuestions { get; set; }

        public int? AnsweredQuestionsWellId { get; set; }
        public SystemCodeDetail AnsweredQuestionsWell { get; set; }

        public int AppliedHouseholdDefinitionId { get; set; }
        public SystemCodeDetail AppliedHouseholdDefinition { get; set; }
        public string HouseholdDefinition { get; set; }

        public int RespondentIsAdultId { get; set; }
        public SystemCodeDetail RespondentIsAdult { get; set; }

        public int RespondentIsHouseholdMemberId { get; set; }
        public SystemCodeDetail RespondentIsHouseholdMember { get; set; }

        public int AskedForIDDocumentsId { get; set; }
        public SystemCodeDetail AskedForIDDocuments { get; set; }

        public int UsedIDCardsForDataId { get; set; }
        public SystemCodeDetail UsedIDCardsForData { get; set; }

        public int AskedAllQuestionsId { get; set; }
        public SystemCodeDetail AskedAllQuestions { get; set; }


        public int EffortToGetPhoneNumberId { get; set; }
        public SystemCodeDetail EffortToGetPhoneNumber { get; set; }

        public int AskedLeadingQuestionsId { get; set; }
        public SystemCodeDetail AskedLeadingQuestions { get; set; }

        public int VerifiedAssetsId { get; set; }
        public SystemCodeDetail VerifiedAssets { get; set; }

        public int PleasantThroughoutId { get; set; }
        public SystemCodeDetail PleasantThroughout { get; set; }
        public int RespondentUncomfortableId { get; set; }
        public SystemCodeDetail RespondentUncomfortable { get; set; }
        public string ReasonUncomfortable { get; set; }

        public int ReadBiometricConsentScriptId { get; set; }
        public SystemCodeDetail ReadBiometricConsentScript { get; set; }

        public int ProvidedReceiptId { get; set; }
        public SystemCodeDetail ProvidedReceipt { get; set; }

        public int SatisfiedWithDataQualityId { get; set; }
        public SystemCodeDetail SatisfiedWithDataQuality { get; set; }

        public decimal InterviewDurationInMinutes { get; set; }

        public int EnumeratorAssessmentRatingId { get; set; }
        public SystemCodeDetail EnumeratorAssessmentRating { get; set; }

        public string SupervisorComments { get; set; }

        public string GpsLongitude { get; set; }

        public string GpsLatitude { get; set; }

        public string GpsAltitude { get; set; }

        public DateTime ShadowingDate { get; set; }

        public int ExplainedAnotherEnuemratorVisitId { get; set; }
        public SystemCodeDetail ExplainedAnotherEnuemratorVisit { get; set; }
    }
}
