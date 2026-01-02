using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USR.Business.Migrations
{
    /// <inheritdoc />
    public partial class MovingToPascalCase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "village",
                table: "WfpHouseholds",
                newName: "Village");

            migrationBuilder.RenameColumn(
                name: "state",
                table: "WfpHouseholds",
                newName: "State");

            migrationBuilder.RenameColumn(
                name: "region",
                table: "WfpHouseholds",
                newName: "Region");

            migrationBuilder.RenameColumn(
                name: "key",
                table: "WfpHouseholds",
                newName: "Key");

            migrationBuilder.RenameColumn(
                name: "district",
                table: "WfpHouseholds",
                newName: "District");

            migrationBuilder.RenameColumn(
                name: "sources_of_income_unit_of_land_measure",
                table: "WfpHouseholds",
                newName: "SourcesOfIncomeUnitOfLandMeasure");

            migrationBuilder.RenameColumn(
                name: "sources_of_income_raise_livestock",
                table: "WfpHouseholds",
                newName: "SourcesOfIncomeRaiseLivestock");

            migrationBuilder.RenameColumn(
                name: "sources_of_income_land_tenure",
                table: "WfpHouseholds",
                newName: "SourcesOfIncomeLandTenure");

            migrationBuilder.RenameColumn(
                name: "sources_of_income_hh_own_real_estate",
                table: "WfpHouseholds",
                newName: "SourcesOfIncomeHHOwnRealEstate");

            migrationBuilder.RenameColumn(
                name: "sources_of_income_hh_members_own_non_agric_land",
                table: "WfpHouseholds",
                newName: "SourcesOfIncomeHHMembersOwnNonAgricLand");

            migrationBuilder.RenameColumn(
                name: "sources_of_income_area_agric_land",
                table: "WfpHouseholds",
                newName: "SourcesOfIncomeAreaAgricLand");

            migrationBuilder.RenameColumn(
                name: "sources_of_income_access_to_agric_land",
                table: "WfpHouseholds",
                newName: "SourcesOfIncomeAccessToAgricLand");

            migrationBuilder.RenameColumn(
                name: "serial_no_in_individuals_sheet",
                table: "WfpHouseholds",
                newName: "SerialNoInIndividualsSheet");

            migrationBuilder.RenameColumn(
                name: "registration_date",
                table: "WfpHouseholds",
                newName: "RegistrationDate");

            migrationBuilder.RenameColumn(
                name: "programme_type",
                table: "WfpHouseholds",
                newName: "ProgrammeType");

            migrationBuilder.RenameColumn(
                name: "no_of_members_in_hh",
                table: "WfpHouseholds",
                newName: "NoOfMembersInHH");

            migrationBuilder.RenameColumn(
                name: "mobile_no_alternative",
                table: "WfpHouseholds",
                newName: "MobileNoAlternative");

            migrationBuilder.RenameColumn(
                name: "main_mobile_no",
                table: "WfpHouseholds",
                newName: "MainMobileNo");

            migrationBuilder.RenameColumn(
                name: "livelihood_no_months_hh_head_away",
                table: "WfpHouseholds",
                newName: "LivelihoodNoMonthsHHHeadAway");

            migrationBuilder.RenameColumn(
                name: "livelihood_income_sources",
                table: "WfpHouseholds",
                newName: "LivelihoodIncomeSources");

            migrationBuilder.RenameColumn(
                name: "livelihood_engage_fishing",
                table: "WfpHouseholds",
                newName: "LivelihoodEngageFishing");

            migrationBuilder.RenameColumn(
                name: "housing_toilet_type",
                table: "WfpHouseholds",
                newName: "HousingToiletType");

            migrationBuilder.RenameColumn(
                name: "housing_toilet_shared_with_other_hhs",
                table: "WfpHouseholds",
                newName: "HousingToiletSharedWithOtherHHs");

            migrationBuilder.RenameColumn(
                name: "housing_toilet_present",
                table: "WfpHouseholds",
                newName: "HousingToiletPresent");

            migrationBuilder.RenameColumn(
                name: "housing_rooms",
                table: "WfpHouseholds",
                newName: "HousingRooms");

            migrationBuilder.RenameColumn(
                name: "housing_roof_material",
                table: "WfpHouseholds",
                newName: "HousingRoofMaterial");

            migrationBuilder.RenameColumn(
                name: "housing_no_hh_sharing_toilet",
                table: "WfpHouseholds",
                newName: "HousingNoHHSharingToilet");

            migrationBuilder.RenameColumn(
                name: "housing_movement_months",
                table: "WfpHouseholds",
                newName: "HousingMovementMonths");

            migrationBuilder.RenameColumn(
                name: "housing_members_move",
                table: "WfpHouseholds",
                newName: "HousingMembersMove");

            migrationBuilder.RenameColumn(
                name: "housing_living_arrangement",
                table: "WfpHouseholds",
                newName: "HousingLivingArrangement");

            migrationBuilder.RenameColumn(
                name: "housing_lighting_source",
                table: "WfpHouseholds",
                newName: "HousingLightingSource");

            migrationBuilder.RenameColumn(
                name: "housing_housetype",
                table: "WfpHouseholds",
                newName: "HousingHousetype");

            migrationBuilder.RenameColumn(
                name: "housing_hh_returnee",
                table: "WfpHouseholds",
                newName: "HousingHHReturnee");

            migrationBuilder.RenameColumn(
                name: "housing_hh_in_idp_camp",
                table: "WfpHouseholds",
                newName: "HousingHHInIdpCamp");

            migrationBuilder.RenameColumn(
                name: "housing_hh_in_host_community",
                table: "WfpHouseholds",
                newName: "HousingHHInHostCommunity");

            migrationBuilder.RenameColumn(
                name: "housing_hh_an_idp_household",
                table: "WfpHouseholds",
                newName: "HousingHHAnIdpHousehold");

            migrationBuilder.RenameColumn(
                name: "housing_floor_material",
                table: "WfpHouseholds",
                newName: "HousingFloorMaterial");

            migrationBuilder.RenameColumn(
                name: "housing_energy_cooking",
                table: "WfpHouseholds",
                newName: "HousingEnergyCooking");

            migrationBuilder.RenameColumn(
                name: "housing_drinking_water_source",
                table: "WfpHouseholds",
                newName: "HousingDrinkingWaterSource");

            migrationBuilder.RenameColumn(
                name: "household_name",
                table: "WfpHouseholds",
                newName: "HouseholdName");

            migrationBuilder.RenameColumn(
                name: "household_id",
                table: "WfpHouseholds",
                newName: "HouseholdId");

            migrationBuilder.RenameColumn(
                name: "gps_location_Longitude",
                table: "WfpHouseholds",
                newName: "GpsLocationLongitude");

            migrationBuilder.RenameColumn(
                name: "gps_location_Latitude",
                table: "WfpHouseholds",
                newName: "GpsLocationLatitude");

            migrationBuilder.RenameColumn(
                name: "gps_location_Altitude",
                table: "WfpHouseholds",
                newName: "GpsLocationAltitude");

            migrationBuilder.RenameColumn(
                name: "count_washing_machine",
                table: "WfpHouseholds",
                newName: "CountWashingMachine");

            migrationBuilder.RenameColumn(
                name: "count_truck",
                table: "WfpHouseholds",
                newName: "CountTruck");

            migrationBuilder.RenameColumn(
                name: "count_tractor",
                table: "WfpHouseholds",
                newName: "CountTractor");

            migrationBuilder.RenameColumn(
                name: "count_television",
                table: "WfpHouseholds",
                newName: "CountTelevision");

            migrationBuilder.RenameColumn(
                name: "count_solar_panel",
                table: "WfpHouseholds",
                newName: "CountSolarPanel");

            migrationBuilder.RenameColumn(
                name: "count_satellite_dish",
                table: "WfpHouseholds",
                newName: "CountSatelliteDish");

            migrationBuilder.RenameColumn(
                name: "count_refrigerator",
                table: "WfpHouseholds",
                newName: "CountRefrigerator");

            migrationBuilder.RenameColumn(
                name: "count_motorcycle",
                table: "WfpHouseholds",
                newName: "CountMotorcycle");

            migrationBuilder.RenameColumn(
                name: "count_mini_bus",
                table: "WfpHouseholds",
                newName: "CountMiniBus");

            migrationBuilder.RenameColumn(
                name: "count_horses",
                table: "WfpHouseholds",
                newName: "CountHorses");

            migrationBuilder.RenameColumn(
                name: "count_goats_sheep",
                table: "WfpHouseholds",
                newName: "CountGoatsSheep");

            migrationBuilder.RenameColumn(
                name: "count_generator",
                table: "WfpHouseholds",
                newName: "CountGenerator");

            migrationBuilder.RenameColumn(
                name: "count_gas_stove",
                table: "WfpHouseholds",
                newName: "CountGasStove");

            migrationBuilder.RenameColumn(
                name: "count_electric_stove",
                table: "WfpHouseholds",
                newName: "CountElectricStove");

            migrationBuilder.RenameColumn(
                name: "count_donkeys",
                table: "WfpHouseholds",
                newName: "CountDonkeys");

            migrationBuilder.RenameColumn(
                name: "count_computer_equipment",
                table: "WfpHouseholds",
                newName: "CountComputerEquipment");

            migrationBuilder.RenameColumn(
                name: "count_chikcen",
                table: "WfpHouseholds",
                newName: "CountChicken");

            migrationBuilder.RenameColumn(
                name: "count_charcoal_stove",
                table: "WfpHouseholds",
                newName: "CountCharcoalStove");

            migrationBuilder.RenameColumn(
                name: "count_cattle",
                table: "WfpHouseholds",
                newName: "CountCattle");

            migrationBuilder.RenameColumn(
                name: "count_car",
                table: "WfpHouseholds",
                newName: "CountCar");

            migrationBuilder.RenameColumn(
                name: "count_camels",
                table: "WfpHouseholds",
                newName: "CountCamels");

            migrationBuilder.RenameColumn(
                name: "count_boat_non_monitorized",
                table: "WfpHouseholds",
                newName: "CountBoatNonMonitorized");

            migrationBuilder.RenameColumn(
                name: "count_boat_motorized",
                table: "WfpHouseholds",
                newName: "CountBoatMotorized");

            migrationBuilder.RenameColumn(
                name: "count_air_conditioner",
                table: "WfpHouseholds",
                newName: "CountAirConditioner");

            migrationBuilder.RenameColumn(
                name: "consent_given",
                table: "WfpHouseholds",
                newName: "ConsentGiven");

            migrationBuilder.RenameColumn(
                name: "applicant_is_head",
                table: "WfpHouseholds",
                newName: "ApplicantIsHead");

            migrationBuilder.RenameColumn(
                name: "applicant_data_full_name",
                table: "WfpHouseholds",
                newName: "ApplicantDataFullName");

            migrationBuilder.RenameColumn(
                name: "access_to_services_time_to_reach_health_facility",
                table: "WfpHouseholds",
                newName: "AccessToServicesTimeToReachHealthFacility");

            migrationBuilder.RenameColumn(
                name: "access_to_services_primary_school_quranic",
                table: "WfpHouseholds",
                newName: "AccessToServicesPrimarySchoolQuranic");

            migrationBuilder.RenameColumn(
                name: "access_to_services_primary_school_non_quranic",
                table: "WfpHouseholds",
                newName: "AccessToServicesPrimarySchoolNonQuranic");

            migrationBuilder.RenameColumn(
                name: "access_to_services_freq_mobile_clinic_visits",
                table: "WfpHouseholds",
                newName: "AccessToServicesFreqMobileClinicVisits");

            migrationBuilder.RenameColumn(
                name: "access_to_services_distance_health_facilitykm",
                table: "WfpHouseholds",
                newName: "AccessToServicesDistanceHealthFacilityKm");

            migrationBuilder.RenameColumn(
                name: "vaccination",
                table: "WfpHouseholdMembers",
                newName: "Vaccination");

            migrationBuilder.RenameColumn(
                name: "treatment",
                table: "WfpHouseholdMembers",
                newName: "Treatment");

            migrationBuilder.RenameColumn(
                name: "sex",
                table: "WfpHouseholdMembers",
                newName: "Sex");

            migrationBuilder.RenameColumn(
                name: "schooling",
                table: "WfpHouseholdMembers",
                newName: "Schooling");

            migrationBuilder.RenameColumn(
                name: "relationship",
                table: "WfpHouseholdMembers",
                newName: "Relationship");

            migrationBuilder.RenameColumn(
                name: "malnutrition",
                table: "WfpHouseholdMembers",
                newName: "Malnutrition");

            migrationBuilder.RenameColumn(
                name: "lactating",
                table: "WfpHouseholdMembers",
                newName: "Lactating");

            migrationBuilder.RenameColumn(
                name: "key",
                table: "WfpHouseholdMembers",
                newName: "Key");

            migrationBuilder.RenameColumn(
                name: "disability",
                table: "WfpHouseholdMembers",
                newName: "Disability");

            migrationBuilder.RenameColumn(
                name: "age",
                table: "WfpHouseholdMembers",
                newName: "Age");

            migrationBuilder.RenameColumn(
                name: "worked_last_7days",
                table: "WfpHouseholdMembers",
                newName: "WorkedLast7Days");

            migrationBuilder.RenameColumn(
                name: "willing_to_work_last7_days",
                table: "WfpHouseholdMembers",
                newName: "WillingToWorkLast7Days");

            migrationBuilder.RenameColumn(
                name: "third_member_name",
                table: "WfpHouseholdMembers",
                newName: "ThirdMemberName");

            migrationBuilder.RenameColumn(
                name: "serial_number_mother",
                table: "WfpHouseholdMembers",
                newName: "SerialNumberMother");

            migrationBuilder.RenameColumn(
                name: "serial_number_father",
                table: "WfpHouseholdMembers",
                newName: "SerialNumberFather");

            migrationBuilder.RenameColumn(
                name: "sector_last7days",
                table: "WfpHouseholdMembers",
                newName: "SectorLast7Days");

            migrationBuilder.RenameColumn(
                name: "second_member_name",
                table: "WfpHouseholdMembers",
                newName: "SecondMemberName");

            migrationBuilder.RenameColumn(
                name: "schooled_before",
                table: "WfpHouseholdMembers",
                newName: "SchooledBefore");

            migrationBuilder.RenameColumn(
                name: "pre_natal_care",
                table: "WfpHouseholdMembers",
                newName: "PreNatalCare");

            migrationBuilder.RenameColumn(
                name: "national_id_no",
                table: "WfpHouseholdMembers",
                newName: "NationalIdNo");

            migrationBuilder.RenameColumn(
                name: "mother_resides_in_HH",
                table: "WfpHouseholdMembers",
                newName: "MotherResidesInHH");

            migrationBuilder.RenameColumn(
                name: "mother_alive",
                table: "WfpHouseholdMembers",
                newName: "MotherAlive");

            migrationBuilder.RenameColumn(
                name: "member_serial_no",
                table: "WfpHouseholdMembers",
                newName: "MemberSerialNo");

            migrationBuilder.RenameColumn(
                name: "marital_status",
                table: "WfpHouseholdMembers",
                newName: "MaritalStatus");

            migrationBuilder.RenameColumn(
                name: "main_activity_last7days",
                table: "WfpHouseholdMembers",
                newName: "MainActivityLast7Days");

            migrationBuilder.RenameColumn(
                name: "level_of_schooling",
                table: "WfpHouseholdMembers",
                newName: "LevelOfSchooling");

            migrationBuilder.RenameColumn(
                name: "highest_education",
                table: "WfpHouseholdMembers",
                newName: "HighestEducation");

            migrationBuilder.RenameColumn(
                name: "health_insurance",
                table: "WfpHouseholdMembers",
                newName: "HealthInsurance");

            migrationBuilder.RenameColumn(
                name: "first_member_name",
                table: "WfpHouseholdMembers",
                newName: "FirstMemberName");

            migrationBuilder.RenameColumn(
                name: "father_resides_in_HH",
                table: "WfpHouseholdMembers",
                newName: "FatherResidesInHH");

            migrationBuilder.RenameColumn(
                name: "father_alive",
                table: "WfpHouseholdMembers",
                newName: "FatherAlive");

            migrationBuilder.RenameColumn(
                name: "date_of_birth",
                table: "WfpHouseholdMembers",
                newName: "DateOfBirth");

            migrationBuilder.RenameColumn(
                name: "chronic_illness",
                table: "WfpHouseholdMembers",
                newName: "ChronicIllness");

            migrationBuilder.RenameColumn(
                name: "can_write",
                table: "WfpHouseholdMembers",
                newName: "CanWrite");

            migrationBuilder.RenameColumn(
                name: "can_read",
                table: "WfpHouseholdMembers",
                newName: "CanRead");

            migrationBuilder.RenameColumn(
                name: "village",
                table: "CrfHouseholds",
                newName: "Village");

            migrationBuilder.RenameColumn(
                name: "truck",
                table: "CrfHouseholds",
                newName: "Truck");

            migrationBuilder.RenameColumn(
                name: "tractor",
                table: "CrfHouseholds",
                newName: "Tractor");

            migrationBuilder.RenameColumn(
                name: "television",
                table: "CrfHouseholds",
                newName: "Television");

            migrationBuilder.RenameColumn(
                name: "state",
                table: "CrfHouseholds",
                newName: "State");

            migrationBuilder.RenameColumn(
                name: "refrigerator",
                table: "CrfHouseholds",
                newName: "Refrigerator");

            migrationBuilder.RenameColumn(
                name: "motorcycle",
                table: "CrfHouseholds",
                newName: "Motorcycle");

            migrationBuilder.RenameColumn(
                name: "horses",
                table: "CrfHouseholds",
                newName: "Horses");

            migrationBuilder.RenameColumn(
                name: "generator",
                table: "CrfHouseholds",
                newName: "Generator");

            migrationBuilder.RenameColumn(
                name: "donkeys",
                table: "CrfHouseholds",
                newName: "Donkeys");

            migrationBuilder.RenameColumn(
                name: "district",
                table: "CrfHouseholds",
                newName: "District");

            migrationBuilder.RenameColumn(
                name: "cattle",
                table: "CrfHouseholds",
                newName: "Cattle");

            migrationBuilder.RenameColumn(
                name: "car",
                table: "CrfHouseholds",
                newName: "Car");

            migrationBuilder.RenameColumn(
                name: "camels",
                table: "CrfHouseholds",
                newName: "Camels");

            migrationBuilder.RenameColumn(
                name: "address",
                table: "CrfHouseholds",
                newName: "Address");

            migrationBuilder.RenameColumn(
                name: "washing_machine",
                table: "CrfHouseholds",
                newName: "WashingMachine");

            migrationBuilder.RenameColumn(
                name: "unit_of_land_measure",
                table: "CrfHouseholds",
                newName: "UnitOfLandMeasure");

            migrationBuilder.RenameColumn(
                name: "unique_id_type_other",
                table: "CrfHouseholds",
                newName: "UniqueIdTypeOther");

            migrationBuilder.RenameColumn(
                name: "unique_id_type",
                table: "CrfHouseholds",
                newName: "UniqueIdType");

            migrationBuilder.RenameColumn(
                name: "third_name",
                table: "CrfHouseholds",
                newName: "UniqueIdNo");

            migrationBuilder.RenameColumn(
                name: "state_IDP",
                table: "CrfHouseholds",
                newName: "ThirdName");

            migrationBuilder.RenameColumn(
                name: "solar_panel",
                table: "CrfHouseholds",
                newName: "StateIdp");

            migrationBuilder.RenameColumn(
                name: "serial_no_in_individuals_sheet",
                table: "CrfHouseholds",
                newName: "SolarPanel");

            migrationBuilder.RenameColumn(
                name: "second_name",
                table: "CrfHouseholds",
                newName: "SerialNoInIndividualsSheet");

            migrationBuilder.RenameColumn(
                name: "scope_id",
                table: "CrfHouseholds",
                newName: "SecondName");

            migrationBuilder.RenameColumn(
                name: "satellite_dish",
                table: "CrfHouseholds",
                newName: "ScopeId");

            migrationBuilder.RenameColumn(
                name: "returnee_state",
                table: "CrfHouseholds",
                newName: "SatelliteDish");

            migrationBuilder.RenameColumn(
                name: "returnee_from",
                table: "CrfHouseholds",
                newName: "ReturneeState");

            migrationBuilder.RenameColumn(
                name: "returnee_district",
                table: "CrfHouseholds",
                newName: "ReturneeFrom");

            migrationBuilder.RenameColumn(
                name: "returnee_country_other",
                table: "CrfHouseholds",
                newName: "ReturneeDistrict");

            migrationBuilder.RenameColumn(
                name: "returnee_country",
                table: "CrfHouseholds",
                newName: "ReturneeCountryOther");

            migrationBuilder.RenameColumn(
                name: "resident_period",
                table: "CrfHouseholds",
                newName: "ReturneeCountry");

            migrationBuilder.RenameColumn(
                name: "relationship_of_applicant",
                table: "CrfHouseholds",
                newName: "ResidentPeriod");

            migrationBuilder.RenameColumn(
                name: "registration_date",
                table: "CrfHouseholds",
                newName: "RelationshipOfApplicant");

            migrationBuilder.RenameColumn(
                name: "refugees_country_other",
                table: "CrfHouseholds",
                newName: "RegistrationDate");

            migrationBuilder.RenameColumn(
                name: "refugees_country",
                table: "CrfHouseholds",
                newName: "RefugeesCountryOther");

            migrationBuilder.RenameColumn(
                name: "refugee_status",
                table: "CrfHouseholds",
                newName: "RefugeesCountry");

            migrationBuilder.RenameColumn(
                name: "raise_livestock",
                table: "CrfHouseholds",
                newName: "RefugeeStatus");

            migrationBuilder.RenameColumn(
                name: "programme_recipient_type",
                table: "CrfHouseholds",
                newName: "RaiseLivestock");

            migrationBuilder.RenameColumn(
                name: "onwer_alternative_phone_no",
                table: "CrfHouseholds",
                newName: "ProgrammeRecipientType");

            migrationBuilder.RenameColumn(
                name: "no_of_members_in_hh",
                table: "CrfHouseholds",
                newName: "NoOfMembersInHH");

            migrationBuilder.RenameColumn(
                name: "movement_months",
                table: "CrfHouseholds",
                newName: "ParentKey");

            migrationBuilder.RenameColumn(
                name: "mini_bus",
                table: "CrfHouseholds",
                newName: "OnwerAlternativePhoneNo");

            migrationBuilder.RenameColumn(
                name: "members_move",
                table: "CrfHouseholds",
                newName: "MovementMonths");

            migrationBuilder.RenameColumn(
                name: "main_phone_no_owner",
                table: "CrfHouseholds",
                newName: "MiniBus");

            migrationBuilder.RenameColumn(
                name: "main_phone_no",
                table: "CrfHouseholds",
                newName: "MembersMove");

            migrationBuilder.RenameColumn(
                name: "livelihood_months_hh_head_away",
                table: "CrfHouseholds",
                newName: "MainPhoneNoOwner");

            migrationBuilder.RenameColumn(
                name: "livelihood_main_income_source",
                table: "CrfHouseholds",
                newName: "MainPhoneNo");

            migrationBuilder.RenameColumn(
                name: "livelihood_income_sources_other",
                table: "CrfHouseholds",
                newName: "LivelihoodMonthsHhHeadAway");

            migrationBuilder.RenameColumn(
                name: "livelihood_income_sources",
                table: "CrfHouseholds",
                newName: "LivelihoodMainIncomeSource");

            migrationBuilder.RenameColumn(
                name: "livelihood_engage_fishing",
                table: "CrfHouseholds",
                newName: "LivelihoodIncomeSourcesOther");

            migrationBuilder.RenameColumn(
                name: "land_tenure_other",
                table: "CrfHouseholds",
                newName: "LivelihoodIncomeSources");

            migrationBuilder.RenameColumn(
                name: "land_tenure",
                table: "CrfHouseholds",
                newName: "LivelihoodEngageFishing");

            migrationBuilder.RenameColumn(
                name: "is_household_member",
                table: "CrfHouseholds",
                newName: "LandTenureOther");

            migrationBuilder.RenameColumn(
                name: "is_hh_head",
                table: "CrfHouseholds",
                newName: "LandTenure");

            migrationBuilder.RenameColumn(
                name: "is_a_resident",
                table: "CrfHouseholds",
                newName: "IsHouseholdMember");

            migrationBuilder.RenameColumn(
                name: "housing_toilet_type_other",
                table: "CrfHouseholds",
                newName: "IsHHHead");

            migrationBuilder.RenameColumn(
                name: "housing_toilet_type",
                table: "CrfHouseholds",
                newName: "IsAResident");

            migrationBuilder.RenameColumn(
                name: "housing_toilet_shared_with_other_hhs",
                table: "CrfHouseholds",
                newName: "IdpCamp");

            migrationBuilder.RenameColumn(
                name: "housing_toilet_present",
                table: "CrfHouseholds",
                newName: "HousingToiletTypeOther");

            migrationBuilder.RenameColumn(
                name: "housing_time_to_water_source",
                table: "CrfHouseholds",
                newName: "HousingToiletType");

            migrationBuilder.RenameColumn(
                name: "housing_rooms",
                table: "CrfHouseholds",
                newName: "HousingToiletSharedWithOtherHhs");

            migrationBuilder.RenameColumn(
                name: "housing_roof_material_other",
                table: "CrfHouseholds",
                newName: "HousingToiletPresent");

            migrationBuilder.RenameColumn(
                name: "housing_roof_material",
                table: "CrfHouseholds",
                newName: "HousingTimeToWaterSource");

            migrationBuilder.RenameColumn(
                name: "housing_living_arrangement_other",
                table: "CrfHouseholds",
                newName: "HousingRooms");

            migrationBuilder.RenameColumn(
                name: "housing_living_arrangement",
                table: "CrfHouseholds",
                newName: "HousingRoofMaterialOther");

            migrationBuilder.RenameColumn(
                name: "housing_lighting_source_other",
                table: "CrfHouseholds",
                newName: "HousingRoofMaterial");

            migrationBuilder.RenameColumn(
                name: "housing_lighting_source",
                table: "CrfHouseholds",
                newName: "HousingLivingArrangementOther");

            migrationBuilder.RenameColumn(
                name: "housing_housetype_other",
                table: "CrfHouseholds",
                newName: "HousingLivingArrangement");

            migrationBuilder.RenameColumn(
                name: "housing_housetype",
                table: "CrfHouseholds",
                newName: "HousingLightingSourceOther");

            migrationBuilder.RenameColumn(
                name: "housing_hh_sharing_toilet",
                table: "CrfHouseholds",
                newName: "HousingLightingSource");

            migrationBuilder.RenameColumn(
                name: "housing_floor_material_other",
                table: "CrfHouseholds",
                newName: "HousingHousetypeOther");

            migrationBuilder.RenameColumn(
                name: "housing_floor_material",
                table: "CrfHouseholds",
                newName: "HousingHousetype");

            migrationBuilder.RenameColumn(
                name: "housing_energy_cooking_other",
                table: "CrfHouseholds",
                newName: "HousingHHSharingToilet");

            migrationBuilder.RenameColumn(
                name: "housing_energy_cooking",
                table: "CrfHouseholds",
                newName: "HousingFloorMaterialOther");

            migrationBuilder.RenameColumn(
                name: "housing_drinking_water_source_other",
                table: "CrfHouseholds",
                newName: "HousingFloorMaterial");

            migrationBuilder.RenameColumn(
                name: "housing_drinking_water_source",
                table: "CrfHouseholds",
                newName: "HousingEnergyCookingOther");

            migrationBuilder.RenameColumn(
                name: "hh_returnee",
                table: "CrfHouseholds",
                newName: "HousingEnergyCooking");

            migrationBuilder.RenameColumn(
                name: "hh_own_real_estate",
                table: "CrfHouseholds",
                newName: "HousingDrinkingWaterSourceOther");

            migrationBuilder.RenameColumn(
                name: "hh_members_own_non_agric_land",
                table: "CrfHouseholds",
                newName: "HousingDrinkingWaterSource");

            migrationBuilder.RenameColumn(
                name: "hh_in_idp_camp",
                table: "CrfHouseholds",
                newName: "HasAlternativePhoneNo");

            migrationBuilder.RenameColumn(
                name: "hh_in_host_community",
                table: "CrfHouseholds",
                newName: "HHReturnee");

            migrationBuilder.RenameColumn(
                name: "hh_an_idp_household",
                table: "CrfHouseholds",
                newName: "HHOwnRealEstate");

            migrationBuilder.RenameColumn(
                name: "has_alternative_phone_no",
                table: "CrfHouseholds",
                newName: "HHMembersOwnNonAgricLand");

            migrationBuilder.RenameColumn(
                name: "gps_location_Longitude",
                table: "CrfHouseholds",
                newName: "GpsLocationLongitude");

            migrationBuilder.RenameColumn(
                name: "gps_location_Latitude",
                table: "CrfHouseholds",
                newName: "GpsLocationLatitude");

            migrationBuilder.RenameColumn(
                name: "gps_location_Altitude",
                table: "CrfHouseholds",
                newName: "HHInIdpCamp");

            migrationBuilder.RenameColumn(
                name: "goats_sheep",
                table: "CrfHouseholds",
                newName: "HHInHostCommunity");

            migrationBuilder.RenameColumn(
                name: "gas_stove",
                table: "CrfHouseholds",
                newName: "HHAnIdpHousehold");

            migrationBuilder.RenameColumn(
                name: "fourth_name",
                table: "CrfHouseholds",
                newName: "GpsLocationAltitude");

            migrationBuilder.RenameColumn(
                name: "first_name",
                table: "CrfHouseholds",
                newName: "GoatsSheep");

            migrationBuilder.RenameColumn(
                name: "electric_stove",
                table: "CrfHouseholds",
                newName: "GasStove");

            migrationBuilder.RenameColumn(
                name: "district_IDP",
                table: "CrfHouseholds",
                newName: "FourthName");

            migrationBuilder.RenameColumn(
                name: "declaration_third_name",
                table: "CrfHouseholds",
                newName: "FirstName");

            migrationBuilder.RenameColumn(
                name: "declaration_second_name",
                table: "CrfHouseholds",
                newName: "ElectricStove");

            migrationBuilder.RenameColumn(
                name: "declaration_fourth_name",
                table: "CrfHouseholds",
                newName: "DistrictIdp");

            migrationBuilder.RenameColumn(
                name: "declaration_first_name",
                table: "CrfHouseholds",
                newName: "DeclarationThirdName");

            migrationBuilder.RenameColumn(
                name: "consent_given",
                table: "CrfHouseholds",
                newName: "DeclarationSecondName");

            migrationBuilder.RenameColumn(
                name: "computer_equipment",
                table: "CrfHouseholds",
                newName: "DeclarationFourthName");

            migrationBuilder.RenameColumn(
                name: "chikcen",
                table: "CrfHouseholds",
                newName: "DeclarationFirstName");

            migrationBuilder.RenameColumn(
                name: "charcoal_stove",
                table: "CrfHouseholds",
                newName: "ConsentGiven");

            migrationBuilder.RenameColumn(
                name: "boat_non_monitorized",
                table: "CrfHouseholds",
                newName: "ComputerEquipment");

            migrationBuilder.RenameColumn(
                name: "boat_motorized",
                table: "CrfHouseholds",
                newName: "Chicken");

            migrationBuilder.RenameColumn(
                name: "area_agric_land",
                table: "CrfHouseholds",
                newName: "CharcoalStove");

            migrationBuilder.RenameColumn(
                name: "alternative_phone_no",
                table: "CrfHouseholds",
                newName: "BoatNonMonitorized");

            migrationBuilder.RenameColumn(
                name: "air_conditioner",
                table: "CrfHouseholds",
                newName: "BoatMotorized");

            migrationBuilder.RenameColumn(
                name: "access_to_services_time_to_reach_health_facility",
                table: "CrfHouseholds",
                newName: "AreaAgricLand");

            migrationBuilder.RenameColumn(
                name: "access_to_services_primary_school_quranic",
                table: "CrfHouseholds",
                newName: "AlternativePhoneNo");

            migrationBuilder.RenameColumn(
                name: "access_to_services_primary_school_non_quranic",
                table: "CrfHouseholds",
                newName: "AirConditioner");

            migrationBuilder.RenameColumn(
                name: "access_to_services_freq_mobile_clinic_visits",
                table: "CrfHouseholds",
                newName: "AccessToServicesTimeToReachHealthFacility");

            migrationBuilder.RenameColumn(
                name: "access_to_services_distance_health_facility",
                table: "CrfHouseholds",
                newName: "AccessToServicesPrimarySchoolQuranic");

            migrationBuilder.RenameColumn(
                name: "access_to_agric_land",
                table: "CrfHouseholds",
                newName: "AccessToServicesPrimarySchoolNonQuranic");

            migrationBuilder.RenameColumn(
                name: "Unique_ID_No",
                table: "CrfHouseholds",
                newName: "AccessToServicesFreqMobileClinicVisits");

            migrationBuilder.RenameColumn(
                name: "PARENT_KEY",
                table: "CrfHouseholds",
                newName: "AccessToServicesDistanceHealthFacility");

            migrationBuilder.RenameColumn(
                name: "IDP_Camp",
                table: "CrfHouseholds",
                newName: "AccessToAgricLand");

            migrationBuilder.RenameColumn(
                name: "vaccination",
                table: "CrfHouseholdMembers",
                newName: "Vaccination");

            migrationBuilder.RenameColumn(
                name: "treatment",
                table: "CrfHouseholdMembers",
                newName: "Treatment");

            migrationBuilder.RenameColumn(
                name: "sex",
                table: "CrfHouseholdMembers",
                newName: "Sex");

            migrationBuilder.RenameColumn(
                name: "pregnant",
                table: "CrfHouseholdMembers",
                newName: "Pregnant");

            migrationBuilder.RenameColumn(
                name: "malnutrition",
                table: "CrfHouseholdMembers",
                newName: "Malnutrition");

            migrationBuilder.RenameColumn(
                name: "lactating",
                table: "CrfHouseholdMembers",
                newName: "Lactating");

            migrationBuilder.RenameColumn(
                name: "disability",
                table: "CrfHouseholdMembers",
                newName: "Disability");

            migrationBuilder.RenameColumn(
                name: "worked_last_7days",
                table: "CrfHouseholdMembers",
                newName: "WorkedLast7Days");

            migrationBuilder.RenameColumn(
                name: "willing_to_work_last7_days",
                table: "CrfHouseholdMembers",
                newName: "WillingToWorkLast7Days");

            migrationBuilder.RenameColumn(
                name: "third_member_name",
                table: "CrfHouseholdMembers",
                newName: "ThirdMemberName");

            migrationBuilder.RenameColumn(
                name: "serial_number_mother",
                table: "CrfHouseholdMembers",
                newName: "SerialNumberMother");

            migrationBuilder.RenameColumn(
                name: "serial_number_father",
                table: "CrfHouseholdMembers",
                newName: "SerialNumberFather");

            migrationBuilder.RenameColumn(
                name: "sector_last7days_other",
                table: "CrfHouseholdMembers",
                newName: "SectorLast7DaysOther");

            migrationBuilder.RenameColumn(
                name: "sector_last7days",
                table: "CrfHouseholdMembers",
                newName: "SectorLast7Days");

            migrationBuilder.RenameColumn(
                name: "second_member_name",
                table: "CrfHouseholdMembers",
                newName: "SecondMemberName");

            migrationBuilder.RenameColumn(
                name: "schooling_currently",
                table: "CrfHouseholdMembers",
                newName: "SchoolingCurrently");

            migrationBuilder.RenameColumn(
                name: "schooled_before",
                table: "CrfHouseholdMembers",
                newName: "SchooledBefore");

            migrationBuilder.RenameColumn(
                name: "relationship_to_HoH_other",
                table: "CrfHouseholdMembers",
                newName: "RosterKey");

            migrationBuilder.RenameColumn(
                name: "relationship_to_HoH",
                table: "CrfHouseholdMembers",
                newName: "RelationshipToHoHOther");

            migrationBuilder.RenameColumn(
                name: "pre_natal_care",
                table: "CrfHouseholdMembers",
                newName: "RelationshipToHoH");

            migrationBuilder.RenameColumn(
                name: "other_id_type_other",
                table: "CrfHouseholdMembers",
                newName: "PreNatalCare");

            migrationBuilder.RenameColumn(
                name: "other_id_type_number",
                table: "CrfHouseholdMembers",
                newName: "ParentKey");

            migrationBuilder.RenameColumn(
                name: "other_id_type",
                table: "CrfHouseholdMembers",
                newName: "OtherIdTypeOther");

            migrationBuilder.RenameColumn(
                name: "national_id_no",
                table: "CrfHouseholdMembers",
                newName: "OtherIdTypeNumber");

            migrationBuilder.RenameColumn(
                name: "mother_resides_in_HH",
                table: "CrfHouseholdMembers",
                newName: "OtherIdType");

            migrationBuilder.RenameColumn(
                name: "member_serial_no",
                table: "CrfHouseholdMembers",
                newName: "NationalIdNo");

            migrationBuilder.RenameColumn(
                name: "marital_status",
                table: "CrfHouseholdMembers",
                newName: "MotherResidesInHH");

            migrationBuilder.RenameColumn(
                name: "main_activity_last7days",
                table: "CrfHouseholdMembers",
                newName: "MemberSerialNo");

            migrationBuilder.RenameColumn(
                name: "level_of_schooling",
                table: "CrfHouseholdMembers",
                newName: "MaritalStatus");

            migrationBuilder.RenameColumn(
                name: "know_exact_age",
                table: "CrfHouseholdMembers",
                newName: "MainActivityLast7Days");

            migrationBuilder.RenameColumn(
                name: "highest_education",
                table: "CrfHouseholdMembers",
                newName: "LevelOfSchooling");

            migrationBuilder.RenameColumn(
                name: "health_insurance",
                table: "CrfHouseholdMembers",
                newName: "KnowExactAge");

            migrationBuilder.RenameColumn(
                name: "fourth_member_name",
                table: "CrfHouseholdMembers",
                newName: "HoHMother4thName");

            migrationBuilder.RenameColumn(
                name: "first_member_name",
                table: "CrfHouseholdMembers",
                newName: "HoHMother3rdName");

            migrationBuilder.RenameColumn(
                name: "father_resides_in_HH",
                table: "CrfHouseholdMembers",
                newName: "HoHMother2ndName");

            migrationBuilder.RenameColumn(
                name: "date_of_birth",
                table: "CrfHouseholdMembers",
                newName: "HoHMother1stName");

            migrationBuilder.RenameColumn(
                name: "chronic_illness",
                table: "CrfHouseholdMembers",
                newName: "HighestEducation");

            migrationBuilder.RenameColumn(
                name: "can_write",
                table: "CrfHouseholdMembers",
                newName: "HealthInsurance");

            migrationBuilder.RenameColumn(
                name: "can_read",
                table: "CrfHouseholdMembers",
                newName: "FourthMemberName");

            migrationBuilder.RenameColumn(
                name: "agriculture_types",
                table: "CrfHouseholdMembers",
                newName: "FirstMemberName");

            migrationBuilder.RenameColumn(
                name: "age_years",
                table: "CrfHouseholdMembers",
                newName: "FatherResidesInHH");

            migrationBuilder.RenameColumn(
                name: "age_in_months_less_than_1_yr",
                table: "CrfHouseholdMembers",
                newName: "DateOfBirth");

            migrationBuilder.RenameColumn(
                name: "ROSTER_KEY",
                table: "CrfHouseholdMembers",
                newName: "ChronicIllness");

            migrationBuilder.RenameColumn(
                name: "PARENT_KEY",
                table: "CrfHouseholdMembers",
                newName: "CanWrite");

            migrationBuilder.RenameColumn(
                name: "HoH_mother_4th_name",
                table: "CrfHouseholdMembers",
                newName: "CanRead");

            migrationBuilder.RenameColumn(
                name: "HoH_mother_3rd_name",
                table: "CrfHouseholdMembers",
                newName: "BirthMonth");

            migrationBuilder.RenameColumn(
                name: "HoH_mother_2nd_name",
                table: "CrfHouseholdMembers",
                newName: "AgricultureTypes");

            migrationBuilder.RenameColumn(
                name: "HoH_mother_1st_name",
                table: "CrfHouseholdMembers",
                newName: "AgeYears");

            migrationBuilder.RenameColumn(
                name: "Birth_month",
                table: "CrfHouseholdMembers",
                newName: "AgeInMonthsLessThan1Yr");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Village",
                table: "WfpHouseholds",
                newName: "village");

            migrationBuilder.RenameColumn(
                name: "State",
                table: "WfpHouseholds",
                newName: "state");

            migrationBuilder.RenameColumn(
                name: "Region",
                table: "WfpHouseholds",
                newName: "region");

            migrationBuilder.RenameColumn(
                name: "Key",
                table: "WfpHouseholds",
                newName: "key");

            migrationBuilder.RenameColumn(
                name: "District",
                table: "WfpHouseholds",
                newName: "district");

            migrationBuilder.RenameColumn(
                name: "SourcesOfIncomeUnitOfLandMeasure",
                table: "WfpHouseholds",
                newName: "sources_of_income_unit_of_land_measure");

            migrationBuilder.RenameColumn(
                name: "SourcesOfIncomeRaiseLivestock",
                table: "WfpHouseholds",
                newName: "sources_of_income_raise_livestock");

            migrationBuilder.RenameColumn(
                name: "SourcesOfIncomeLandTenure",
                table: "WfpHouseholds",
                newName: "sources_of_income_land_tenure");

            migrationBuilder.RenameColumn(
                name: "SourcesOfIncomeHHOwnRealEstate",
                table: "WfpHouseholds",
                newName: "sources_of_income_hh_own_real_estate");

            migrationBuilder.RenameColumn(
                name: "SourcesOfIncomeHHMembersOwnNonAgricLand",
                table: "WfpHouseholds",
                newName: "sources_of_income_hh_members_own_non_agric_land");

            migrationBuilder.RenameColumn(
                name: "SourcesOfIncomeAreaAgricLand",
                table: "WfpHouseholds",
                newName: "sources_of_income_area_agric_land");

            migrationBuilder.RenameColumn(
                name: "SourcesOfIncomeAccessToAgricLand",
                table: "WfpHouseholds",
                newName: "sources_of_income_access_to_agric_land");

            migrationBuilder.RenameColumn(
                name: "SerialNoInIndividualsSheet",
                table: "WfpHouseholds",
                newName: "serial_no_in_individuals_sheet");

            migrationBuilder.RenameColumn(
                name: "RegistrationDate",
                table: "WfpHouseholds",
                newName: "registration_date");

            migrationBuilder.RenameColumn(
                name: "ProgrammeType",
                table: "WfpHouseholds",
                newName: "programme_type");

            migrationBuilder.RenameColumn(
                name: "NoOfMembersInHH",
                table: "WfpHouseholds",
                newName: "no_of_members_in_hh");

            migrationBuilder.RenameColumn(
                name: "MobileNoAlternative",
                table: "WfpHouseholds",
                newName: "mobile_no_alternative");

            migrationBuilder.RenameColumn(
                name: "MainMobileNo",
                table: "WfpHouseholds",
                newName: "main_mobile_no");

            migrationBuilder.RenameColumn(
                name: "LivelihoodNoMonthsHHHeadAway",
                table: "WfpHouseholds",
                newName: "livelihood_no_months_hh_head_away");

            migrationBuilder.RenameColumn(
                name: "LivelihoodIncomeSources",
                table: "WfpHouseholds",
                newName: "livelihood_income_sources");

            migrationBuilder.RenameColumn(
                name: "LivelihoodEngageFishing",
                table: "WfpHouseholds",
                newName: "livelihood_engage_fishing");

            migrationBuilder.RenameColumn(
                name: "HousingToiletType",
                table: "WfpHouseholds",
                newName: "housing_toilet_type");

            migrationBuilder.RenameColumn(
                name: "HousingToiletSharedWithOtherHHs",
                table: "WfpHouseholds",
                newName: "housing_toilet_shared_with_other_hhs");

            migrationBuilder.RenameColumn(
                name: "HousingToiletPresent",
                table: "WfpHouseholds",
                newName: "housing_toilet_present");

            migrationBuilder.RenameColumn(
                name: "HousingRooms",
                table: "WfpHouseholds",
                newName: "housing_rooms");

            migrationBuilder.RenameColumn(
                name: "HousingRoofMaterial",
                table: "WfpHouseholds",
                newName: "housing_roof_material");

            migrationBuilder.RenameColumn(
                name: "HousingNoHHSharingToilet",
                table: "WfpHouseholds",
                newName: "housing_no_hh_sharing_toilet");

            migrationBuilder.RenameColumn(
                name: "HousingMovementMonths",
                table: "WfpHouseholds",
                newName: "housing_movement_months");

            migrationBuilder.RenameColumn(
                name: "HousingMembersMove",
                table: "WfpHouseholds",
                newName: "housing_members_move");

            migrationBuilder.RenameColumn(
                name: "HousingLivingArrangement",
                table: "WfpHouseholds",
                newName: "housing_living_arrangement");

            migrationBuilder.RenameColumn(
                name: "HousingLightingSource",
                table: "WfpHouseholds",
                newName: "housing_lighting_source");

            migrationBuilder.RenameColumn(
                name: "HousingHousetype",
                table: "WfpHouseholds",
                newName: "housing_housetype");

            migrationBuilder.RenameColumn(
                name: "HousingHHReturnee",
                table: "WfpHouseholds",
                newName: "housing_hh_returnee");

            migrationBuilder.RenameColumn(
                name: "HousingHHInIdpCamp",
                table: "WfpHouseholds",
                newName: "housing_hh_in_idp_camp");

            migrationBuilder.RenameColumn(
                name: "HousingHHInHostCommunity",
                table: "WfpHouseholds",
                newName: "housing_hh_in_host_community");

            migrationBuilder.RenameColumn(
                name: "HousingHHAnIdpHousehold",
                table: "WfpHouseholds",
                newName: "housing_hh_an_idp_household");

            migrationBuilder.RenameColumn(
                name: "HousingFloorMaterial",
                table: "WfpHouseholds",
                newName: "housing_floor_material");

            migrationBuilder.RenameColumn(
                name: "HousingEnergyCooking",
                table: "WfpHouseholds",
                newName: "housing_energy_cooking");

            migrationBuilder.RenameColumn(
                name: "HousingDrinkingWaterSource",
                table: "WfpHouseholds",
                newName: "housing_drinking_water_source");

            migrationBuilder.RenameColumn(
                name: "HouseholdName",
                table: "WfpHouseholds",
                newName: "household_name");

            migrationBuilder.RenameColumn(
                name: "HouseholdId",
                table: "WfpHouseholds",
                newName: "household_id");

            migrationBuilder.RenameColumn(
                name: "GpsLocationLongitude",
                table: "WfpHouseholds",
                newName: "gps_location_Longitude");

            migrationBuilder.RenameColumn(
                name: "GpsLocationLatitude",
                table: "WfpHouseholds",
                newName: "gps_location_Latitude");

            migrationBuilder.RenameColumn(
                name: "GpsLocationAltitude",
                table: "WfpHouseholds",
                newName: "gps_location_Altitude");

            migrationBuilder.RenameColumn(
                name: "CountWashingMachine",
                table: "WfpHouseholds",
                newName: "count_washing_machine");

            migrationBuilder.RenameColumn(
                name: "CountTruck",
                table: "WfpHouseholds",
                newName: "count_truck");

            migrationBuilder.RenameColumn(
                name: "CountTractor",
                table: "WfpHouseholds",
                newName: "count_tractor");

            migrationBuilder.RenameColumn(
                name: "CountTelevision",
                table: "WfpHouseholds",
                newName: "count_television");

            migrationBuilder.RenameColumn(
                name: "CountSolarPanel",
                table: "WfpHouseholds",
                newName: "count_solar_panel");

            migrationBuilder.RenameColumn(
                name: "CountSatelliteDish",
                table: "WfpHouseholds",
                newName: "count_satellite_dish");

            migrationBuilder.RenameColumn(
                name: "CountRefrigerator",
                table: "WfpHouseholds",
                newName: "count_refrigerator");

            migrationBuilder.RenameColumn(
                name: "CountMotorcycle",
                table: "WfpHouseholds",
                newName: "count_motorcycle");

            migrationBuilder.RenameColumn(
                name: "CountMiniBus",
                table: "WfpHouseholds",
                newName: "count_mini_bus");

            migrationBuilder.RenameColumn(
                name: "CountHorses",
                table: "WfpHouseholds",
                newName: "count_horses");

            migrationBuilder.RenameColumn(
                name: "CountGoatsSheep",
                table: "WfpHouseholds",
                newName: "count_goats_sheep");

            migrationBuilder.RenameColumn(
                name: "CountGenerator",
                table: "WfpHouseholds",
                newName: "count_generator");

            migrationBuilder.RenameColumn(
                name: "CountGasStove",
                table: "WfpHouseholds",
                newName: "count_gas_stove");

            migrationBuilder.RenameColumn(
                name: "CountElectricStove",
                table: "WfpHouseholds",
                newName: "count_electric_stove");

            migrationBuilder.RenameColumn(
                name: "CountDonkeys",
                table: "WfpHouseholds",
                newName: "count_donkeys");

            migrationBuilder.RenameColumn(
                name: "CountComputerEquipment",
                table: "WfpHouseholds",
                newName: "count_computer_equipment");

            migrationBuilder.RenameColumn(
                name: "CountChicken",
                table: "WfpHouseholds",
                newName: "count_chikcen");

            migrationBuilder.RenameColumn(
                name: "CountCharcoalStove",
                table: "WfpHouseholds",
                newName: "count_charcoal_stove");

            migrationBuilder.RenameColumn(
                name: "CountCattle",
                table: "WfpHouseholds",
                newName: "count_cattle");

            migrationBuilder.RenameColumn(
                name: "CountCar",
                table: "WfpHouseholds",
                newName: "count_car");

            migrationBuilder.RenameColumn(
                name: "CountCamels",
                table: "WfpHouseholds",
                newName: "count_camels");

            migrationBuilder.RenameColumn(
                name: "CountBoatNonMonitorized",
                table: "WfpHouseholds",
                newName: "count_boat_non_monitorized");

            migrationBuilder.RenameColumn(
                name: "CountBoatMotorized",
                table: "WfpHouseholds",
                newName: "count_boat_motorized");

            migrationBuilder.RenameColumn(
                name: "CountAirConditioner",
                table: "WfpHouseholds",
                newName: "count_air_conditioner");

            migrationBuilder.RenameColumn(
                name: "ConsentGiven",
                table: "WfpHouseholds",
                newName: "consent_given");

            migrationBuilder.RenameColumn(
                name: "ApplicantIsHead",
                table: "WfpHouseholds",
                newName: "applicant_is_head");

            migrationBuilder.RenameColumn(
                name: "ApplicantDataFullName",
                table: "WfpHouseholds",
                newName: "applicant_data_full_name");

            migrationBuilder.RenameColumn(
                name: "AccessToServicesTimeToReachHealthFacility",
                table: "WfpHouseholds",
                newName: "access_to_services_time_to_reach_health_facility");

            migrationBuilder.RenameColumn(
                name: "AccessToServicesPrimarySchoolQuranic",
                table: "WfpHouseholds",
                newName: "access_to_services_primary_school_quranic");

            migrationBuilder.RenameColumn(
                name: "AccessToServicesPrimarySchoolNonQuranic",
                table: "WfpHouseholds",
                newName: "access_to_services_primary_school_non_quranic");

            migrationBuilder.RenameColumn(
                name: "AccessToServicesFreqMobileClinicVisits",
                table: "WfpHouseholds",
                newName: "access_to_services_freq_mobile_clinic_visits");

            migrationBuilder.RenameColumn(
                name: "AccessToServicesDistanceHealthFacilityKm",
                table: "WfpHouseholds",
                newName: "access_to_services_distance_health_facilitykm");

            migrationBuilder.RenameColumn(
                name: "Vaccination",
                table: "WfpHouseholdMembers",
                newName: "vaccination");

            migrationBuilder.RenameColumn(
                name: "Treatment",
                table: "WfpHouseholdMembers",
                newName: "treatment");

            migrationBuilder.RenameColumn(
                name: "Sex",
                table: "WfpHouseholdMembers",
                newName: "sex");

            migrationBuilder.RenameColumn(
                name: "Schooling",
                table: "WfpHouseholdMembers",
                newName: "schooling");

            migrationBuilder.RenameColumn(
                name: "Relationship",
                table: "WfpHouseholdMembers",
                newName: "relationship");

            migrationBuilder.RenameColumn(
                name: "Malnutrition",
                table: "WfpHouseholdMembers",
                newName: "malnutrition");

            migrationBuilder.RenameColumn(
                name: "Lactating",
                table: "WfpHouseholdMembers",
                newName: "lactating");

            migrationBuilder.RenameColumn(
                name: "Key",
                table: "WfpHouseholdMembers",
                newName: "key");

            migrationBuilder.RenameColumn(
                name: "Disability",
                table: "WfpHouseholdMembers",
                newName: "disability");

            migrationBuilder.RenameColumn(
                name: "Age",
                table: "WfpHouseholdMembers",
                newName: "age");

            migrationBuilder.RenameColumn(
                name: "WorkedLast7Days",
                table: "WfpHouseholdMembers",
                newName: "worked_last_7days");

            migrationBuilder.RenameColumn(
                name: "WillingToWorkLast7Days",
                table: "WfpHouseholdMembers",
                newName: "willing_to_work_last7_days");

            migrationBuilder.RenameColumn(
                name: "ThirdMemberName",
                table: "WfpHouseholdMembers",
                newName: "third_member_name");

            migrationBuilder.RenameColumn(
                name: "SerialNumberMother",
                table: "WfpHouseholdMembers",
                newName: "serial_number_mother");

            migrationBuilder.RenameColumn(
                name: "SerialNumberFather",
                table: "WfpHouseholdMembers",
                newName: "serial_number_father");

            migrationBuilder.RenameColumn(
                name: "SectorLast7Days",
                table: "WfpHouseholdMembers",
                newName: "sector_last7days");

            migrationBuilder.RenameColumn(
                name: "SecondMemberName",
                table: "WfpHouseholdMembers",
                newName: "second_member_name");

            migrationBuilder.RenameColumn(
                name: "SchooledBefore",
                table: "WfpHouseholdMembers",
                newName: "schooled_before");

            migrationBuilder.RenameColumn(
                name: "PreNatalCare",
                table: "WfpHouseholdMembers",
                newName: "pre_natal_care");

            migrationBuilder.RenameColumn(
                name: "NationalIdNo",
                table: "WfpHouseholdMembers",
                newName: "national_id_no");

            migrationBuilder.RenameColumn(
                name: "MotherResidesInHH",
                table: "WfpHouseholdMembers",
                newName: "mother_resides_in_HH");

            migrationBuilder.RenameColumn(
                name: "MotherAlive",
                table: "WfpHouseholdMembers",
                newName: "mother_alive");

            migrationBuilder.RenameColumn(
                name: "MemberSerialNo",
                table: "WfpHouseholdMembers",
                newName: "member_serial_no");

            migrationBuilder.RenameColumn(
                name: "MaritalStatus",
                table: "WfpHouseholdMembers",
                newName: "marital_status");

            migrationBuilder.RenameColumn(
                name: "MainActivityLast7Days",
                table: "WfpHouseholdMembers",
                newName: "main_activity_last7days");

            migrationBuilder.RenameColumn(
                name: "LevelOfSchooling",
                table: "WfpHouseholdMembers",
                newName: "level_of_schooling");

            migrationBuilder.RenameColumn(
                name: "HighestEducation",
                table: "WfpHouseholdMembers",
                newName: "highest_education");

            migrationBuilder.RenameColumn(
                name: "HealthInsurance",
                table: "WfpHouseholdMembers",
                newName: "health_insurance");

            migrationBuilder.RenameColumn(
                name: "FirstMemberName",
                table: "WfpHouseholdMembers",
                newName: "first_member_name");

            migrationBuilder.RenameColumn(
                name: "FatherResidesInHH",
                table: "WfpHouseholdMembers",
                newName: "father_resides_in_HH");

            migrationBuilder.RenameColumn(
                name: "FatherAlive",
                table: "WfpHouseholdMembers",
                newName: "father_alive");

            migrationBuilder.RenameColumn(
                name: "DateOfBirth",
                table: "WfpHouseholdMembers",
                newName: "date_of_birth");

            migrationBuilder.RenameColumn(
                name: "ChronicIllness",
                table: "WfpHouseholdMembers",
                newName: "chronic_illness");

            migrationBuilder.RenameColumn(
                name: "CanWrite",
                table: "WfpHouseholdMembers",
                newName: "can_write");

            migrationBuilder.RenameColumn(
                name: "CanRead",
                table: "WfpHouseholdMembers",
                newName: "can_read");

            migrationBuilder.RenameColumn(
                name: "Village",
                table: "CrfHouseholds",
                newName: "village");

            migrationBuilder.RenameColumn(
                name: "Truck",
                table: "CrfHouseholds",
                newName: "truck");

            migrationBuilder.RenameColumn(
                name: "Tractor",
                table: "CrfHouseholds",
                newName: "tractor");

            migrationBuilder.RenameColumn(
                name: "Television",
                table: "CrfHouseholds",
                newName: "television");

            migrationBuilder.RenameColumn(
                name: "State",
                table: "CrfHouseholds",
                newName: "state");

            migrationBuilder.RenameColumn(
                name: "Refrigerator",
                table: "CrfHouseholds",
                newName: "refrigerator");

            migrationBuilder.RenameColumn(
                name: "Motorcycle",
                table: "CrfHouseholds",
                newName: "motorcycle");

            migrationBuilder.RenameColumn(
                name: "Horses",
                table: "CrfHouseholds",
                newName: "horses");

            migrationBuilder.RenameColumn(
                name: "Generator",
                table: "CrfHouseholds",
                newName: "generator");

            migrationBuilder.RenameColumn(
                name: "Donkeys",
                table: "CrfHouseholds",
                newName: "donkeys");

            migrationBuilder.RenameColumn(
                name: "District",
                table: "CrfHouseholds",
                newName: "district");

            migrationBuilder.RenameColumn(
                name: "Cattle",
                table: "CrfHouseholds",
                newName: "cattle");

            migrationBuilder.RenameColumn(
                name: "Car",
                table: "CrfHouseholds",
                newName: "car");

            migrationBuilder.RenameColumn(
                name: "Camels",
                table: "CrfHouseholds",
                newName: "camels");

            migrationBuilder.RenameColumn(
                name: "Address",
                table: "CrfHouseholds",
                newName: "address");

            migrationBuilder.RenameColumn(
                name: "WashingMachine",
                table: "CrfHouseholds",
                newName: "washing_machine");

            migrationBuilder.RenameColumn(
                name: "UnitOfLandMeasure",
                table: "CrfHouseholds",
                newName: "unit_of_land_measure");

            migrationBuilder.RenameColumn(
                name: "UniqueIdTypeOther",
                table: "CrfHouseholds",
                newName: "unique_id_type_other");

            migrationBuilder.RenameColumn(
                name: "UniqueIdType",
                table: "CrfHouseholds",
                newName: "unique_id_type");

            migrationBuilder.RenameColumn(
                name: "UniqueIdNo",
                table: "CrfHouseholds",
                newName: "third_name");

            migrationBuilder.RenameColumn(
                name: "ThirdName",
                table: "CrfHouseholds",
                newName: "state_IDP");

            migrationBuilder.RenameColumn(
                name: "StateIdp",
                table: "CrfHouseholds",
                newName: "solar_panel");

            migrationBuilder.RenameColumn(
                name: "SolarPanel",
                table: "CrfHouseholds",
                newName: "serial_no_in_individuals_sheet");

            migrationBuilder.RenameColumn(
                name: "SerialNoInIndividualsSheet",
                table: "CrfHouseholds",
                newName: "second_name");

            migrationBuilder.RenameColumn(
                name: "SecondName",
                table: "CrfHouseholds",
                newName: "scope_id");

            migrationBuilder.RenameColumn(
                name: "ScopeId",
                table: "CrfHouseholds",
                newName: "satellite_dish");

            migrationBuilder.RenameColumn(
                name: "SatelliteDish",
                table: "CrfHouseholds",
                newName: "returnee_state");

            migrationBuilder.RenameColumn(
                name: "ReturneeState",
                table: "CrfHouseholds",
                newName: "returnee_from");

            migrationBuilder.RenameColumn(
                name: "ReturneeFrom",
                table: "CrfHouseholds",
                newName: "returnee_district");

            migrationBuilder.RenameColumn(
                name: "ReturneeDistrict",
                table: "CrfHouseholds",
                newName: "returnee_country_other");

            migrationBuilder.RenameColumn(
                name: "ReturneeCountryOther",
                table: "CrfHouseholds",
                newName: "returnee_country");

            migrationBuilder.RenameColumn(
                name: "ReturneeCountry",
                table: "CrfHouseholds",
                newName: "resident_period");

            migrationBuilder.RenameColumn(
                name: "ResidentPeriod",
                table: "CrfHouseholds",
                newName: "relationship_of_applicant");

            migrationBuilder.RenameColumn(
                name: "RelationshipOfApplicant",
                table: "CrfHouseholds",
                newName: "registration_date");

            migrationBuilder.RenameColumn(
                name: "RegistrationDate",
                table: "CrfHouseholds",
                newName: "refugees_country_other");

            migrationBuilder.RenameColumn(
                name: "RefugeesCountryOther",
                table: "CrfHouseholds",
                newName: "refugees_country");

            migrationBuilder.RenameColumn(
                name: "RefugeesCountry",
                table: "CrfHouseholds",
                newName: "refugee_status");

            migrationBuilder.RenameColumn(
                name: "RefugeeStatus",
                table: "CrfHouseholds",
                newName: "raise_livestock");

            migrationBuilder.RenameColumn(
                name: "RaiseLivestock",
                table: "CrfHouseholds",
                newName: "programme_recipient_type");

            migrationBuilder.RenameColumn(
                name: "ProgrammeRecipientType",
                table: "CrfHouseholds",
                newName: "onwer_alternative_phone_no");

            migrationBuilder.RenameColumn(
                name: "ParentKey",
                table: "CrfHouseholds",
                newName: "movement_months");

            migrationBuilder.RenameColumn(
                name: "OnwerAlternativePhoneNo",
                table: "CrfHouseholds",
                newName: "mini_bus");

            migrationBuilder.RenameColumn(
                name: "NoOfMembersInHH",
                table: "CrfHouseholds",
                newName: "no_of_members_in_hh");

            migrationBuilder.RenameColumn(
                name: "MovementMonths",
                table: "CrfHouseholds",
                newName: "members_move");

            migrationBuilder.RenameColumn(
                name: "MiniBus",
                table: "CrfHouseholds",
                newName: "main_phone_no_owner");

            migrationBuilder.RenameColumn(
                name: "MembersMove",
                table: "CrfHouseholds",
                newName: "main_phone_no");

            migrationBuilder.RenameColumn(
                name: "MainPhoneNoOwner",
                table: "CrfHouseholds",
                newName: "livelihood_months_hh_head_away");

            migrationBuilder.RenameColumn(
                name: "MainPhoneNo",
                table: "CrfHouseholds",
                newName: "livelihood_main_income_source");

            migrationBuilder.RenameColumn(
                name: "LivelihoodMonthsHhHeadAway",
                table: "CrfHouseholds",
                newName: "livelihood_income_sources_other");

            migrationBuilder.RenameColumn(
                name: "LivelihoodMainIncomeSource",
                table: "CrfHouseholds",
                newName: "livelihood_income_sources");

            migrationBuilder.RenameColumn(
                name: "LivelihoodIncomeSourcesOther",
                table: "CrfHouseholds",
                newName: "livelihood_engage_fishing");

            migrationBuilder.RenameColumn(
                name: "LivelihoodIncomeSources",
                table: "CrfHouseholds",
                newName: "land_tenure_other");

            migrationBuilder.RenameColumn(
                name: "LivelihoodEngageFishing",
                table: "CrfHouseholds",
                newName: "land_tenure");

            migrationBuilder.RenameColumn(
                name: "LandTenureOther",
                table: "CrfHouseholds",
                newName: "is_household_member");

            migrationBuilder.RenameColumn(
                name: "LandTenure",
                table: "CrfHouseholds",
                newName: "is_hh_head");

            migrationBuilder.RenameColumn(
                name: "IsHouseholdMember",
                table: "CrfHouseholds",
                newName: "is_a_resident");

            migrationBuilder.RenameColumn(
                name: "IsHHHead",
                table: "CrfHouseholds",
                newName: "housing_toilet_type_other");

            migrationBuilder.RenameColumn(
                name: "IsAResident",
                table: "CrfHouseholds",
                newName: "housing_toilet_type");

            migrationBuilder.RenameColumn(
                name: "IdpCamp",
                table: "CrfHouseholds",
                newName: "housing_toilet_shared_with_other_hhs");

            migrationBuilder.RenameColumn(
                name: "HousingToiletTypeOther",
                table: "CrfHouseholds",
                newName: "housing_toilet_present");

            migrationBuilder.RenameColumn(
                name: "HousingToiletType",
                table: "CrfHouseholds",
                newName: "housing_time_to_water_source");

            migrationBuilder.RenameColumn(
                name: "HousingToiletSharedWithOtherHhs",
                table: "CrfHouseholds",
                newName: "housing_rooms");

            migrationBuilder.RenameColumn(
                name: "HousingToiletPresent",
                table: "CrfHouseholds",
                newName: "housing_roof_material_other");

            migrationBuilder.RenameColumn(
                name: "HousingTimeToWaterSource",
                table: "CrfHouseholds",
                newName: "housing_roof_material");

            migrationBuilder.RenameColumn(
                name: "HousingRooms",
                table: "CrfHouseholds",
                newName: "housing_living_arrangement_other");

            migrationBuilder.RenameColumn(
                name: "HousingRoofMaterialOther",
                table: "CrfHouseholds",
                newName: "housing_living_arrangement");

            migrationBuilder.RenameColumn(
                name: "HousingRoofMaterial",
                table: "CrfHouseholds",
                newName: "housing_lighting_source_other");

            migrationBuilder.RenameColumn(
                name: "HousingLivingArrangementOther",
                table: "CrfHouseholds",
                newName: "housing_lighting_source");

            migrationBuilder.RenameColumn(
                name: "HousingLivingArrangement",
                table: "CrfHouseholds",
                newName: "housing_housetype_other");

            migrationBuilder.RenameColumn(
                name: "HousingLightingSourceOther",
                table: "CrfHouseholds",
                newName: "housing_housetype");

            migrationBuilder.RenameColumn(
                name: "HousingLightingSource",
                table: "CrfHouseholds",
                newName: "housing_hh_sharing_toilet");

            migrationBuilder.RenameColumn(
                name: "HousingHousetypeOther",
                table: "CrfHouseholds",
                newName: "housing_floor_material_other");

            migrationBuilder.RenameColumn(
                name: "HousingHousetype",
                table: "CrfHouseholds",
                newName: "housing_floor_material");

            migrationBuilder.RenameColumn(
                name: "HousingHHSharingToilet",
                table: "CrfHouseholds",
                newName: "housing_energy_cooking_other");

            migrationBuilder.RenameColumn(
                name: "HousingFloorMaterialOther",
                table: "CrfHouseholds",
                newName: "housing_energy_cooking");

            migrationBuilder.RenameColumn(
                name: "HousingFloorMaterial",
                table: "CrfHouseholds",
                newName: "housing_drinking_water_source_other");

            migrationBuilder.RenameColumn(
                name: "HousingEnergyCookingOther",
                table: "CrfHouseholds",
                newName: "housing_drinking_water_source");

            migrationBuilder.RenameColumn(
                name: "HousingEnergyCooking",
                table: "CrfHouseholds",
                newName: "hh_returnee");

            migrationBuilder.RenameColumn(
                name: "HousingDrinkingWaterSourceOther",
                table: "CrfHouseholds",
                newName: "hh_own_real_estate");

            migrationBuilder.RenameColumn(
                name: "HousingDrinkingWaterSource",
                table: "CrfHouseholds",
                newName: "hh_members_own_non_agric_land");

            migrationBuilder.RenameColumn(
                name: "HasAlternativePhoneNo",
                table: "CrfHouseholds",
                newName: "hh_in_idp_camp");

            migrationBuilder.RenameColumn(
                name: "HHReturnee",
                table: "CrfHouseholds",
                newName: "hh_in_host_community");

            migrationBuilder.RenameColumn(
                name: "HHOwnRealEstate",
                table: "CrfHouseholds",
                newName: "hh_an_idp_household");

            migrationBuilder.RenameColumn(
                name: "HHMembersOwnNonAgricLand",
                table: "CrfHouseholds",
                newName: "has_alternative_phone_no");

            migrationBuilder.RenameColumn(
                name: "HHInIdpCamp",
                table: "CrfHouseholds",
                newName: "gps_location_Altitude");

            migrationBuilder.RenameColumn(
                name: "HHInHostCommunity",
                table: "CrfHouseholds",
                newName: "goats_sheep");

            migrationBuilder.RenameColumn(
                name: "HHAnIdpHousehold",
                table: "CrfHouseholds",
                newName: "gas_stove");

            migrationBuilder.RenameColumn(
                name: "GpsLocationLongitude",
                table: "CrfHouseholds",
                newName: "gps_location_Longitude");

            migrationBuilder.RenameColumn(
                name: "GpsLocationLatitude",
                table: "CrfHouseholds",
                newName: "gps_location_Latitude");

            migrationBuilder.RenameColumn(
                name: "GpsLocationAltitude",
                table: "CrfHouseholds",
                newName: "fourth_name");

            migrationBuilder.RenameColumn(
                name: "GoatsSheep",
                table: "CrfHouseholds",
                newName: "first_name");

            migrationBuilder.RenameColumn(
                name: "GasStove",
                table: "CrfHouseholds",
                newName: "electric_stove");

            migrationBuilder.RenameColumn(
                name: "FourthName",
                table: "CrfHouseholds",
                newName: "district_IDP");

            migrationBuilder.RenameColumn(
                name: "FirstName",
                table: "CrfHouseholds",
                newName: "declaration_third_name");

            migrationBuilder.RenameColumn(
                name: "ElectricStove",
                table: "CrfHouseholds",
                newName: "declaration_second_name");

            migrationBuilder.RenameColumn(
                name: "DistrictIdp",
                table: "CrfHouseholds",
                newName: "declaration_fourth_name");

            migrationBuilder.RenameColumn(
                name: "DeclarationThirdName",
                table: "CrfHouseholds",
                newName: "declaration_first_name");

            migrationBuilder.RenameColumn(
                name: "DeclarationSecondName",
                table: "CrfHouseholds",
                newName: "consent_given");

            migrationBuilder.RenameColumn(
                name: "DeclarationFourthName",
                table: "CrfHouseholds",
                newName: "computer_equipment");

            migrationBuilder.RenameColumn(
                name: "DeclarationFirstName",
                table: "CrfHouseholds",
                newName: "chikcen");

            migrationBuilder.RenameColumn(
                name: "ConsentGiven",
                table: "CrfHouseholds",
                newName: "charcoal_stove");

            migrationBuilder.RenameColumn(
                name: "ComputerEquipment",
                table: "CrfHouseholds",
                newName: "boat_non_monitorized");

            migrationBuilder.RenameColumn(
                name: "Chicken",
                table: "CrfHouseholds",
                newName: "boat_motorized");

            migrationBuilder.RenameColumn(
                name: "CharcoalStove",
                table: "CrfHouseholds",
                newName: "area_agric_land");

            migrationBuilder.RenameColumn(
                name: "BoatNonMonitorized",
                table: "CrfHouseholds",
                newName: "alternative_phone_no");

            migrationBuilder.RenameColumn(
                name: "BoatMotorized",
                table: "CrfHouseholds",
                newName: "air_conditioner");

            migrationBuilder.RenameColumn(
                name: "AreaAgricLand",
                table: "CrfHouseholds",
                newName: "access_to_services_time_to_reach_health_facility");

            migrationBuilder.RenameColumn(
                name: "AlternativePhoneNo",
                table: "CrfHouseholds",
                newName: "access_to_services_primary_school_quranic");

            migrationBuilder.RenameColumn(
                name: "AirConditioner",
                table: "CrfHouseholds",
                newName: "access_to_services_primary_school_non_quranic");

            migrationBuilder.RenameColumn(
                name: "AccessToServicesTimeToReachHealthFacility",
                table: "CrfHouseholds",
                newName: "access_to_services_freq_mobile_clinic_visits");

            migrationBuilder.RenameColumn(
                name: "AccessToServicesPrimarySchoolQuranic",
                table: "CrfHouseholds",
                newName: "access_to_services_distance_health_facility");

            migrationBuilder.RenameColumn(
                name: "AccessToServicesPrimarySchoolNonQuranic",
                table: "CrfHouseholds",
                newName: "access_to_agric_land");

            migrationBuilder.RenameColumn(
                name: "AccessToServicesFreqMobileClinicVisits",
                table: "CrfHouseholds",
                newName: "Unique_ID_No");

            migrationBuilder.RenameColumn(
                name: "AccessToServicesDistanceHealthFacility",
                table: "CrfHouseholds",
                newName: "PARENT_KEY");

            migrationBuilder.RenameColumn(
                name: "AccessToAgricLand",
                table: "CrfHouseholds",
                newName: "IDP_Camp");

            migrationBuilder.RenameColumn(
                name: "Vaccination",
                table: "CrfHouseholdMembers",
                newName: "vaccination");

            migrationBuilder.RenameColumn(
                name: "Treatment",
                table: "CrfHouseholdMembers",
                newName: "treatment");

            migrationBuilder.RenameColumn(
                name: "Sex",
                table: "CrfHouseholdMembers",
                newName: "sex");

            migrationBuilder.RenameColumn(
                name: "Pregnant",
                table: "CrfHouseholdMembers",
                newName: "pregnant");

            migrationBuilder.RenameColumn(
                name: "Malnutrition",
                table: "CrfHouseholdMembers",
                newName: "malnutrition");

            migrationBuilder.RenameColumn(
                name: "Lactating",
                table: "CrfHouseholdMembers",
                newName: "lactating");

            migrationBuilder.RenameColumn(
                name: "Disability",
                table: "CrfHouseholdMembers",
                newName: "disability");

            migrationBuilder.RenameColumn(
                name: "WorkedLast7Days",
                table: "CrfHouseholdMembers",
                newName: "worked_last_7days");

            migrationBuilder.RenameColumn(
                name: "WillingToWorkLast7Days",
                table: "CrfHouseholdMembers",
                newName: "willing_to_work_last7_days");

            migrationBuilder.RenameColumn(
                name: "ThirdMemberName",
                table: "CrfHouseholdMembers",
                newName: "third_member_name");

            migrationBuilder.RenameColumn(
                name: "SerialNumberMother",
                table: "CrfHouseholdMembers",
                newName: "serial_number_mother");

            migrationBuilder.RenameColumn(
                name: "SerialNumberFather",
                table: "CrfHouseholdMembers",
                newName: "serial_number_father");

            migrationBuilder.RenameColumn(
                name: "SectorLast7DaysOther",
                table: "CrfHouseholdMembers",
                newName: "sector_last7days_other");

            migrationBuilder.RenameColumn(
                name: "SectorLast7Days",
                table: "CrfHouseholdMembers",
                newName: "sector_last7days");

            migrationBuilder.RenameColumn(
                name: "SecondMemberName",
                table: "CrfHouseholdMembers",
                newName: "second_member_name");

            migrationBuilder.RenameColumn(
                name: "SchoolingCurrently",
                table: "CrfHouseholdMembers",
                newName: "schooling_currently");

            migrationBuilder.RenameColumn(
                name: "SchooledBefore",
                table: "CrfHouseholdMembers",
                newName: "schooled_before");

            migrationBuilder.RenameColumn(
                name: "RosterKey",
                table: "CrfHouseholdMembers",
                newName: "relationship_to_HoH_other");

            migrationBuilder.RenameColumn(
                name: "RelationshipToHoHOther",
                table: "CrfHouseholdMembers",
                newName: "relationship_to_HoH");

            migrationBuilder.RenameColumn(
                name: "RelationshipToHoH",
                table: "CrfHouseholdMembers",
                newName: "pre_natal_care");

            migrationBuilder.RenameColumn(
                name: "PreNatalCare",
                table: "CrfHouseholdMembers",
                newName: "other_id_type_other");

            migrationBuilder.RenameColumn(
                name: "ParentKey",
                table: "CrfHouseholdMembers",
                newName: "other_id_type_number");

            migrationBuilder.RenameColumn(
                name: "OtherIdTypeOther",
                table: "CrfHouseholdMembers",
                newName: "other_id_type");

            migrationBuilder.RenameColumn(
                name: "OtherIdTypeNumber",
                table: "CrfHouseholdMembers",
                newName: "national_id_no");

            migrationBuilder.RenameColumn(
                name: "OtherIdType",
                table: "CrfHouseholdMembers",
                newName: "mother_resides_in_HH");

            migrationBuilder.RenameColumn(
                name: "NationalIdNo",
                table: "CrfHouseholdMembers",
                newName: "member_serial_no");

            migrationBuilder.RenameColumn(
                name: "MotherResidesInHH",
                table: "CrfHouseholdMembers",
                newName: "marital_status");

            migrationBuilder.RenameColumn(
                name: "MemberSerialNo",
                table: "CrfHouseholdMembers",
                newName: "main_activity_last7days");

            migrationBuilder.RenameColumn(
                name: "MaritalStatus",
                table: "CrfHouseholdMembers",
                newName: "level_of_schooling");

            migrationBuilder.RenameColumn(
                name: "MainActivityLast7Days",
                table: "CrfHouseholdMembers",
                newName: "know_exact_age");

            migrationBuilder.RenameColumn(
                name: "LevelOfSchooling",
                table: "CrfHouseholdMembers",
                newName: "highest_education");

            migrationBuilder.RenameColumn(
                name: "KnowExactAge",
                table: "CrfHouseholdMembers",
                newName: "health_insurance");

            migrationBuilder.RenameColumn(
                name: "HoHMother4thName",
                table: "CrfHouseholdMembers",
                newName: "fourth_member_name");

            migrationBuilder.RenameColumn(
                name: "HoHMother3rdName",
                table: "CrfHouseholdMembers",
                newName: "first_member_name");

            migrationBuilder.RenameColumn(
                name: "HoHMother2ndName",
                table: "CrfHouseholdMembers",
                newName: "father_resides_in_HH");

            migrationBuilder.RenameColumn(
                name: "HoHMother1stName",
                table: "CrfHouseholdMembers",
                newName: "date_of_birth");

            migrationBuilder.RenameColumn(
                name: "HighestEducation",
                table: "CrfHouseholdMembers",
                newName: "chronic_illness");

            migrationBuilder.RenameColumn(
                name: "HealthInsurance",
                table: "CrfHouseholdMembers",
                newName: "can_write");

            migrationBuilder.RenameColumn(
                name: "FourthMemberName",
                table: "CrfHouseholdMembers",
                newName: "can_read");

            migrationBuilder.RenameColumn(
                name: "FirstMemberName",
                table: "CrfHouseholdMembers",
                newName: "agriculture_types");

            migrationBuilder.RenameColumn(
                name: "FatherResidesInHH",
                table: "CrfHouseholdMembers",
                newName: "age_years");

            migrationBuilder.RenameColumn(
                name: "DateOfBirth",
                table: "CrfHouseholdMembers",
                newName: "age_in_months_less_than_1_yr");

            migrationBuilder.RenameColumn(
                name: "ChronicIllness",
                table: "CrfHouseholdMembers",
                newName: "ROSTER_KEY");

            migrationBuilder.RenameColumn(
                name: "CanWrite",
                table: "CrfHouseholdMembers",
                newName: "PARENT_KEY");

            migrationBuilder.RenameColumn(
                name: "CanRead",
                table: "CrfHouseholdMembers",
                newName: "HoH_mother_4th_name");

            migrationBuilder.RenameColumn(
                name: "BirthMonth",
                table: "CrfHouseholdMembers",
                newName: "HoH_mother_3rd_name");

            migrationBuilder.RenameColumn(
                name: "AgricultureTypes",
                table: "CrfHouseholdMembers",
                newName: "HoH_mother_2nd_name");

            migrationBuilder.RenameColumn(
                name: "AgeYears",
                table: "CrfHouseholdMembers",
                newName: "HoH_mother_1st_name");

            migrationBuilder.RenameColumn(
                name: "AgeInMonthsLessThan1Yr",
                table: "CrfHouseholdMembers",
                newName: "Birth_month");
        }
    }
}
