
/*
INSERT INTO public.system_code_details(system_code_id, code, description, order_no)
select t1.system_code_id,t1.code,t1.description,t1.order_no 
from(
select distinct t1.id as system_code_id, t2.IDP_Camp code,t2.IDP_Camp description,1 order_no
	from system_codes t1 
	cross join crf_households t2
	where t1.code='IDPCamps' and length(IDP_Camp)>1 order by IDP_Camp 
	) t1 left join system_code_details t2 on t2.code=t1.code and t2.system_code_id=t1.system_code_id
where t2.code is null order by t1.system_code_id,t1.order_no;

update system_code_details set description=TRIM(description);

update states set name='Banadir' where id=1;

INSERT INTO public.communities(
	created_on, created_by_id,name, designation_id, district_id)
select distinct current_date,'8027e130-c299-443a-8fd6-5da19f9b60ad',village,461 as designation_id,t2.district_id
from crf_households t1
INNER JOIN geo_view t2 ON t1.state=t2.state AND t2.district=t1.district
LEFT JOIN communities T3 ON T3.name=village and t3.district_id=t2.district_id
where t3.Id is null;

*/

INSERT INTO public.households(ref_id,programme_recipient_type,scope_id,
registration_period_id, district_id,community_id,members_count,survey_date
 --,identity_type_id, identity_number,first_name,middle_name, last_name, other_names,phone_ownership_id,survey_location, 
 ,is_applicant_head_id,is_applicant_hh_member_id,Applicant_Relationship
,phone_number,Phone_Ownership_Id,Has_Alternate_Phone_Id,other_phone_number,Alternate_Phone_Ownership_Id,address
,Reside_In_Community_Id,Community_Residence_Duration_Id,gps_longitude, gps_latitude, registration_centre_id,status_id, enumerator_id, 
survey_consented_id, is_active, created_on, created_by_id,type_id)


SELECT PARENT_KEY,programme_recipient_type,scope_id,1 registration_period_id,t2.district_id,t5.community_id AS community_id,t1.no_of_members_in_hh, 
--TO_DATE(t1.registration_date,'yyyy-mm-dd')
TO_DATE(t1.registration_date,'dd/mm/yyyy')
,t3.id applicant_is_head,t6.id is_applicant_hh_member_id,t1.relationship_of_applicant as Applicant_Relationship
,t1.main_phone_no phone_number,t7.id as Phone_Ownership_Id,t9.id as Has_Alternate_Phone_Id,t1.alternative_phone_no as other_phone_number,t9.id as Alternate_Phone_Ownership_Id,t1.address
,t10.id as Reside_In_Community_Id,t11.id as Community_Residence_Duration_Id
,t1.gps_location_latitude,t1.gps_location_longitude, 1 AS registration_centre_id,117 status_id,1 enumerator_id
 ,t4.id consent_given,true is_active,CURRENT_DATE,'8027e130-c299-443a-8fd6-5da19f9b60ad' created_by_id, 1 type_id
 FROM crf_households t1
INNER JOIN geo_view t2 ON t1.state=t2.state AND t2.district=t1.district
inner JOIN system_code_details t3 ON  TRIM(LOWER(t3.description))=TRIM(LOWER(t1.is_hh_head)) and t3.system_code_Id=3 --Boolean Answers
left JOIN system_code_details t4 ON  TRIM(LOWER(t4.description))=  TRIM(LOWER(t1.consent_given)) and t4.system_code_Id=3 --Boolean Answers
inner join geo_view_community t5 ON t1.state=t5.state AND t5.district=t1.district 
and t5.community=t1.village
left JOIN system_code_details t6 ON  TRIM(LOWER(t6.description))=TRIM(LOWER(t1.is_household_member)) and t6.system_code_Id=3 --Boolean Answers
left JOIN system_code_details t7 ON  TRIM(LOWER(t7.description))=TRIM(LOWER(t1.main_phone_no_owner)) 
left JOIN system_code_details t8 ON  TRIM(LOWER(t8.description))=TRIM(LOWER(t1.has_alternative_phone_no)) and t8.system_code_Id=3 --Boolean Answers
left JOIN system_code_details t9 ON  TRIM(LOWER(t9.description))=TRIM(LOWER(t1.onwer_alternative_phone_no)) 
left JOIN system_code_details t10 ON  TRIM(LOWER(t10.description))=TRIM(LOWER(t1.is_a_resident)) and t10.system_code_Id=3 --Boolean Answers
left JOIN system_code_details t11 ON  TRIM(LOWER(t11.description))=TRIM(LOWER(t1.resident_period))
where t1.clean=true;

--select TO_DATE(t1.registration_date,'yyyy-mm-dd') from crf_households t1

-- delete from TO_DATE(t1.registration_date,'dd/mm/yyyy')

/*::::::::::::::::::::::::::::::Households:::::::::::::::::::::::::::::::*/

 INSERT INTO public.household_characteristics(
 household_id,
is_idp_household_id,
Origin_State_Id,
--Origin_District_Id,
is_living_in_idp_camp_id,
idp_camp_id,
is_non_idp_living_around_camp_id,
Is_Household_Returnee_Id,
returnee_from_id,
returnee_state_id,
--returnee_district_id,
returnee_country_id,
other_returnee_country,
is_refugee_id,
refugee_country_id,
other_refugee_country,
house_type_id,
house_type_other,
house_ownership_id,
house_ownership_other,
water_source_id,
water_source_other,
Water_Source_Time_Id,
electricity_source_id,
electricity_source_other,
energy_source_id,
energy_source_other,
has_toilet_facility_id,
toilet_id,
toilet_other,
number_of_rooms,
is_toilet_facility_shared_other_id,
toilet_facility_shared_by,
roof_material_id,
roof_other,
floor_material_id,
floor_other,
change_living_arrangement_id,
has_land_access_id,
total_plots_area,
unit_of_measure_id,
land_ownership_id,
has_non_agricultural_land_id,
has_real_estate_id,
head_on_livestock_months_away,
any_member_fish_id,
 house_hold_raise_livestock_id ,
is_nomad_household_id

	 )
 
SELECT distinct
h.id as household_id,
t4.id AS is_idp_household_id,
v1.id as Origin_State_Id,
--v2.id as Origin_District_Id,
t5.id is_living_in_idp_camp_id,
v3.id as idp_camp_id,
t25.id as is_non_idp_living_around_camp_id,
t6.id is_household_returnee_id,
v4.id as returnee_from_id,
v5.id as returnee_state_id,
--v6.id as returnee_district_id,
v7.id as returnee_country_id,
returnee_country_other as other_returnee_country,
v8.id as is_refugee_id,
v9.id as refugee_country_id,
refugees_country_other as other_refugee_country,
COALESCE(t2.id,44) house_type_id,
t1.housing_housetype_other,
t3.id AS house_ownership_id,
t1.housing_living_arrangement_other,
COALESCE(t7.id,64) water_source_id,
housing_drinking_water_source_other
,v10.id as water_source_time_id,
COALESCE(t8.id,71) electricity_source_id,
housing_lighting_source_other,
COALESCE(t9.id,128) energy_source_id,
housing_energy_cooking_other,
t10.id has_toilet_facility_id,
t11.id toilet_id,
housing_toilet_type_other,
housing_rooms::integer number_of_rooms,
t12.id is_toilet_facility_shared_other_id,
 NULLIF(t1.housing_hh_sharing_toilet,'')::integer,
t13.id roof_material_id,
housing_roof_material_other,
t14.id floor_material_id,
housing_floor_material_other,
t23.id change_living_arrangment_id,
t16.id has_land_access_id,
 NULLIF(t1.area_agric_land,'')::decimal total_plots_area,
t17.id unit_of_measure_id,
t18.id land_ownership_id,
t19.id has_non_agricultural_land_id,
t20.id AS has_real_estate_id,
 NULLIF(t1.livelihood_months_hh_head_away,'')::integer as head_on_livestock_months_away,
t21.id as any_member_fish_id,
t22.id AS house_hold_raise_livestock_id,
t23.id AS is_nomad_household_id

FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.parent_Key
LEFT 	JOIN system_code_details t2 ON TRIM(LOWER(t2.description))=TRIM(LOWER(t1.housing_housetype))
LEFT 	JOIN system_code_details t3 ON TRIM(LOWER(t3.description))=TRIM(LOWER(t1.housing_living_arrangement))
LEFT 	JOIN system_code_details t4 ON TRIM(LOWER(t4.description))=TRIM(LOWER(t1.hh_an_idp_household)) and t4.system_code_Id=3 --Boolean Answers
LEFT 	JOIN system_code_details t5 ON TRIM(LOWER(t5.description))=TRIM(LOWER(t1.hh_in_idp_camp)) and t5.system_code_Id=3 --Boolean Answers
LEFT 	JOIN system_code_details t6 ON TRIM(LOWER(t6.description))=TRIM(LOWER(t1.hh_returnee)) and t6.system_code_Id=3 --Boolean Answers
LEFT 	JOIN system_code_details t7 ON TRIM(LOWER(t7.description))=TRIM(LOWER(t1.housing_drinking_water_source))
LEFT 	JOIN system_code_details t8 ON TRIM(LOWER(t8.description))=TRIM(LOWER(t1.housing_lighting_source))
LEFT 	JOIN system_code_details t9 ON TRIM(LOWER(t9.description))=TRIM(LOWER(t1.housing_energy_cooking)) and t9.system_code_Id=24 --Cooking enegry source
LEFT 	JOIN system_code_details t10 ON TRIM(LOWER(t10.description))=TRIM(LOWER(t1.housing_toilet_present)) and t10.system_code_Id=3 --Boolean Answers
LEFT 	JOIN system_code_details t11 ON TRIM(LOWER(t11.description))=TRIM(LOWER(t1.housing_toilet_type)) 
LEFT 	JOIN system_code_details t12 ON TRIM(LOWER(t12.description))=TRIM(LOWER(t1.housing_toilet_shared_with_other_hhs)) and t12.system_code_Id=3 --Boolean Answers
LEFT 	JOIN system_code_detail_view t13 ON t13.parent_code='RoofMaterial' and TRIM(LOWER(t13.description))=TRIM(LOWER(t1.housing_roof_material))
LEFT 	JOIN system_code_detail_view t14 ON  t14.parent_code='FloorMaterial' AND  TRIM(LOWER(t14.description))=TRIM(LOWER(t1.housing_floor_material))

LEFT 	JOIN system_code_details t16 ON TRIM(LOWER(t16.description))=TRIM(LOWER(t1.access_to_agric_land)) and t16.system_code_Id=3
LEFT 	JOIN system_code_details t17 ON TRIM(LOWER( t17.description))=TRIM(LOWER(t1.unit_of_land_measure))
LEFT 	JOIN system_code_details t18 ON TRIM(LOWER(t18.description))=TRIM(LOWER(t1.land_tenure))
LEFT  JOIN system_code_details t19 ON TRIM(LOWER(t19.description))=TRIM(LOWER(t1.hh_members_own_non_agric_land)) and t19.system_code_Id=3
LEFT  JOIN system_code_details t20 ON TRIM(LOWER(t20.description))=TRIM(LOWER(t1.hh_own_real_estate)) and t20.system_code_Id=3
LEFT  JOIN system_code_details t21 ON TRIM(LOWER(t21.description))=TRIM(LOWER(t1.livelihood_engage_fishing)) and t21.system_code_Id=3
LEFT  JOIN system_code_details t22 ON TRIM(LOWER(t22.description))=TRIM(LOWER(t1.raise_livestock)) and t22.system_code_Id=3
LEFT   JOIN system_code_details t23 ON TRIM(LOWER(t23.description))=TRIM(LOWER(t1.members_move)) and t23.system_code_Id=3
LEFT  JOIN system_code_details t25 ON TRIM(LOWER(t25.description))=TRIM(LOWER(t1.hh_in_host_community)) and t25.system_code_Id=3
LEFT JOIN states v1 ON TRIM(LOWER(v1.name))=TRIM(LOWER(t1.state_IDP))
--LEFT JOIN districts v2 ON TRIM(LOWER(v2.name))=TRIM(LOWER(t1.district_IDP))
LEFT JOIN system_code_details v3 ON TRIM(LOWER(v3.description))=TRIM(LOWER(t1.IDP_Camp))
LEFT JOIN system_code_details v4 ON TRIM(LOWER(v4.description))=TRIM(LOWER(t1.returnee_from)) 
LEFT JOIN states v5 ON TRIM(LOWER(v5.name))=TRIM(LOWER(t1.returnee_state))
--LEFT JOIN districts v6 ON TRIM(LOWER(v6.name))=TRIM(LOWER(t1.returnee_district))
LEFT JOIN system_code_detail_view v7 ON TRIM(LOWER(v7.description))=TRIM(LOWER(t1.returnee_country)) and v7.parent_code='ReturneeCountry' 
LEFT  JOIN system_code_details v8 ON TRIM(LOWER(v8.description))=TRIM(LOWER(t1.refugee_status)) and v8.system_code_Id=3
LEFT JOIN system_code_detail_view v9 ON TRIM(LOWER(v9.description))=TRIM(LOWER(t1.refugees_country))  and v9.parent_code='RefugeeCountry' 
LEFT JOIN system_code_detail_view v10 ON TRIM(LOWER(v10.description))=TRIM(LOWER(t1.housing_time_to_water_source)) and v10.parent_code='WaterSourceTime'  
;
 --select * from household_characteristics
-- ALTER SEQUENCE household_characteristics_id_seq RESTART WITH 1


 -- update 
 update household_characteristics as x
set Origin_District_Id=v2.id
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key
INNER JOIN districts v2 ON TRIM(LOWER(v2.name))=TRIM(LOWER(t1.district_IDP))
where x.household_id= h.id;

 update household_characteristics as x
set returnee_district_id=v6.id
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key
INNER JOIN districts v6 ON TRIM(LOWER(v6.name))=TRIM(LOWER(t1.returnee_district))
where x.household_id= h.id;



 /*::::::::::::::::Section 9: Access to services::::::::::::::::::::*/
 
 INSERT INTO public.household_services(household_id, primary_school_nearby_id,quranic_school_near_by_id,health_facility_travel_time_id, clinic_frequency_id, health_facility_distance)
 SELECT h.id as household_id, t2.id AS primary_school_nearby_id,t3.id AS quranic_school_near_by_id,t4.id AS health_facility_travel_time_id,
 t5.id AS clinic_frequency_id,t1.access_to_services_distance_health_facility::decimal AS health_facility_distance
 FROM crf_households t1
 INNER 	JOIN households h on h.ref_id=t1.Parent_Key
INNER JOIN system_code_details t2 ON TRIM(LOWER(t2.description))=TRIM(LOWER(t1.access_to_services_primary_school_non_quranic)) and t2.system_code_Id=3
INNER JOIN system_code_details t3 ON TRIM(LOWER(t3.description))=TRIM(LOWER(t1.access_to_services_primary_school_quranic)) and t3.system_code_Id=3
LEFT JOIN system_code_details t4 ON TRIM(LOWER(t4.description))=TRIM(LOWER(t1.access_to_services_time_to_reach_health_facility))
LEFT JOIN system_code_details t5 ON TRIM(LOWER(t5.description))=TRIM(LOWER(t1.access_to_services_freq_mobile_clinic_visits)) and t5.system_code_Id=21; 
 

 /*::::::::::::::::Income::::::::::::::::::::*/

 
 INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,19 asset_type_id,NULLIF(t1.cattle,'')::integer
FROM crf_households t1 
INNER JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Cattle' where length(t1.cattle)<>0;

 
 INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,19 asset_type_id,NULLIF(t1.goats_sheep,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Goats or sheep' where length(t1.goats_sheep)<>0;


 INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,19 asset_type_id,NULLIF(t1.chikcen,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Chickens' where length(t1.chikcen)<>0;

 
  INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,19 asset_type_id,NULLIF(t1.horses,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Horses' where length(t1.horses)<>0;

 
  INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,19 asset_type_id,NULLIF(t1.camels,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Camels' where length(t1.camels)<>0;

 
  INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,19 asset_type_id,NULLIF(t1.donkeys,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Donkeys' where length(t1.donkeys)<>0;



-- Durable Assets
  INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,NULLIF(t1.air_conditioner,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Air conditioner' where length(t1.air_conditioner)<>0;


  INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,NULLIF(t1.refrigerator,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Refrigerator' where length(t1.refrigerator)<>0;

   INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,NULLIF(t1.washing_machine,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Washing machine' where length(t1.cattle)<>0;

 
   INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,NULLIF(t1.charcoal_stove,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Charcoal stove' where length(t1.charcoal_stove)<>0;

 
   INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,NULLIF(t1.electric_stove,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Electric stove or hot plate' where length(t1.electric_stove)<>0;



   INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,NULLIF(t1.gas_stove,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Gas stove' where length(t1.gas_stove)<>0;


   INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,NULLIF(t1.television,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='TV' where length(t1.television)<>0;


   INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,NULLIF(t1.computer_equipment,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Computer equipment and accessories' where length(t1.computer_equipment)<>0;


  INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,NULLIF(t1.satellite_dish,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Satellite dish' where length(t1.satellite_dish)<>0;


  INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,NULLIF(t1.generator,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Generator' where length(t1.generator)<>0;



  INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,NULLIF(t1.solar_panel,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Solar panel' where length(t1.solar_panel)<>0;



  INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,NULLIF(t1.car,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Car' where length(t1.car)<>0;

 
   INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,NULLIF(t1.motorcycle,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Motorcycle or scooter' where length(t1.motorcycle)<>0;

 
INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,NULLIF(t1.truck,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Truck' where length(t1.truck)<>0;


  INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,NULLIF(t1.mini_bus,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Mini-bus' where length(t1.mini_bus)<>0;

 
   INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,NULLIF(t1.tractor,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Tractor, other motorized agricultural equipment' where length(t1.tractor)<>0;

 
   INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,NULLIF(t1.boat_motorized,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Boat with a motor' where length(t1.boat_motorized)<>0;


   INSERT INTO public.household_assets(household_id, asset_id, asset_type_id, asset_number)
 SELECT h.id as household_id, t2.id AS asset_id,20 asset_type_id,NULLIF(t1.boat_non_monitorized,'')::integer
FROM crf_households t1 
INNER 	JOIN households h on h.ref_id=t1.Parent_Key 
INNER JOIN system_code_details t2 ON t2.description='Non-motorized boat' where length(t1.boat_non_monitorized)<>0;




/**********Sources of income****************************/

with x as(SELECT t1.id,unnest(string_to_array(livelihood_income_sources,';')) 
from households t1
inner join crf_households t2 on t2.Parent_Key=t1.ref_id
)
INSERT INTO public.household_incomes(household_id, income_type_id)
select x.id,t2.id from x
inner join system_code_detail_view t2 on t2.parent_code='Sources of income' and trim(t2.description)=trim(x.unnest);


/********* Movement  Months****************/
with x as(SELECT t1.id,unnest(string_to_array(movement_months,' ')) 
from households t1
inner join crf_households t2 on t2.Parent_Key=t1.ref_id
)
INSERT INTO public.household_months_away(household_id, month_id)
select x.id,t2.id from x
inner join system_code_detail_view t2 on t2.parent_code='Months' and trim(t2.description) like '%'||trim(x.unnest)||'%'
group by x.id,t2.id ;



/*
WITH input_values AS (
  SELECT
    id,
    unnest(string_to_array(livelihood_income_sources, ',')) AS income_source
  FROM
    crf_households
)
SELECT
  i.id,
  i.income_source,t2.description
FROM
  input_values i
  inner join system_code_details t2 on t2.description like '%'|| i.income_source||'%'
  where length(i.income_source)>2
limit 100;

*/