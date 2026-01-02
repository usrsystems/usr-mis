namespace USR.Business.Models
{
    [LocalizedModel]
    public class UserGroupView
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        [DisplayName("Date Created")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime CreatedOn { get; set; }

        [DisplayName("Created By")]
        public string CreatedBy { get; set; }

        [DisplayName("Date Modified")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime? ModifiedOn { get; set; }

        [DisplayName("Modified By")]
        public string ModifiedBy { get; set; }

        [DisplayName("Access Level")]
        public string AccessLevel { get; set; }


        [DisplayName("Date Reviewed")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime ReviewedOn { get; set; }

        [DisplayName("Reviewed By")]
        public string ReviewedBy { get; set; }

        [DisplayName("Review In (Days)")]
        public int? RemainingDays { get; set; }
    }

    public class HouseholdDatarequestView
    {
        public int HouseholdId { get; set; }
        public string SerialNumber { get; set; }
        public double? WelfareScore { get; set; }
        public string ApplicantFirstName { get; set; }
        public string ApplicantMiddleName { get; set; }
        public string ApplicantLastName { get; set; }
        public string ApplicantOtherNames { get; set; }
        public string ApplicantIdentityNumber { get; set; }
        public string ApplicantMotherFirstName { get; set; }
        public string ApplicantMotherMiddleName { get; set; }
        public string ApplicantMotherLastName { get; set; }
        public string ApplicantMotherOtherNames { get; set; }
        public string ApplicantMotherSerialNumber { get; set; }
        public DateTime ApplicantDateOfBirth { get; set; }
        public int? StateId { get; set; }
        public string State { get; set; }
        public int? DistrictId { get; set; }
        public string District { get; set; }
        public string Village { get; set; }
        public int? RegionId { get; set; }
        public string Region { get; set; }

        public int? IdentityTypeId { get; set; }
        public string IdentityType { get; set; }
        public int? SexId { get; set; }
        public string Sex { get; set; }
        public string Address { get; set; }
        public int? RelationshipId { get; set; }
        public string Relationship { get; set; }
        public int? IsMotherResidentId { get; set; }
        public int? IsFatherResidentId { get; set; }
        public int? MemberCanReadId { get; set; }
        public int? MemberCanWriteId { get; set; }
        public int? IsAttendingSchoolId { get; set; }
        public int? IsPregnantId { get; set; }
        public int? HasDisabilityId { get; set; }
        public int? HasReceivedVaccineId { get; set; }
        public int? HasChronicIllnessId { get; set; }
        public int? IsJobSearchingId { get; set; }
        public int? HasHealthInsuranceId { get; set; }
        public int? IsMalnutritionedId { get; set; }
        public int? CurrentSchoolLevelId { get; set; }
        public int? HasWorkedInMonthId { get; set; }
        public int? SectorId { get; set; }
        public int? HouseTypeId { get; set; }
        public int? HouseOwnershipId { get; set; }
        public int? IsIdpHouseholdId { get; set; }
        public int? ToiletFacilitySharedBy { get; set; }
        public int? IsLivingInIdpCampId { get; set; }
        public int? NumberOfRooms { get; set; }
        public int? WaterSourceId { get; set; }
        public int? ElectricitySourceId { get; set; }
        public int? HasToiletFacilityId { get; set; }
        public int? ToiletId { get; set; }
        public int? HasLandAccessId { get; set; }
        public int? HouseHoldRaiseLivestockId { get; set; }
        public string IsMotherResident { get; set; }
        public string MemberCanRead { get; set; }
        public string IsFatherResident { get; set; }
        public string MemberCanWrite { get; set; }
        public string IsAttendingSchool { get; set; }
        public string IsPregnantLactating { get; set; }
        public string HasChronicIllness { get; set; }
        public string HasReceivedVaccine { get; set; }
        public string HasHealthInsurance { get; set; }
        public string IsMalnutritioned { get; set; }
        public string CurrentSchoolLevel { get; set; }
        public string IsJobSearching { get; set; }
        public string HasWorkedInMonth { get; set; }
        public string Sector { get; set; }
        public string HouseType { get; set; }
        public string HouseOwnership { get; set; }
        public string IsIdpHousehold { get; set; }
        public string IsLivingInIdpCamp { get; set; }
        public string ToiletFacilityShared { get; set; }
        public string WaterSource { get; set; }
        public string ElectricitySource { get; set; }
        public string HasToiletFacility { get; set; }
        public string Toilet { get; set; }
        public string HasLandAccess { get; set; }
        public string HouseHoldRaiseLivestock { get; set; }
        public string EnergySource { get; set; }
        public string IsToiletFacilitySharedOther { get; set; }
        public string IsNonIdpLivingAroundCamp { get; set; }
        public string HighestSchoolLevel { get; set; }
        public string HasAttendedSchool { get; set; }
        public string MaritalStatus { get; set; }
        public int? MonthsAway { get; set; }
        public string AnyMemberFish { get; set; }
        public string ChangeLivingArrangement { get; set; }
        public int? EnergySourceId { get; set; }
        public int? IsNonIdpLivingAroundCampId { get; set; }
        public int? AnyMemberFishId { get; set; }
        public string HasDisability { get; set; }
        public string PhoneNumber { get; set; }
        public int? PrimarySchoolNearbyId { get; set; }
        public string PrimarySchoolNearby { get; set; }
        public string HealthFacilityTravelTime { get; set; }
        public int? HealthFacilityTravelTimeId { get; set; }
        public int? QuranicSchoolNearById { get; set; }
        public string QuranicSchoolNearBy { get; set; }
        public int? HealthFacilityDistance { get; set; }
        public int? Age { get; set; }
        public string SourceOfIncome { get; set; }
        public string LivestockOrPoultry { get; set; }
        public string DurableGoods { get; set; }

        public class DataRequestColumns
        {
            public string Srn { get; set; }
            public string FirstName { get; set; }
            public string MiddleName { get; set; }
            public string LastName { get; set; }
            public string Fourthname { get; set; }
            public string IdentityNumber { get; set; }
            public string State { get; set; }
            public string Region { get; set; }
            public string District { get; set; }
            public string IdentityType { get; set; }
            public string Sex { get; set; }
            public DateTime? DateOfBirth { get; set; }
            public string Relationship { get; set; }
            public string IsMotherResident { get; set; }
            public string IsFatherResident { get; set; }
            public string MaritalStatus { get; set; }
            public string MemberCanRead { get; set; }
            public string MemberCanWrite { get; set; }
            public string IsAttendingSchool { get; set; }
            public string IsPregnantLactating { get; set; }
            public string HasDisability { get; set; }
            public string HasChronicIllness { get; set; }
            public string HasReceivedVaccine { get; set; }
            public string HasHealthInsurance { get; set; }
            public string IsMalnutritioned { get; set; }
            public string CurrentSchoolLevel { get; set; }
            public string IsJobSearching { get; set; }
            public string HasWorkedInMonth { get; set; }
            public string MonthMainActivity { get; set; }
            public string Sector { get; set; }
        }


    }

}
