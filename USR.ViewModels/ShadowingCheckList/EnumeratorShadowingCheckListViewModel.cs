using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.ViewModels.ShadowingCheckList
{
    public class EnumeratorShadowingCheckListViewModel : PagerFields
    {
        public int Id { get; set; }

        [DisplayName("Enumeration Area")]
        public int? EnumerationAreaId { get; set; }

        [DisplayName("Enumerator Name")]
        public string EnumeratorName { get; set; }

        [DisplayName("Enumerator Name")]
        public int? EnumeratorId { get; set; }

        [DisplayName("Role Name")]
        public int RoleId { get; set; }


        [DisplayName("Partner Name")]
        public int? PartnerId { get; set; }

        
        public string UniqueHouseholdId { get; set; }

        [DisplayName("The household representative agreed to provide information?")]
        public int AgreedToProvideInfoId { get; set; }


        [DisplayName("If household did not agree to provide data, what is the reason? ")]
        public string ReasonForNotAgreeing { get; set; }

        [DisplayName("The interview is being conducted at the doorstep of house, inside the house or at a public place away from the house?")]
        public string InterviewLocation { get; set; }


        [DisplayName("Did enumerator introduce him/herself? ")]
        public int EnumeratorIntroducedId { get; set; }

        [DisplayName("Did the enumerator adequately explain the objective of the visit? ")]

        public int ExplainedObjectiveId { get; set; }

        [DisplayName("Did the enumerator allow the household representative to ask questions? ")]
        public int AllowedQuestionsId { get; set; }


        [DisplayName("If yes, did the enumerator answer any such questions well? ")]
        public int? AnsweredQuestionsWellId { get; set; }

        [DisplayName("Did enumerator apply the definition of household before starting the survey? ")]
        public int AppliedHouseholdDefinitionId { get; set; }

        [DisplayName("How enumerator defined the household?")]
        public string HouseholdDefinition { get; set; }


        [DisplayName("Was the respondent an adult? ")]
        public int RespondentIsAdultId { get; set; }

        [DisplayName("Was the respondent part of the household?")]
        public int RespondentIsHouseholdMemberId { get; set; }


        [DisplayName("Did the enumerator ask the household representative and members to provide any identification documents? ")]
        public int AskedForIDDocumentsId { get; set; }

        [DisplayName("Did respondent provide ID cards for data collection?")]
        public int RespondentProvidedIDCardsId { get; set; }

        [DisplayName("Did enumerator use ID cards to collect the information? ")]
        public int UsedIDCardsForDataId { get; set; }

        [DisplayName("Did enumerator ask all the questions?")]
        public int AskedAllQuestionsId { get; set; }

        [DisplayName("Did enumerator make an effort to get mobile phone number of the household member(s)? ")]
        public int EffortToGetPhoneNumberId { get; set; }

        [DisplayName("Did enumerator ask leading questions?")]
        public int AskedLeadingQuestionsId { get; set; }

        [DisplayName("Did enumerator verify household assets?  ")]
        public int VerifiedAssetsId { get; set; }

        [DisplayName("Did enumerator remain pleasant throughout the interview?")]
        public int PleasantThroughoutId { get; set; }

        [DisplayName("Was there a time when respondent did not appear comfortable during the interview?")]
        public int RespondentUncomfortableId { get; set; }

        [DisplayName("If yes, what do you think the reason was? ")]
        public string ReasonUncomfortable { get; set; }

        [DisplayName("Did the Enumerator read the biometrics informed consent script for every household member for which biometrics were obtained? ")]
        public int ReadBiometricConsentScriptId { get; set; }

        [DisplayName("Did enumerator get the thumb print of respondent?")]
        public int CollectedThumbprintId { get; set; }

        [DisplayName("Did enumerator provide a receipt to the respondent?")]
        public int ProvidedReceiptId { get; set; }

        [DisplayName("Are you satisfied with the quality of data collection?")]
        public int SatisfiedWithDataQualityId { get; set; }

        [DisplayName("How much time was taken to conduct the interview?")]
        public decimal InterviewDurationInMinutes { get; set; }

        [DisplayName("What was the assessment of enumerator for this interview? ")]
        public int EnumeratorAssessmentRatingId { get; set; }
        public string SupervisorComments { get; set; }

        [DisplayName("Gps Longitude")]
        public string GpsLongitude { get; set; }

        [DisplayName("Gps Latitude")]
        public string GpsLatitude { get; set; }

        [DisplayName("Gps Altitude")]
        public string GpsAltitude { get; set; }

        [DisplayName("Total Shadowing")]
        public int TotalShadowing { get; set; }


        [DisplayName("Total Households")]
        public int TotalHouseholds { get; set; }

        [DisplayName("Phone Number")]
        public string PhoneNumber { get; set; }


        [DisplayName("Shadowing Date")]

        public DateTime ShadowingDate { get; set; }

        public EnumeratorShadowingCheckList EnumeratorShadowingCheckList { get; set; }

        public ThirdPartyEnumeratorShadowingCheckList QAEnumeratorShadowingCheckList { get; set; }
        public IPagedList<EnumeratorShadowingCheckList> EnumeratorShadowingCheckLists { get; set; }
        public IPagedList<ThirdPartyEnumeratorShadowingCheckList> QAEnumeratorShadowingCheckLists { get; set; }

        public IPagedList<EnumeratorShadowingCheckListView> ShadowingCheckLists { get; set; }

        public Enumerator Enumerator { get; set; }


    }
}
