using System;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using USR.Business.Models;
using System.Collections.Generic;
using USR.Api.ViewModels;

namespace USR.ViewModels.MobileApp
{
	public class HouseholdViewModel
	{
        public int Id { get; set; }

        public string UniqueId { get; set; }

        public string Srn { get; set; }

        public int RegistrationPeriodId { get; set; }

        public int RegistrationCentreId { get; set; }

        public string VillageId { get; set; }

        public int? IdentityTypeId { get; set; }

        public int? CommunityId { get; set; }

        public string IdentityNumber { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string OtherNames { get; set; }

        public string CreatedById { get; set; }

        public string MotherFirstName { get; set; }

        public string MotherMiddleName { get; set; }

        public string MotherLastName { get; set; }

        public string MotherOtherNames { get; set; }

        public int IsApplicantHeadId { get; set; }

        public int? IsApplicantHHMemberId { get; set; }

        public string PhoneNumber { get; set; }

        public string MainPhoneNumber { get; set; }

        public int? PhoneOwnershipId { get; set; }

        public int? AlternatePhoneOwnershipId { get; set; }

        public string OtherPhoneNumber { get; set; }

        public string AlternativePhoneNumber { get; set; }

        public int? HasAlternatePhoneId { get; set; }

        public int? ResideInCommunityId { get; set; }

        public int? CommunityResidenceDurationId { get; set; }

        public string ApplicantRelationship { get; set; }

        public string Address { get; set; }

        public string GpsLongitude { get; set; }

        public string GpsLatitude { get; set; }

        public int? SurveyConsentedId { get; set; }

        public int DistrictId { get; set; }

        public int? StateId { get; set; }

        public int? RegionId { get; set; }

        public string SurveyLocation { get; set; }

        public DateTime? SurveyDate { get; set; }

        public int? NumberOfHouseholdMembers { get; set; }

        public DateTime SurveyDisplayDate { get; set; }

        public bool IsActive { get; set; }

        public int? StatusId { get; set; }

        public int? RejectionReasonId { get; set; }

        public string OtherRejectionReason { get; set; }

        public string ApprovalNotes { get; set; }

        public string EnumeratorComments { get; set; }

        public string SupervisorComments { get; set; }

        public int? EnumeratorId { get; set; }

        public DateTime StartTime { get; set; }

        public int? TypeId { get; set; }

        public int? FailedCount { get; set; }

        public TimeSpan? RegistrationTimeSpan { get; set; }

        public int? MembersCount { get; set; }

        public int? ApplicantId { get; set; }

        public string IdentificationPhoto { get; set; }

        public string CountryCode { get; set; }

        public string OtherCountryCode { get; set; }

       public int? SupervisorId { get; set; }

       public DateTime? SupervisedOn { get; set; }
     
        public string ApplicantFullName { get; set; }

        public HouseholdCharacteristic HouseholdCharacteristics { get; set; }
        public List<HouseholdIncome> HouseholdIncomes { get; set; }
        public List<HouseholdAsset> HouseholdAssets { get; set; }
        public List<HouseholdMonthAway> HouseholdMonthAways { get; set; }
        public List<HouseholdMember> HouseholdMembers { get; set; }
        public HouseholdService HouseholdServices { get; set; }

    }
}
