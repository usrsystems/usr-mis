DROP FUNCTION dashboard_registration;
create or replace function dashboard_registration(
      _type_id INT default null
	,_state_id INT default null 
	,_region_id INT default null 
	,_district_id INT default null 
)  RETURNS TABLE (
        households BIGINT,	     
	    male BIGINT,
	    female BIGINT,
        state text,
        statecode text
) 
as $$
begin
    RETURN QUERY  SELECT  COUNT(DISTINCT t0.id) as households,
Sum(case when t3.sex_id =28 then 1 else 0 end) as male,
Sum(case when t3.sex_id =30 then 1 else 0 end) as female,
t2.state as state,t2.state_code  as statecode
 FROM geo_view t2
left JOIN households t1 ON t1.district_id=t2.district_id and t1.type_id=1
LEFT JOIN usr_households t0 ON t0.household_id=t1.id
left join household_members t3 on t3.household_id=t0.household_id 
where (t2.state_id=_state_id or _state_id is null)
and (t2.region_id=_region_id or _region_id is null)
and (t2.district_id=_district_id or _district_id is null)
Group by t2.state,t2.state_code order by t2.state;
end;
$$ language plpgsql;



/*::::::::::::::::::::::::::::::::::::::::::::::::::::::*/
DROP FUNCTION dashboard_registration_by_region;
create or replace function dashboard_registration_by_region(
       _type_id INT default null,  
	_state_id INT default null, 
	_region_id INT default null, 
	_district_id INT default null 
)  RETURNS TABLE (
        households BIGINT,	     
	     male BIGINT,
	    female BIGINT,
        name text,
        code text
) 
as $$
begin
    RETURN QUERY SELECT  COUNT(distinct t0.id) as households,

Sum(case when t3.sex_id =28 then 1 else 0 end) as male,
Sum(case when t3.sex_id =30 then 1 else 0 end) as female,
t2.region as name,t2.region_code  as code
 FROM geo_view t2
left JOIN households t1 ON t1.district_id=t2.district_id and t1.type_id=1
LEFT JOIN usr_households t0 ON t0.household_id=t1.id
left join household_members t3 on t3.household_id=t0.household_id 
Group by t2.region,t2.region_code order by t2.region;
end;
$$ language plpgsql;
/*:::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/
DROP FUNCTION dashboard_registration_by_districts;
create or replace function dashboard_registration_by_districts(
         _type_id INT default null,  
	_state_id INT default null, 
	_region_id INT default null, 
	_district_id INT default null
)  RETURNS TABLE (
        households BIGINT,
	     
	     male BIGINT,
	    female BIGINT,
        name text,
        code text
) 
as $$
begin
    RETURN QUERY SELECT  COUNT(distinct t0.id) as households,

Sum(case when t3.sex_id =28 then 1 else 0 end) as male,
Sum(case when t3.sex_id =30 then 1 else 0 end) as female,
t2.district as name,t2.district_code  as code
 FROM geo_view t2
left JOIN households t1 ON t1.district_id=t2.district_id and t1.type_id=1
LEFT JOIN usr_households t0 ON t0.household_id=t1.id
left join household_members t3 on t3.household_id=t0.household_id 
Group by t2.district,t2.district_code order by t2.district;
end;
$$ language plpgsql;
/*:::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/


DROP FUNCTION dashboard_registration_state;
create or replace function dashboard_registration_state(
        _type_id INT default null,  
	_state_id INT default null, 
	_region_id INT default null, 
	_district_id INT default null
)  RETURNS TABLE (
         households BIGINT,
	     male BIGINT,
	    female BIGINT,
        name text,
        code text
) 
as $$
begin
RETURN QUERY 

SELECT  COUNT(distinct t0.id) as households,

Sum(case when t3.sex_id =28 then 1 else 0 end) as male,
Sum(case when t3.sex_id =30 then 1 else 0 end) as female,
t2.region as name,t2.region_code as code
FROM geo_view t2
left JOIN households t1 ON t1.district_id=t2.district_id and t1.type_id=1
LEFT JOIN usr_households t0 ON t0.household_id=t1.id
left join household_members t3 on t3.household_id=t0.household_id 
Group by t2.state,t2.state_code order by t2.state;
end;
$$ language plpgsql;

/*:::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/


DROP FUNCTION dashboard_registration_health;
create or replace function dashboard_registration_health(
        _type_id INT default null,  
	_state_id INT default null, 
	_region_id INT default null, 
	_district_id INT default null   
)  RETURNS TABLE (
	    
        VaccinationYes BIGINT,
	    VaccinationNo BIGINT,
	    DisabilityYes BIGINT,
	    DisabilityNo BIGINT,
        ChronicIllnessYes BIGINT,
	    ChronicIllnessNo BIGINT,
	    InsuranceYes BIGINT,
	    InsuranceNo BIGINT
) 
as $$
begin  RETURN QUERY select 
Sum(case when t1.has_received_vaccine_id =5 then 1 else 0 end) as VaccinationYes,
Sum(case when t1.has_received_vaccine_id =6 then 1 else 0 end) as VaccinationNo,
Sum(case when t1.has_disability_id =5 then 1 else 0 end) as DisabilityYes,
Sum(case when t1.has_disability_id =6 then 1 else 0 end) as DisabilityNo,
Sum(case when t1.has_chronic_illness_id =5 then 1 else 0 end) as ChronicIllnessYes,
Sum(case when t1.has_chronic_illness_id =6 then 1 else 0 end) as ChronicIllnessNo,
Sum(case when t1.has_health_insurance_id =5 then 1 else 0 end) as InsuranceYes,
Sum(case when t1.has_health_insurance_id =6 then 1 else 0 end) as InsuranceNo
from household_members t1 
inner join usr_households t0 on t0.household_id=t1.household_id
inner join households t3 on t3.id=t0.household_id
inner join geo_view t2 on t2.district_id=t3.district_id
where (t2.state_id=_state_id or _state_id is null)
and (t2.region_id=_region_id or _region_id is null)
and (t2.district_id=_district_id or _district_id is null) ;
end;
$$ language plpgsql;

/*:::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/

DROP FUNCTION dashboard_registration_education;
create or replace function dashboard_registration_education(
       _type_id INT default null,  
	_state_id INT default null, 
	_region_id INT default null, 
	_district_id INT default null    
)  RETURNS TABLE (
	    
        ReadYes BIGINT,
	    ReadNo BIGINT,
	    WriteYes BIGINT,
	    WriteNo BIGINT,
        AttendedSchoolMale BIGINT,
	    AttendedSchoolFemale BIGINT,
	    NeverAttendedSchoolMale BIGINT,
	    NeverAttendedSchoolFemale BIGINT,
		AttendingSchoolMale BIGINT,
	    AttendingSchoolFemale BIGINT,
		PreSchool BIGINT,
		LowerPrimary BIGINT,
		UpperPrimary BIGINT,
		Secondary BIGINT,
	    PostSecondary BIGINT
) 
as $$
begin  RETURN QUERY
select 
Sum(case when t1.member_can_read_id =5 then 1 else 0 end) as ReadYes,
Sum(case when t1.member_can_read_id =6 then 1 else 0 end) as ReadNo,
Sum(case when t1.member_can_write_id =5 then 1 else 0 end) as WriteYes,
Sum(case when t1.member_can_write_id =6 then 1 else 0 end) as WriteNo,
Sum(case when t1.has_attended_school_id =5 and t1.sex_id =28 then 1 else 0 end) as AttendedSchoolMale,
Sum(case when t1.has_attended_school_id =5 and t1.sex_id =30 then 1 else 0 end) as AttendedSchoolFemale,
Sum(case when t1.has_attended_school_id =6 and t1.sex_id =28 then 1 else 0 end) as NeverAttendedSchoolMale,
Sum(case when t1.has_attended_school_id =6 and t1.sex_id =30 then 1 else 0 end) as NeverAttendedSchoolFemale,
Sum(case when t1.is_attending_school_id =5 and t1.sex_id =28 then 1 else 0 end) as AttendingSchoolMale,
Sum(case when t1.is_attending_school_id =5 and t1.sex_id =30 then 1 else 0 end) as AttendingSchoolFemale,
Sum(case when t1.highest_school_level_id =24 then 1 else 0 end) as PreSchool,
Sum(case when t1.highest_school_level_id =25 then 1 else 0 end) as LowerPrimary,
Sum(case when t1.highest_school_level_id =26 then 1 else 0 end) as UpperPrimary,
Sum(case when t1.highest_school_level_id =27 then 1 else 0 end) as Secondary,
Sum(case when t1.highest_school_level_id =29 then 1 else 0 end) as PostSecondary
from household_members t1 
inner join usr_households t0 on t0.household_id=t1.household_id
inner join households t3 on t3.id=t0.household_id
inner join geo_view t2 on t2.district_id=t3.district_id
where (t2.state_id=_state_id or _state_id is null)
and (t2.region_id=_region_id or _region_id is null)
and (t2.district_id=_district_id or _district_id is null);
end;
$$ language plpgsql;

/*:::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/

DROP FUNCTION dashboard_registration_employment;
create or replace function dashboard_registration_employment(
      _type_id INT default null,  
	_state_id INT default null, 
	_region_id INT default null, 
	_district_id INT default null
    
)  RETURNS TABLE (
	    
        WorkedInMonthYes BIGINT,
	    WorkedInMonthNo BIGINT,	   
        JobSearchingYes BIGINT,
	    JobSearchingNo BIGINT,
	Tourism BIGINT,
	Mining BIGINT,
	Fishing BIGINT,
	Agriculture BIGINT,
	Telecom BIGINT,
	Other BIGINT
    
	
	) 
as $$
begin  RETURN QUERY
select 
Sum(case when t1.has_worked_in_month_id =5 then 1 else 0 end) as WorkedInMonthYes,
Sum(case when t1.has_worked_in_month_id =6 then 1 else 0 end) as WorkedInMonthNo,
Sum(case when t1.is_job_searching_id =5 then 1 else 0 end) as JobSearchingYes,
Sum(case when t1.is_job_searching_id =6 then 1 else 0 end) as JobSearchingNo,
Sum(case when t1.sector_id =34 then 1 else 0 end) as Tourism,
Sum(case when t1.sector_id =35 then 1 else 0 end) as Mining,
Sum(case when t1.sector_id =36 then 1 else 0 end) as Fishing,
Sum(case when t1.sector_id =37 then 1 else 0 end) as Agriculture,
Sum(case when t1.sector_id =301 then 1 else 0 end) as Telecom,
Sum(case when t1.sector_id =302 then 1 else 0 end) as Other
/*Sum(case when t1.month_main_activity_id =132 or t1.year_main_activity_id=132 then 1 else 0 end) as WageLabor,
Sum(case when t1.month_main_activity_id =133 or t1.year_main_activity_id=133 then 1 else 0 end) as InKind,
Sum(case when t1.month_main_activity_id =134 or t1.year_main_activity_id=134 then 1 else 0 end) as NonFarmOwn,
Sum(case when t1.month_main_activity_id =135 or t1.year_main_activity_id=135 then 1 else 0 end) as Farming,
Sum(case when t1.month_main_activity_id =136 or t1.year_main_activity_id=136 then 1 else 0 end) as Herding,
Sum(case when t1.month_main_activity_id =137 or t1.year_main_activity_id=137 then 1 else 0 end) as HuntingFishing,
Sum(case when t1.month_main_activity_id =138 or t1.year_main_activity_id=138 then 1 else 0 end) as FamilyFarm,
Sum(case when t1.month_main_activity_id =139 or t1.year_main_activity_id=139 then 1 else 0 end) as Unpaid
*/
from household_members t1 
inner join households t3 on t3.id=t0.household_id
inner join geo_view t2 on t2.district_id=t3.district_id
where (t2.state_id=_state_id or _state_id is null)
and (t2.region_id=_region_id or _region_id is null)
and (t2.district_id=_district_id or _district_id is null) ;
end;
$$ language plpgsql;

/*:::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/

DROP FUNCTION dashboard_registration_land;
create or replace function dashboard_registration_land(
       _type_id INT default null,  
	_state_id INT default null, 
	_region_id INT default null, 
	_district_id INT default null
    
)  RETURNS TABLE (
	    
    LandAccessYes BIGINT,
	LandAccessNo BIGINT,
	Owned BIGINT,
	Rented BIGINT,
	Free BIGINT,
	Community BIGINT,
	NGOs BIGINT,
	Other BIGINT
) 
as $$
begin  RETURN QUERY
select 
Sum(case when t1.has_land_access_id =5 then 1 else 0 end) as LandAccessYes,
Sum(case when t1.has_land_access_id =6 then 1 else 0 end) as LandAccessNo,
Sum(case when t1.land_ownership_id =89 then 1 else 0 end) as Owned,
Sum(case when t1.land_ownership_id =90 then 1 else 0 end) as Rented,
Sum(case when t1.land_ownership_id =91 then 1 else 0 end) as Free,
Sum(case when t1.land_ownership_id =92 then 1 else 0 end) as Community,
Sum(case when t1.land_ownership_id =93 then 1 else 0 end) as NGOs,
Sum(case when t1.land_ownership_id =94 then 1 else 0 end) as Other
from household_characteristics t1 
inner join usr_households t0 on t0.household_id=t1.household_id
inner join households t3 on t3.id=t0.household_id
inner join geo_view t2 on t2.district_id=t3.district_id
where (t2.state_id=_state_id or _state_id is null)
and (t2.region_id=_region_id or _region_id is null)
and (t2.district_id=_district_id or _district_id is null) ;
end;
$$ language plpgsql;


DROP FUNCTION dashboard_registration_assets;
create or replace function dashboard_registration_assets(
    _type_id INT default null , 
	_state_id INT default null, 
	_region_id INT default null, 
	_district_id INT default null
    
)  RETURNS TABLE (
        Car BIGINT,
	    Motorcycle BIGINT,
        Truck BIGINT,
	    Tractor BIGINT,
	    MotorBoat BIGINT,
	    NonMotorBoat BIGINT,
		Cattle BIGINT,
		Goats  BIGINT,
	    Chickens BIGINT,
		Horses BIGINT,
		Camels BIGINT,
		Donkeys BIGINT,
		Poultry  BIGINT
) 
as $$
begin  RETURN QUERY
select 
Sum(case when t1.asset_id =104 then 1 else 0 end) as Car,
Sum(case when t1.asset_id =105 then 1 else 0 end) as Motorcycle,
Sum(case when t1.asset_id =106 then 1 else 0 end) as Truck,
Sum(case when t1.asset_id =107 then 1 else 0 end) as Tractor,
Sum(case when t1.asset_id =108 then 1 else 0 end) as MotorBoat,
Sum(case when t1.asset_id =109 then 1 else 0 end) as NonMotorBoat,
Sum(case when t1.asset_id =97 then 1 else 0 end) as Cattle,
Sum(case when t1.asset_id =98 then 1 else 0 end) as Goats,
Sum(case when t1.asset_id =99 then 1 else 0 end) as Chickens,
Sum(case when t1.asset_id =100 then 1 else 0 end) as Horses,
Sum(case when t1.asset_id =101 then 1 else 0 end) as Camels,
Sum(case when t1.asset_id =102 then 1 else 0 end) as Donkeys,
Sum(case when t1.asset_id =103 then 1 else 0 end) as Poultry

from household_assets t1
inner join usr_households t0 on t0.household_id=t1.household_id
inner join households t3 on t3.id=t0.household_id
inner join geo_view t2 on t2.district_id=t3.district_id
where (t2.state_id=_state_id or _state_id is null)
and (t2.region_id=_region_id or _region_id is null)
and (t2.district_id=_district_id or _district_id is null) ;
end;
$$ language plpgsql;

/*:::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/

 DROP FUNCTION dashboard_registration_services;
create or replace function dashboard_registration_services(
        _type_id INT default null,  
	_state_id INT default null, 
	_region_id INT default null, 
	_district_id INT default null
    
)  RETURNS TABLE (
        PrimarySchoolYes BIGINT,
	    PrimarySchoolNo BIGINT,
        HealthFacilityYes BIGINT,
	    HealthFacilityNo BIGINT,
	   
		Monthly  BIGINT,
		Once24  BIGINT,
		Twice  BIGINT,
		Yearly  BIGINT,
		YearLess  BIGINT,
		Never  BIGINT
	  
) 
as $$
begin  RETURN QUERY
select 
Sum(case when t1.primary_school_nearby_id =5 then 1 else 0 end) as PrimarySchoolYes,
Sum(case when t1.primary_school_nearby_id =6 then 1 else 0 end) as PrimarySchoolNo,
Sum(case when t1.quranic_school_near_by_id =5 then 1 else 0 end) as QuranicSchoolNearByYes,
Sum(case when t1.quranic_school_near_by_id =6 then 1 else 0 end) as QuranicSchoolNearByNo,
Sum(case when t1.clinic_frequency_id =110 then 1 else 0 end) as Monthly,
Sum(case when t1.clinic_frequency_id =111 then 1 else 0 end) as Once24,
Sum(case when t1.clinic_frequency_id =112 then 1 else 0 end) as Twice,
Sum(case when t1.clinic_frequency_id =113 then 1 else 0 end) as Yearly,
Sum(case when t1.clinic_frequency_id =114 then 1 else 0 end) as YearLess,
Sum(case when t1.clinic_frequency_id =115 then 1 else 0 end) as Never
from household_services t1
inner join usr_households t0 on t0.household_id=t1.household_id
inner join households t3 on t3.id=t0.household_id
inner join geo_view t2 on t2.district_id=t3.district_id
where (t2.state_id=_state_id or _state_id is null)
and (t2.region_id=_region_id or _region_id is null)
and (t2.district_id=_district_id or _district_id is null) ;
end;
$$ language plpgsql;

/*:::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/
DROP FUNCTION dashboard_registration_housing;
create or replace function dashboard_registration_housing(
     _type_id INT default null  ,
	_state_id INT default null, 
	_region_id INT default null, 
	_district_id INT default null
    
)  RETURNS TABLE (
        Apartment BIGINT,
	    SeparatedHouse BIGINT,
        Buus BIGINT,
	    Cariish BIGINT,
		Jingaad BIGINT,
		Tent BIGINT,
		HouseOther BIGINT,
	
		Own BIGINT,
		Rent BIGINT,
		Work BIGINT,
		RelativeFriend BIGINT,
		Temporary BIGINT,
	
	    IsIdpHouseholdYes BIGINT,
	    IsIdpHouseholdNo BIGINT,
	
		HasToiletYes BIGINT,
		HasToiletNo BIGINT,
	
		Flush BIGINT,
		NonFlush BIGINT,
		PitLatrine BIGINT,
	    ToiletOther BIGINT,
	HomePiped BIGINT,
	CompoundPiped BIGINT,
	PublicTap BIGINT,
	TubeWell BIGINT,
	Well BIGINT,
	Spring BIGINT,
	WaterCatchment BIGINT,
	Rainwater BIGINT,
	DonkeyCarts BIGINT,
	Tanker BIGINT,
	SurfaceWater BIGINT,
	Other BIGINT,

	Wood BIGINT,
	Gas BIGINT,
	Electricity BIGINT,
	Biogas BIGINT,
	Solar BIGINT,
	Dung BIGINT,
	EnergyOther BIGINT
) 
as $$
begin  RETURN QUERY
select 
Sum(case when t1.house_type_id =38 then 1 else 0 end) as Apartment,
Sum(case when t1.house_type_id =39 then 1 else 0 end) as SeparatedHouse,
Sum(case when t1.house_type_id =40 then 1 else 0 end) as Buus,
Sum(case when t1.house_type_id =41 then 1 else 0 end) as Cariish,
Sum(case when t1.house_type_id =42 then 1 else 0 end) as Jingaad,
Sum(case when t1.house_type_id =43 then 1 else 0 end) as Tent,
Sum(case when t1.house_type_id =44 then 1 else 0 end) as Other,
Sum(case when t1.house_ownership_id =45 then 1 else 0 end) as Own,
Sum(case when t1.house_ownership_id =46 then 1 else 0 end) as Rent,
Sum(case when t1.house_ownership_id =47 then 1 else 0 end) as Work,
Sum(case when t1.house_ownership_id =48 then 1 else 0 end) as RelativeFriend,
Sum(case when t1.house_ownership_id =49 then 1 else 0 end) as Temporary,

Sum(case when t1.is_living_in_idp_camp_id =5 then 1 else 0 end) as IsIdpHouseholdYes,
Sum(case when t1.is_living_in_idp_camp_id =6 then 1 else 0 end) as IsIdpHouseholdNo,

Sum(case when t1.has_toilet_facility_id =5 then 1 else 0 end) as HasToiletYes,
Sum(case when t1.has_toilet_facility_id =6 then 1 else 0 end) as HasToiletNo,

Sum(case when t1.toilet_id =72 then 1 else 0 end) as Flush,
Sum(case when t1.toilet_id =73 then 1 else 0 end) as NonFlush,
Sum(case when t1.toilet_id =74 then 1 else 0 end) as PitLatrine,
Sum(case when t1.toilet_id =75 then 1 else 0 end) as ToiletOther,


Sum(case when t1.water_source_id =50 then 1 else 0 end) as HomePiped,
Sum(case when t1.water_source_id =51 then 1 else 0 end) as CompoundPiped,
Sum(case when t1.water_source_id =52 then 1 else 0 end) as PublicTap,
Sum(case when t1.water_source_id =53 then 1 else 0 end) as TubeWell,
Sum(case when t1.water_source_id =54 then 1 else 0 end) as Well,
Sum(case when t1.water_source_id =56 then 1 else 0 end) as Spring,
Sum(case when t1.water_source_id =57 then 1 else 0 end) as WaterCatchment,
Sum(case when t1.water_source_id =58 then 1 else 0 end) as Rainwater,
Sum(case when t1.water_source_id =59 then 1 else 0 end) as DonkeyCarts,
Sum(case when t1.water_source_id =60 then 1 else 0 end) as Tanker,
Sum(case when t1.water_source_id =61 then 1 else 0 end) as SurfaceWater,
Sum(case when t1.water_source_id =62 then 1 else 0 end) as WaterOther,

Sum(case when t1.energy_source_id =122 then 1 else 0 end) as Wood,
Sum(case when t1.energy_source_id =123 then 1 else 0 end) as Gas,
Sum(case when t1.energy_source_id =124 then 1 else 0 end) as Electricity,
Sum(case when t1.energy_source_id =125 then 1 else 0 end) as Biogas,
Sum(case when t1.energy_source_id =126 then 1 else 0 end) as Solar,
Sum(case when t1.energy_source_id =127 then 1 else 0 end) as Dung,
Sum(case when t1.energy_source_id =128 then 1 else 0 end) as EnergyOther

from household_characteristics t1
inner join usr_households t0 on t0.household_id=t1.household_id
inner join households t3 on t3.id=t0.household_id
inner join geo_view t2 on t2.district_id=t3.district_id
where (t2.state_id=_state_id or _state_id is null)
and (t2.region_id=_region_id or _region_id is null)
and (t2.district_id=_district_id or _district_id is null) ;
end;
$$ language plpgsql;

