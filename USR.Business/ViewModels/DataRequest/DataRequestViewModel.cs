using Azure;
using DbLocalizationProvider.Abstractions;
using Microsoft.Extensions.FileSystemGlobbing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using USR.Business;
using USR.Business.Models;
using X.PagedList;

namespace USR.ViewModels.DataRequest
{
    // [LocalizedModel]
    public class DataRequestViewModel
    {
        public int Id { get; set; }

        [DisplayName("State")]
        public int? StateId { get; set; }

        [DisplayName("Region")]
        public int? RegionId { get; set; }

        [DisplayName("District")]
        public int? DistrictId { get; set; }

        [DisplayName("Household Head Gender")]
        public int? HeadGender { get; set; }

        [DisplayName("Is Pregnant ")]
        public int? IsPregnantId { get; set; }

        [DisplayName("Is  Lactating")]
        public int? IsLactatingId { get; set; }

        [DisplayName("Type of ID")]
        public int? IdentityTypeId { get; set; }

        public string[] SelectedColumns { get; set; }

        public string SelectedFields { get; set; }

        public string SelectedFilters { get; set; }

        [DisplayName("Sex")] public int? SexId { get; set; }
        public SystemCodeDetail Sex { get; set; }

        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        [DisplayName("Date of birth")]
        public DateTime? DateOfBirth { get; set; }

        [DisplayName("Relationship to head of HH")]
        public int? RelationshipId { get; set; }

        [DisplayName("Mother resides in HH?")]

        public int? IsMotherResidentId { get; set; }

        public SystemCodeDetail IsMotherResident { get; set; }

        [DisplayName("Father resides in HH?")]
        public int? IsFatherResidentId { get; set; }

        public SystemCodeDetail IsFatherResident { get; set; }

        [DisplayName("Marital status")]
        public int? MaritalStatusId { get; set; }

        [DisplayName("Welfare Score")]
        public string WelfareScore { get; set; }
        
        public SystemCodeDetail MaritalStatus { get; set; }

        [DisplayName("Can you write in any language")]
        public int? MemberCanWriteId { get; set; }

        public SystemCodeDetail MemberCanWrite { get; set; }

        [DisplayName("Can read any language")]
        public int? MemberCanReadId { get; set; }
        public SystemCodeDetail MemberCanRead { get; set; }

        [DisplayName("Has member worked for in last 7 days?")]
        public int? HasWorkedInMonthId { get; set; }

        [DisplayName("What was main activity in last 30 days ? ")]
        public int? MonthMainActivityId { get; set; }

        [DisplayName("In what sector did member work during last 30 days? ")]
        public int? SectorId { get; set; }

        [DisplayName("Does your household live in an IDP camp?")]
        public int? IsLivingInIdpCampId { get; set; }

        [DisplayName("Household resides in a host community (i.e. household is a non-IDP household but lives in an areas in which significant numbers of IDPs are concentrated)?")]
        public int? IsNonIdpLivingAroundCampId { get; set; }

        [DisplayName("Is household a returnee?")]
        public int IsHouseholdReturneeId { get; set; }

        [DisplayName("Are there any times during the year, when ALL members of your household move to another living arrangement at the same time?")]
        public int? ChangeLivingArrangementId { get; set; }

        [DisplayName("Households shareing same toilet facility? ")]
        public int? ToiletFacilitySharedBy { get; set; }

        [DisplayName("Number of Rooms in the Household?")]
        public int NumberOfRooms { get; set; }

        [DisplayName("Upload Partner Dataset Document")]
        public string Document { get; set; }

        public int DurableGoodId { get; set; }

        public int TypeOfDurableGood { get; set; }

        public int HasDisabilityId { get; set; }

        public int HasChronicIllnessId { get; set; }

        public int HasReceivedVaccineId { get; set; }

        public int HasHealthInsuranceId { get; set; }

        public int IsMalnutritionedId { get; set; }

        public int IsAttendingSchoolId { get; set; }

        public int CurrentSchoolLevelId { get; set; }

        public int MonthsAway { get; set; }

        public int IsJobSearchingId { get; set; }

        public int HouseTypeId { get; set; }

        public int HouseOwnershipId { get; set; }

        public int IsIdpHouseholdId { get; set; }

        public int WaterSourceId { get; set; }

        public int ElectricitySourceId { get; set; }

        public int EnergySourceId { get; set; }

        public int HasToiletFacilityId { get; set; }

        public int ToiletId { get; set; }

        public int HasLandAccessId { get; set; }

        public int HouseHoldHasDurableGoods { get; set; }

        public int DurableGoods { get; set; }

        public int TotalDurableGoods { get; set; }

        public int LivestockOrPoultry { get; set; }

        public int TotalLiveStock { get; set; }

        [DisplayName("Maximum Household Member Age")]
        public int? Age { get; set; }

        [DisplayName("Source oF Income")]
        public int SourceOfIncomeId { get; set; }

        public int HasLivestockId { get; set; }

        public int LivestockId { get; set; }

        [DisplayName("Data Format")]
        public int DataFormatId { get; set; }

        [DisplayName("Type of Data")]
        public int DataTypeId { get; set; }

        public SystemCodeDetail DataType { get; set; }

        [DisplayName("Remarks")]
        public string Remarks { get; set; }

        [DisplayName("State")]
        public string StateName { get; set; }

        [DisplayName("Region")]
        public string RegionName { get; set; }

        [DisplayName("District ")]
        public string DistrictName { get; set; }

        public string NationalIdNo { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string FourthName { get; set; }

        public string Gender { get; set; }

        public string RelationshiptoHHHead { get; set; }

        public string MotherResidesinHousehold { get; set; }

        public string FatherResidesinHousehold { get; set; }

        public int PrimarySchoolNearbyId { get; set; }

        public int ClinicFrequencyId { get; set; }

        public int QuranicSchoolNearById { get; set; }

        public int HealthFacilityTravelTimeId { get; set; }

        public int HealthFacilityDistance { get; set; }

        [DisplayName("Target Households ")]
        public int? TargetHouseholds { get; set; }

        [DisplayName("SRN ")]
        public string SerialNumber { get; set; }

        [DisplayName("Status")]
        public int StatusId { get; set; }

        [DisplayName("Status Change Remarks")]
        public string StatusChangeRemarks { get; set; }

        public SystemCodeDetail Status { get; set; }

        public Partner Partner { get; set; }

        public string StatesId { get; set; }
        public string DistrictsId { get; set; }
        public string RegionsId { get; set; }
        public string CommunitiesId { get; set; }
        public Models.DataRequest DataRequest { get; set; }

        public List<DataRequestField > DataRequestFields { get; set; }
    }
    public class DataRequestQueryViewModel
    {
        public string PinFL { get; set; }
        public string PassportNo { get; set; }
        public string PassportSeriesId { get; set; }
        public string FirstName { get; set; }
        public string SurName { get; set; }
        public string Patronymic { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}")]
        public DateTime? DateOfBirth { get; set; }
        public string RegionId { get; set; }
        public string DistrictId { get; set; }
        public string LocalityId { get; set; }
        public string pHouse { get; set; }
        public string pFlat { get; set; }
        public string pStreet { get; set; }
        public string ProgrammeId { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}")]
        public DateTime ApplicationDate { get; set; }
        public string StatusId { get; set; }
        public string ApplicationId { get; set; }

    }

    public class DataRequestQueryParamsVm
    {
        public string SelectedColumns { get; set; }
        public string FilterParameters { get; set; }
        public IPagedList<DataRequestQueryViewModel> DataRequestQueryViewModel { get; set; }
    }
    public class DataSharingMatrixVm:ModifyFields
    {
        public int Id { get; set; }

        [DisplayName("Partner Type")]
        public int PartnerTypeId { get; set; }

        public SystemCodeDetail PartnerType { get; set; }

     
        [DisplayName("Data Request Type")]
        public int DataRequestTypeId { get; set; }

        public SystemCodeDetail DataRequestType { get; set; }

        [DisplayName("Data Request Format")]
        public int DataRequestFormatId { get; set; }

        public SystemCodeDetail DataRequestFormat { get; set; }


        [DisplayName("Data Request Format")]
        public List<int> DataFormatIds { get; set; }
    }

    public class DataRequestJsonViewModel
    {
        public int PartnerId { get; set; }
        public int DataFormatId { get; set; }
        public int DataTypeId { get; set; }
        public string Remarks { get; set; }
        public int StatusId { get; set; }
        public int? TargetHouseholds { get; set; }
        public int HouseholdsQueryResults { get; set; }
        public string CreatedById { get; set; }
        public DateTime CreatedOn { get; set; }
        public string[] SelectedColumns { get; set; }
        public List<DataRequestDetail> DataRequestDetails { get; set; }
    }
}