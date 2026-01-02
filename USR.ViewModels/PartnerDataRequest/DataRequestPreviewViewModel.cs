using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using USR.Business.Models;
using X.PagedList;

namespace USR.ViewModels.PartnerDataRequest
{
    public class DataRequestPreviewViewModel : PagerFields
    {
        public string HouseholdId { get; set; }
        public string SRN { get; set; }
        public string RegistrationCentre { get; set; }
        public string RegistrationPeriod { get; set; }
        public string IdentityType { get; set; }
        public string OtherIdentityType { get; set; }
        public string IdentityNumber { get; set; }
        public string State { get; set; }
        public string Region { get; set; }
        public string District { get; set; }
        public string CommunityName { get; set; }
        public string CommunityId { get; set; }
        public DateTime SurveyDate { get; set; }
        public DateTime RegisteredOn { get; set; }
        public string ApplicantFirstName { get; set; }
        public string ApplicantMiddleName { get; set; }
        public string ApplicantLastName { get; set; }
        public string ApplicantOtherName { get; set; }
        public string ApplicantFullName { get; set; }
        public string MotherFirstName { get; set; }
        public string MotherMiddleName { get; set; }
        public string MotherLastName { get; set; }
        public string MotherOtherNames { get; set; }
        public string PhoneNumber { get; set; }
        public string OtherPhoneNumber { get; set; }
        public string PhoneOwnership { get; set; }
        public string IsApplicantHead { get; set; }
        public string GpsLongitude { get; set; }
        public string GpsLatitude { get; set; }
        public string Address { get; set; }
        public string NoOfMembers { get; set; }
        public string WelfareScore { get; set; }
        public string CRFVersion { get; set; }
        public string SurveyConsented { get; set; }
        public string SurveyLocation { get; set; }
        public string HouseholdStatus { get; set; }
        public DateTime ApprovalDate { get; set; }
        public string HasAlternatePhone { get; set; }
        public string AlternatePhoneOwnership { get; set; }
        public string ResideInCommunity { get; set; }
        public string CommunityResidenceDuration { get; set; }
        public string ScopeId { get; set; }

        public IPagedList<DataRequestPreviewViewModel> DataRequestPreview { get; set; }
    }
}
