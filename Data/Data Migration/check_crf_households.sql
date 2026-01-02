-- FUNCTION: public.check_crf_households(character varying, integer, timestamp without time zone)

-- DROP FUNCTION IF EXISTS public.check_crf_households(character varying, integer, timestamp without time zone);

CREATE OR REPLACE FUNCTION public.check_crf_households(
	_user_id character varying DEFAULT NULL::character varying,
	_id integer DEFAULT NULL::integer,
	_effective_date timestamp without time zone DEFAULT NULL::timestamp without time zone)
    RETURNS integer
    LANGUAGE 'plpgsql'
    COST 100
    VOLATILE PARALLEL UNSAFE
AS $BODY$
BEGIN

PERFORM update_crf_households_empty_columns();

update crf_households set state=upper(state),district=upper(district),village=upper(village);
update states set name=upper(name);
update districts set name=upper(name);
update communities set name=upper(name);

/*Insert new communities */
/*
INSERT INTO public.communities(
	   district_id,name,created_on,designation_id)
select distinct t3.district_id::integer,t1.village,CURRENT_DATE,1
from crf_households t1 
inner join geo_view t3 on t3.district=t1.district and t3.state=t1.state
left join communities  t2 on t2.name =t1.village  
where t2.id  is null order by t1.village;

--*Insert new IDP Camps 
INSERT INTO public.system_code_details(system_code_id, code, description,order_no)
select distinct t3.id,t1.idp_camp,t1.idp_camp,-10
from crf_households t1
inner join system_codes t3 on t3.code='IDPCamps'
left join system_code_details t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.idp_camp))  
where hh_in_idp_camp='Yes' and t2.id  is null and length(t1.idp_camp)>1 
order by t1.idp_camp;
*/




update scope_data_imports  set records=0, with_exceptions=0  where id=_id;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 1,t1.id  from crf_households t1 where consent_given  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 2,t1.id  from crf_households t1 where unique_id_type  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 3,t1.id  from crf_households t1 where unique_id_type like '%Other%' and unique_id_type_other  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 4,t1.id  from crf_households t1 where unique_id_no  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 5,t1.id  from crf_households t1 where state  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 6,t1.id  from crf_households t1 left join states t2 on t2.name =t1.state  where t2.id  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 7,t1.id  from crf_households t1 where district  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 8,t1.id  from crf_households t1 left join districts t2 on t2.name =t1.district  where t2.id  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 9,t1.id  from crf_households t1 where village  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id,exception_value)
select 10,t1.id,t1.village  from crf_households t1 left join communities  t2 on t2.name =t1.village  where t2.id  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 11,t1.id  from crf_households t1 where first_name  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 12,t1.id  from crf_households t1 where second_name  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 13,t1.id  from crf_households t1 where third_name  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 14,t1.id  from crf_households t1 where fourth_name  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 15,t1.id  from crf_households t1 where  is_household_member  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 16,t1.id  from crf_households t1 where is_household_member ='No' and relationship_of_applicant is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 17,t1.id  from crf_households t1 where is_hh_head  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 18,t1.id  from crf_households t1 where length(main_phone_no)<>12;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 19,t1.id  from crf_households t1 where has_alternative_phone_no  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 20,t1.id  from crf_households t1 where has_alternative_phone_no='Yes' and length(alternative_phone_no)<>12;

/*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 21,t1.id  from crf_households t1 where has_alternative_phone_no='Yes' AND onwer_alternative_phone_no IS NULL;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 22,t1.id  from crf_households t1 where  address is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 23,t1.id  from crf_households t1 where gps_location_latitude  is null or gps_location_longitude  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 24,t1.id  from crf_households t1 where t1.no_of_members_in_hh  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 25,t1.id  from crf_households t1 where is_a_resident  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 26,t1.id  from crf_households t1 where   is_a_resident='Yes' and resident_period  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 27,t1.id  from crf_households t1 where  hh_an_idp_household  is null;


INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id,exception_value)
select 28,t1.id,state_idp  from crf_households t1 where hh_an_idp_household='Yes' and state_idp  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id,exception_value)
select 29,t1.id,district_idp  from crf_households t1 where hh_an_idp_household='Yes' and t1.district_idp  is null;



INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 30,t1.id  from crf_households t1 where hh_an_idp_household='Yes' and hh_in_idp_camp  is null;

/*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id,exception_value)
select 31,t1.id,t1.idp_camp  from crf_households t1
left join system_code_details t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.idp_camp))  
where hh_in_idp_camp='Yes' and t2.id  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 32,t1.id  from crf_households t1 where t1.hh_an_idp_household='No' and  t1.hh_in_host_community  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 33,t1.id  from crf_households t1 where t1.hh_an_idp_household='No' and  t1.hh_returnee  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 34,t1.id  from crf_households t1 where hh_returnee='Yes' and returnee_from  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 35,t1.id  from crf_households t1 where  returnee_from like '%Inside%' and returnee_state is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 36,t1.id  from crf_households t1 where  returnee_from like '%Inside%' and returnee_district  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 37,t1.id  from crf_households t1 where  returnee_from like '%Outside%' and returnee_country  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 38,t1.id  from crf_households t1 where  returnee_country like '%Other%' and returnee_country_other  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 39,t1.id  from crf_households t1 where hh_an_idp_household ='No' and hh_returnee ='No' and  refugee_status  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 40,t1.id  from crf_households t1 where refugee_status= 'Yes' and refugees_country is null;

/*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 41,t1.id  from crf_households t1 where  refugees_country='Other' and refugees_country_other  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 42,t1.id  from crf_households t1 where members_move  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 43,t1.id  from crf_households t1 where members_move= 'Yes' and movement_months  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id,exception_value)
select 44,t1.id,t1.housing_housetype  from crf_households t1
left join system_code_details  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.housing_housetype))  where t2.id  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 45,t1.id  from crf_households t1 where housing_housetype='Other' and t1.housing_housetype_other  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id,exception_value)
select 46,t1.id,housing_living_arrangement  from crf_households t1  left join system_code_details  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.housing_living_arrangement))  where t2.id  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 47,t1.id  from crf_households t1  where housing_living_arrangement='Other' and t1.housing_living_arrangement_other  is null;

update crf_households set housing_drinking_water_source
=LEFT(housing_drinking_water_source, LENGTH(housing_drinking_water_source) - 1)
 where housing_drinking_water_source like '%,';
 
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id,exception_value)
select 48,t1.id,housing_drinking_water_source  from crf_households t1 left join system_code_details  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.housing_drinking_water_source))  where t2.id  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 49,t1.id  from crf_households t1 where housing_drinking_water_source like '%Other%' and housing_drinking_water_source_other is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id,exception_value)
select 50,t1.id,t1.housing_time_to_water_source  from crf_households t1
inner join system_code_details  t3 on t3.description =t1.housing_drinking_water_source
left join system_code_details  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.housing_time_to_water_source))  where t3.order_no >2 and t2.id  is null ;

/*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id,exception_value)
select 51,t1.id,housing_lighting_source  from crf_households t1  left join system_code_details  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.housing_lighting_source))  where t2.id  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 52,t1.id  from crf_households t1  where housing_lighting_source='Other' and t1.housing_lighting_source_other  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id,exception_value)
select 53,t1.id,housing_energy_cooking  from crf_households t1  left join system_code_details  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.housing_energy_cooking)) where t2.id  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 54,t1.id  from crf_households t1  where housing_energy_cooking='Other' and t1.housing_energy_cooking_other  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 55,t1.id  from crf_households t1 where  housing_toilet_present  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id,exception_value)
select 56,t1.id,housing_toilet_type  from crf_households t1  
left join system_code_details  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.housing_toilet_type)) 
where t2.id  is null and housing_toilet_present='Yes';

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 57,t1.id  from crf_households t1  where housing_toilet_type  ='Other' and t1.housing_toilet_type_other  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 58,t1.id  from crf_households t1  where  housing_toilet_present='Yes' and t1.housing_toilet_shared_with_other_hhs  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id,exception_value)
select 59,t1.id,housing_hh_sharing_toilet  from crf_households t1  where  housing_toilet_shared_with_other_hhs='Yes' and t1.housing_hh_sharing_toilet  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 60,t1.id  from crf_households t1  where housing_rooms is null;

/*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id,exception_value)
select 61,t1.id,t1.housing_roof_material  from crf_households t1  left join system_code_details  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.housing_roof_material))  where t2.id  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 62,t1.id  from crf_households t1  where t1.housing_roof_material ='Other' and t1.housing_roof_material_other  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id,exception_value)
select 63,t1.id,t1.housing_floor_material  from crf_households t1  left join system_code_details  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.housing_floor_material))  where t2.id  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 64,t1.id  from crf_households t1  where t1.housing_floor_material ='Other' and t1.housing_floor_material_other  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 65,t1.id  from crf_households t1  where t1.livelihood_income_sources  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 66,t1.id  from crf_households t1  where t1.livelihood_main_income_source ='Other' and t1.livelihood_income_sources_other  is null;

update crf_households set livelihood_main_income_source
=LEFT(livelihood_main_income_source, LENGTH(livelihood_main_income_source) - 1)
 where livelihood_main_income_source like '%,';

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id,exception_value)
select 67,t1.id,t1.livelihood_main_income_source  from crf_households t1 
left join system_code_details  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.livelihood_main_income_source)) 
where t2.id  is null; 

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id,exception_value)
select 132,t1.id,t1.livelihood_main_income_source from crf_households t1  where t1.livelihood_main_income_source not like  '%'||livelihood_main_income_source||'%';

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 68,t1.id from crf_households t1  where t1.livelihood_engage_fishing  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 69,t1.id from crf_households t1  where t1.access_to_agric_land  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 70,t1.id from crf_households t1  where t1.access_to_agric_land='Yes' and area_agric_land is null ;

/*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id,exception_value)
select 71,t1.id,t1.unit_of_land_measure  from crf_households t1  
left join system_code_details  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.unit_of_land_measure))  where t1.access_to_agric_land='Yes' and t2.id  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id,exception_value)
select 72,t1.id,t1.land_tenure  from crf_households t1  
left join system_code_details  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.land_tenure))  where t1.access_to_agric_land='Yes' and t2.id  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 73,t1.id  from crf_households t1  where t1.land_tenure  ='Other' and t1.land_tenure_other is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 74,t1.id  from crf_households t1  where  hh_members_own_non_agric_land  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 75,t1.id  from crf_households t1  where hh_own_real_estate  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 76,t1.id  from crf_households t1  where raise_livestock  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 77,t1.id  from crf_households t1  where access_to_services_primary_school_non_quranic  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 78,t1.id  from crf_households t1  where access_to_services_primary_school_quranic  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 79,t1.id  from crf_households t1  where access_to_services_time_to_reach_health_facility  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 80,t1.id  from crf_households t1  where access_to_services_distance_health_facility  is null;

/*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_id)
select 81,t1.id  from crf_households t1  where  access_to_services_distance_health_facility::decimal>5 and access_to_services_freq_mobile_clinic_visits  is null;

update scope_data_imports  set with_exceptions=(select COUNT(DISTINCT crf_household_id) 
from data_validation_exceptions t1 inner join data_validation_rules t2 on t2.id=t1.data_validation_rule_id where t2.type_id=1)  where id=_id;

update scope_data_imports  set records=(select COUNT(*) from crf_households)  where id=_id;

 RETURN 1;
END;
$BODY$;

ALTER FUNCTION public.check_crf_households(character varying, integer, timestamp without time zone)
    OWNER TO postgres;
