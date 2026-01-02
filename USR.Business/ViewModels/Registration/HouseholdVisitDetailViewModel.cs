using System.Collections.Generic;
using System.ComponentModel;
using DbLocalizationProvider.Abstractions;
using USR.Business.Models;

namespace USR.ViewModels.Registration
{
    [LocalizedModel]
    public class HouseholdVisitDetailViewModel
    {
        public int Id { get; set; }
        [DisplayName("Select Household to Compare")]
        public int? DuplicateId { get; set; }
        public Household Household { get; set; }
        public HouseholdMember Member { get; set; }
        public List<HouseholdMember> Members { get; set; }

        public HouseholdCharacteristic HouseholdCharacteristic { get; set; }
        [DisplayName("If yes, please indicate the specific months when ALL members of your household move to another living arrangement at the same time?")]
        //[DisplayName("In the year, what are the months when ALL members of your household move to another living arrangement at the same time?")]
        public int? MonthsAwayId { get; set; }
        public List<HouseholdMonthAway> MonthsAway { get; set; }
        public HouseholdIncome HouseholdIncome { get; set; }
        public List<HouseholdIncome> Incomes { get; set; }
        public List<HouseholdAsset> Assets { get; set; }
        public HouseholdService Service { get; set; } 
        public HouseholdRegData HouseholdRegData { get; set; }



        [DisplayName("Status")]
        public int? StatusId { get; set; }

        [DisplayName("Reason")]
        public int? RejectionReasonId { get; set; }
        [DisplayName("Specify the reason")]
        public string OtherRejectionReason { get; set; }
        [DisplayName("Notes")]
        public string Notes { get; set; }

        [DisplayName("Section 1: Applicant Data")]
        public string Section1 { get; set; }
        [DisplayName("Section 2: Household roster")]
        public string Section2 { get; set; }
        [DisplayName("Section 3: Education")]
        public string Section3 { get; set; }
        [DisplayName("Section 4: Health, Nutrition and Disability")]
        public string Section4 { get; set; }
        [DisplayName("Section 5: Employment")]
        public string Section5 { get; set; }
        [DisplayName("Section 6: Housing")]
        public string Section6 { get; set; }
        [DisplayName("Section 7: Household sources of income")]
        public string Section7 { get; set; }
        [DisplayName("Section 8: Households assets (agricultural land, non-agricultural land, real estate, livestock ownership)")]
        public string Section8 { get; set; }
        [DisplayName("Section 9: Access to services")]
        public string Section9 { get; set; }

        [DisplayName("How many of the following type of livestock or poultry does your household currently raise?")]
        public string LiveStock { get; set; }

        [DisplayName("Does any member of your household own the following types of durable goods?")]
        public string DurableGoods { get; set; }

        [DisplayName("Member Serial number")]
        public string MemberSerialNumber { get; set; }
        [DisplayName("FOR CHILDREN UNDER 5")]
        public string ChildUnder5 { get; set; }
        [DisplayName("FOR CHILDREN UNDER 5 AND PREGNANT WOMEN")]
        public string ChildUnder5PW { get; set; }
        [DisplayName("FOR PREGNANT/LACTATING WOMEN")]
        public string Lactating { get; set; }
        [DisplayName("FOR ALL MEMBERS")]
        public string ForAll { get; set; }



    }

    public class HouseholdRegData
    {
        public int Id { get; set; }
        public Household Household { get; set; }
        public HouseholdMember Member { get; set; }
        public List<HouseholdMember> Members { get; set; }
        [DisplayName("In the year, what are the months when ALL members of your household move to another living arrangement at the same time?")]
        public int? MonthsAwayId { get; set; }
        public List<HouseholdMonthAway> MonthsAway { get; set; }
        public HouseholdCharacteristic HouseholdCharacteristic { get; set; }
        public HouseholdIncome HouseholdIncome { get; set; }
        public List<HouseholdIncome> Incomes { get; set; }
        public List<HouseholdAsset> Assets { get; set; }
        public HouseholdService Service { get; set; }
    }
}