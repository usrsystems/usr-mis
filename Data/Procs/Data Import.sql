--DROP FUNCTION data_import_households_set;
create or replace FUNCTION data_import_households_set(
   _file_id VARCHAR  default null
  
 )  RETURNS integer
language plpgsql as
 $$
declare _status_id integer;
BEGIN
_status_id:=(select id from system_code_detail_view where parent_code='CVS' AND code='Pending');


/*

is_nomad_household_id
*/

INSERT INTO public.households(ref_id,scope_household_id,
registration_period_id, district_id,community_id,members_count,survey_date
 --,identity_type_id, identity_number,first_name,middle_name, last_name, other_names,address,phone_ownership_id,survey_location, 
 ,is_applicant_head_id,gps_longitude, gps_latitude, registration_centre_id,status_id, enumerator_id, 
 phone_number,other_phone_number,survey_consented_id, is_active, created_on, created_by_id,type_id)


	
SELECT Key,household_id,1 registration_period_id,t2.district_id,t5.community_id AS community_id,t1.no_of_members_in_hh, TO_DATE(t1.registration_date,'yyyy-mm-dd')--TO_DATE(t1.registration_date,'dd/mm/yyyy'),
,t3.id applicant_is_head,t1.gps_location_latitude,t1.gps_location_longitude, 1 AS registration_centre_id,116 status_id,1 enumerator_id
 ,t1.main_mobile_no,t1.mobile_no_alternative,t4.id consent_given,true is_active,CURRENT_DATE,'8027e130-c299-443a-8fd6-5da19f9b60ad' created_by_id, 1 type_id
 FROM wfp_households t1
INNER JOIN geo_view t2 ON t1.state=t2.state AND t2.region=t1.region AND t2.district=t1.district
inner JOIN system_code_details t3 ON  TRIM(LOWER(t3.description))=TRIM(LOWER(t1.applicant_is_head)) and t3.system_code_Id=3 --Boolean Answers
inner JOIN system_code_details t4 ON  TRIM(LOWER(t4.description))=  TRIM(LOWER(t1.consent_given)) and t4.system_code_Id=3 --Boolean Answers
inner join geo_view_community t5 ON t1.state=t5.state AND t5.region=t1.region AND t5.district=t1.district and t5.community=t1.village
;

--select TO_DATE(t1.registration_date,'yyyy-mm-dd') from wfp_households t1

-- delete from TO_DATE(t1.registration_date,'dd/mm/yyyy')

/*::::::::::::::::::::::::::::::Households:::::::::::::::::::::::::::::::*/
 
INSERT INTO public.household_characteristics(household_id, 
house_type_id, 
house_ownership_id, is_idp_household_id, is_living_in_idp_camp_id,is_non_idp_living_around_camp_id, is_household_returnee_id,
water_source_id, electricity_source_id,energy_source_id, has_toilet_facility_id, toilet_id, number_of_rooms,is_toilet_facility_shared_other_id,toilet_facility_shared_by
,roof_material_id,floor_material_id,change_living_arrangment_id,has_land_access_id, total_plots_area,unit_of_measure_id, land_ownership_id, has_non_agricultural_land_id, has_real_estate_id, 
	--non_agricultural_land_total_plots_area, non_agricultural_land_unit_of_measure_id, toilet_other, water_source_other, land_ownership_other, floor_other, roof_other, house_ownership_other
--,

----Section 7: Household livelihood and sources of income 
head_on_livestock_months_away,any_member_fish_id, house_hold_raise_livestock_id ,is_nomad_household_id
	 -- ,electricity_source_other, energy_source_other, has_toilet_facility_other,house_type_other
	 )
 SELECT 
h.id as household_id, 
COALESCE(t2.id,44) house_type_id, --If Null, then Other
--,lower(trim(t1.housing_housetype))
t3.id AS house_ownership_id,t4.id AS is_idp_household_id,t5.id is_living_in_idp_camp_id,t25.id as is_non_idp_living_around_camp_id,t6.id is_household_returnee_id,
COALESCE(t7.id,64) water_source_id,COALESCE(t8.id,71) electricity_source_id,COALESCE(t9.id,128) energy_source_id,t10.id has_toilet_facility_id,t11.id toilet_id,housing_rooms number_of_rooms,
 t12.id is_toilet_facility_shared_other_id,t1.housing_no_hh_sharing_toilet, t13.id roof_material_id,t14.id floor_material_id,t23.id change_living_arrangment_id,
 t16.id has_land_access_id,t1.sources_of_income_area_agric_land total_plots_area,t17.id unit_of_measure_id,t18.id land_ownership_id,t19.id has_non_agricultural_land_id,t20.id AS has_real_estate_id
 
 ----Section 7: Household livelihood and sources of income 
 ,t1.livelihood_no_months_hh_head_away head_on_livestock_months_away,t21.id as any_member_fish_id,t22.id AS house_hold_raise_livestock_id,t23.id AS is_nomad_household_id
 
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key
LEFT 	JOIN system_code_details t2 ON TRIM(LOWER(t2.description))=TRIM(LOWER(t1.housing_housetype))
INNER 	JOIN system_code_details t3 ON TRIM(LOWER(t3.description))=TRIM(LOWER(t1.housing_living_arrangement))
INNER 	JOIN system_code_details t4 ON TRIM(LOWER(t4.description))=TRIM(LOWER(t1.housing_hh_an_idp_household)) and t4.system_code_Id=3 --Boolean Answers
INNER 	JOIN system_code_details t5 ON TRIM(LOWER(t5.description))=TRIM(LOWER(t1.housing_hh_in_idp_camp)) and t5.system_code_Id=3 --Boolean Answers
INNER 	JOIN system_code_details t6 ON TRIM(LOWER(t6.description))=TRIM(LOWER(t1.housing_hh_returnee)) and t6.system_code_Id=3 --Boolean Answers
LEFT 	JOIN system_code_details t7 ON TRIM(LOWER(t7.description))=TRIM(LOWER(t1.housing_drinking_water_source))
LEFT 	JOIN system_code_details t8 ON TRIM(LOWER(t8.description))=TRIM(LOWER(t1.housing_lighting_source))
LEFT 	JOIN system_code_details t9 ON TRIM(LOWER(t9.description))=TRIM(LOWER(t1.housing_energy_cooking)) and t9.system_code_Id=24 --Cooking enegry source
INNER 	JOIN system_code_details t10 ON TRIM(LOWER(t10.description))=TRIM(LOWER(t1.housing_toilet_present)) and t10.system_code_Id=3 --Boolean Answers
LEFT 	JOIN system_code_details t11 ON TRIM(LOWER(t11.description))=TRIM(LOWER(t1.housing_toilet_type)) 
LEFT 	JOIN system_code_details t12 ON TRIM(LOWER(t12.description))=TRIM(LOWER(t1.housing_toilet_shared_with_other_hhs)) and t12.system_code_Id=3 --Boolean Answers
LEFT 	JOIN system_code_detail_view t13 ON t13.parent_code='RoofMaterial' and TRIM(LOWER(t13.description))=TRIM(LOWER(t1.housing_roof_material))
LEFT 	JOIN system_code_detail_view t14 ON  t13.parent_code='FloorMaterial' AND  TRIM(LOWER(t14.description))=TRIM(LOWER(t1.housing_floor_material))
INNER 	JOIN system_code_details t16 ON TRIM(LOWER(t16.description))=TRIM(LOWER(t1.sources_of_income_access_to_agric_land)) and t16.system_code_Id=3
LEFT 	JOIN system_code_details t17 ON TRIM(LOWER( t17.description))=TRIM(LOWER(t1.sources_of_income_unit_of_land_measure))
LEFT 	JOIN system_code_details t18 ON TRIM(LOWER(t18.description))=TRIM(LOWER(t1.sources_of_income_land_tenure))
INNER  JOIN system_code_details t19 ON TRIM(LOWER(t19.description))=TRIM(LOWER(t1.sources_of_income_hh_members_own_non_agric_land)) and t19.system_code_Id=3
INNER  JOIN system_code_details t20 ON TRIM(LOWER(t20.description))=TRIM(LOWER(t1.sources_of_income_hh_own_real_estate)) and t20.system_code_Id=3
INNER  JOIN system_code_details t21 ON TRIM(LOWER(t21.description))=TRIM(LOWER(t1.livelihood_engage_fishing)) and t21.system_code_Id=3
INNER  JOIN system_code_details t22 ON TRIM(LOWER(t22.description))=TRIM(LOWER(t1.sources_of_income_raise_livestock)) and t22.system_code_Id=3
INNER   JOIN system_code_details t23 ON TRIM(LOWER(t23.description))=TRIM(LOWER(t1.housing_members_move)) and t23.system_code_Id=3
LEFT  JOIN system_code_details t25 ON TRIM(LOWER(t25.description))=TRIM(LOWER(t1.housing_hh_in_host_community)) and t25.system_code_Id=3;

 
 /*::::::::::::::::Section 9: Access to services::::::::::::::::::::*/
 
 INSERT INTO public.household_services(household_id, primary_school_nearby_id,quranic_school_near_by_id,health_facility_travel_time_id, clinic_frequency_id, health_facility_distance)
 SELECT h.id as household_id, t2.id AS primary_school_nearby_id,t3.id AS quranic_school_near_by_id,t4.id AS health_facility_travel_time_id,
 t5.id AS clinic_frequency_id,t1.access_to_services_distance_health_facilitykm AS health_facility_distance
 FROM wfp_households t1
 INNER 	JOIN households h on h.ref_id=t1.Key
INNER JOIN system_code_details t2 ON TRIM(LOWER(t2.description))=TRIM(LOWER(t1.access_to_services_primary_school_non_quranic)) and t2.system_code_Id=3
INNER JOIN system_code_details t3 ON TRIM(LOWER(t3.description))=TRIM(LOWER(t1.access_to_services_primary_school_quranic)) and t3.system_code_Id=3
LEFT JOIN system_code_details t4 ON TRIM(LOWER(t4.description))=TRIM(LOWER(t1.access_to_services_time_to_reach_health_facility))
LEFT JOIN system_code_details t5 ON TRIM(LOWER(t5.description))=TRIM(LOWER(t1.access_to_services_freq_mobile_clinic_visits)) and t5.system_code_Id=21; 
 

 /*::::::::::::::::Income::::::::::::::::::::*/

 INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,19 asset_type_id,COALESCE(t1.count_cattle,0)
FROM wfp_households t1 
INNER JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Cattle';

 
 INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,19 asset_type_id,COALESCE(t1.count_goats_sheep,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Goats or sheep';


 INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,19 asset_type_id,COALESCE(t1.count_chikcen,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Chickens';

 
  INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,19 asset_type_id,COALESCE(t1.count_horses,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Horses';

 
  INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,19 asset_type_id,COALESCE(t1.count_camels,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Camels';

 
  INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,19 asset_type_id,COALESCE(t1.count_donkeys,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Donkeys';



-- Durable Assets
  INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,COALESCE(t1.count_air_conditioner,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Air conditioner';


  INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,COALESCE(t1.count_refrigerator,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Refrigerator';

   INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,COALESCE(t1.count_washing_machine,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Washing machine';

 
   INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,COALESCE(t1.count_charcoal_stove,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Charcoal stove';

 
   INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,COALESCE(t1.count_electric_stove,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Electric stove or hot plate';



   INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,COALESCE(t1.count_gas_stove,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Gas stove';


   INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,COALESCE(t1.count_television,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='TV';


   INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,COALESCE(t1.count_computer_equipment,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Computer equipment and accessories';


  INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,COALESCE(t1.count_satellite_dish,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Satellite dish';


  INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,COALESCE(t1.count_generator,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Generator';



  INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,COALESCE(t1.count_solar_panel,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Solar panel';



  INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,COALESCE(t1.count_car,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Car';

 
   INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,COALESCE(t1.count_motorcycle,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Motorcycle or scooter';

 
INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,COALESCE(t1.count_truck,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Truck';


  INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,COALESCE(t1.count_mini_bus,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Mini-bus';

 
   INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,COALESCE(t1.count_tractor,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Tractor, other motorized agricultural equipment';

 
   INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,COALESCE(t1.count_boat_motorized,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Boat with a motor';


   INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,COALESCE(t1.count_boat_non_monitorized,0)
FROM wfp_households t1 
INNER 	JOIN households h on h.ref_id=t1.Key 
INNER JOIN system_code_details t2 ON t2.description='Non-motorized boat';




/**********Sources of income****************************/

with x as(SELECT t1.id,unnest(string_to_array(livelihood_income_sources,';')) 
from households t1
inner join wfp_households t2 on t2.Key=t1.ref_id
)
INSERT INTO public.household_incomes(household_id, income_type_id)
select x.id,t2.id from x
inner join system_code_detail_view t2 on t2.parent_code='Sources of income' and trim(t2.description)=trim(x.unnest);


/********* Movement  Months****************/
with x as(SELECT t1.id,unnest(string_to_array(housing_movement_months,' ')) 
from households t1
inner join wfp_households t2 on t2.Key=t1.ref_id
)
INSERT INTO public.household_months_away(household_id, month_id)
select x.id,t2.id from x
inner join system_code_detail_view t2 on t2.parent_code='Months' and trim(t2.description)=trim(x.unnest);


RETURN 1;

END;$$;

 /*:::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/

--DROP FUNCTION data_import_households_set;
create or replace FUNCTION data_import_members_set(
   _file_id VARCHAR  default null
  
 )  RETURNS integer
language plpgsql as
 $$
declare _status_id integer;
BEGIN
_status_id:=(select id from system_code_detail_view where parent_code='CVS' AND code='Pending');



INSERT INTO public.household_members(household_id, ref_id, serial_no, serial_number,
--identity_type_id,mother_id,father_id
 identity_number, first_name,middle_name, last_name,sex_id, date_of_birth, relationship_id,is_mother_resident_id, mother_serial_number, is_father_resident_id, father_serial_number,
	 marital_status_id, is_pregnant_lactating_id, member_can_read_id, member_can_write_id, is_attending_school_id, current_school_level_id, has_attended_school_id, highest_school_level_id,
	  is_malnutritioned_id, has_received_treatment_id, has_received_vaccine_id, has_disability_id, has_chronic_illness_id, has_health_insurance_id, has_worked_in_month_id, month_main_activity_id, 
	  sector_id, is_job_searching_id, has_received_pre_natal_care_id
	  --, relationship_other, sector_other,
	  )

SELECT 
h.id as household_id,t1.key,t1.member_serial_no,t1.member_serial_no,national_id_no,first_member_name,second_member_name,third_member_name,t3.id sex_id,date_of_birth,t4.id relationship_id,
t6.id AS is_mother_resident_id,serial_number_mother,t8.id AS is_father_resident_id,serial_number_father,t9.id AS marital_status_id,t10.id AS is_pregnant_lactating_id,
t11.id AS member_can_read_id,t12.id AS member_can_write_id,t13.id AS is_attending_school_id,t14.id AS current_school_level_id,t15.id AS has_attended_school_id,t16.id AS highest_school_level_id,
t17.id as is_malnutritioned_id,t18.id AS has_received_treatment_id,t19.id AS has_received_vaccine_id,t20.id AS has_disability_id,t21.id AS has_chronic_illness_id,t22.Id AS has_health_insurance_id,
t23.id AS has_worked_in_month_id,t24.Id AS month_main_activity_id,t25.id AS sector_id,t26.id AS is_job_searching_id,t27.id AS has_received_pre_natal_care_id
FROM wfp_household_members t1
INNER JOIN households h on h.ref_id=t1.Key
INNER JOIN  system_code_details t3 ON TRIM(LOWER(t3.description))=TRIM(LOWER(t1.sex))
INNER JOIN  system_code_detail_view t4 ON TRIM(LOWER(t4.description))=TRIM(LOWER(t1.relationship)) and t4.parent_code='Relationship'
--INNER JOIN  system_code_details t5 ON t5.description))=TRIM(LOWER(t1.mother_alive
LEFT JOIN  system_code_details t6 ON TRIM(LOWER(t6.description))=TRIM(LOWER(t1.mother_resides_in_HH)) and t6.system_code_Id=3 --Boolean Answers
--INNER JOIN  system_code_details t7 ON t7.description))=TRIM(LOWER(t1.father_alive
LEFT JOIN  system_code_details t8  ON TRIM(LOWER(t8.description))=TRIM(LOWER(t1.father_resides_in_HH)) and t8.system_code_Id=3
LEFT JOIN  system_code_details t9  ON TRIM(LOWER(t9.description))=TRIM(LOWER(t1.marital_status))
LEFT JOIN  system_code_details t10 ON TRIM(LOWER(t10.description))=TRIM(LOWER(t1.lactating)) and t10.system_code_Id=3
LEFT JOIN  system_code_details t11 ON TRIM(LOWER(t11.description))=TRIM(LOWER(t1.can_read)) and t11.system_code_Id=3
LEFT JOIN  system_code_details t12 ON TRIM(LOWER(t12.description))=TRIM(LOWER(t1.can_write)) and t12.system_code_Id=3
LEFT JOIN  system_code_details t13 ON TRIM(LOWER(t13.description))=TRIM(LOWER(t1.schooling)) and t13.system_code_Id=3
LEFT JOIN  system_code_details t14 ON TRIM(LOWER(t14.description))=TRIM(LOWER(t1.level_of_schooling))  
LEFT JOIN  system_code_details t15 ON TRIM(LOWER(t15.description))=TRIM(LOWER(t1.schooled_before)) and t15.system_code_Id=3
LEFT JOIN  system_code_details t16 ON TRIM(LOWER(t16.description))=TRIM(LOWER(t1.highest_education))
LEFT JOIN  system_code_details t17 ON TRIM(LOWER(t17.description))=TRIM(LOWER(t1.malnutrition)) and t17.system_code_Id=3
LEFT JOIN  system_code_details t18 ON TRIM(LOWER(t18.description))=TRIM(LOWER(t1.treatment))  and t18.system_code_Id=3
LEFT JOIN  system_code_details t19 ON TRIM(LOWER(t19.description))=TRIM(LOWER(t1.vaccination)) and t19.system_code_Id=3
LEFT JOIN  system_code_details t20 ON TRIM(LOWER(t20.description))=TRIM(LOWER(t1.disability)) and t20.system_code_Id=3
LEFT JOIN  system_code_details t21 ON TRIM(LOWER(t21.description))=TRIM(LOWER(t1.chronic_illness)) and t21.system_code_Id=3
LEFT JOIN  system_code_details t22 ON TRIM(LOWER(t22.description))=TRIM(LOWER(t1.health_insurance)) and t22.system_code_Id=3
LEFT JOIN  system_code_details t23 ON TRIM(LOWER(t23.description))=TRIM(LOWER(t1.worked_last_7days)) and t23.system_code_Id=3
LEFT JOIN  system_code_details t24 ON TRIM(LOWER(t24.description))=TRIM(LOWER(t1.main_activity_last7days))
LEFT JOIN  system_code_detail_view t25 ON TRIM(LOWER(t25.description))=TRIM(LOWER(t1.sector_last7days)) and t25.parent_code='Sector'
LEFT JOIN  system_code_details t26 ON TRIM(LOWER(t26.description))=TRIM(LOWER(t1.willing_to_work_last7_days)) and t26.system_code_Id=3
LEFT JOIN  system_code_details t27 ON TRIM(LOWER(t27.description))=TRIM(LOWER(t1.pre_natal_care)) and t27.system_code_Id=3;



UPDATE households AS h
SET applicant_id=t1.id,first_name=t1.first_name,
middle_name=t1.middle_name,
last_name=t1.last_name,
identity_type_id=t1.identity_type_id,
identity_number=t1.identity_number
FROM household_members t1 
INNER JOIN wfp_households t2 ON t2.serial_no_in_individuals_sheet=t1.serial_number
WHERE h.ref_id=t1.ref_id and t1.serial_no=t2.serial_no_in_individuals_sheet;


/*
UPDATE households AS h
SET community_id=t3.id
FROM wfp_households t1
INNER JOIN geo_view t2 ON t1.state=t2.state AND t2.region=t1.region AND t2.district=t1.district
inner join communities t3 on t3.name=t1.village 
where h.ref_id=t1.Key and t3.district_id=h.district_id;
*/



RETURN 1;

END;$$;