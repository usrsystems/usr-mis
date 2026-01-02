DROP VIEW household_data_view;
CREATE OR REPLACE VIEW household_data_view AS
SELECT t1.srn,t1.programme_recipient_type,scope_id, t2.state,t2.region,t2.district,t3.name AS village,
TO_CHAR(t1.survey_date, 'YYYY/MM/DD') survey_date,
first_name as applicant_first_name,middle_name as applicant_second_name, last_name as applicant_third_name,other_names AS applicant_last_name,
phone_number,other_phone_number
--, household_id
,t4.description AS is_applicant_head_id,
gps_longitude, gps_latitude,address,members_count AS no_of_members_in_hh,


c2.description house_type,c3.description house_ownership,c4.description is_idp_household,c5.description is_living_in_idp_camp,c25.description hh_in_host_community,c6.description is_household_returnee
,c23.description members_move,c7.description water_source,
c8.description electricity_source,
c9.description energy_source_id,
c10.description has_toilet_facility,
c11.description housing_toilet_type,
c12.description housing_toilet_shared_with_other_hhs,
c1.toilet_facility_shared_by as no_hh_sharing_toilet,
c13.description roof_material_id,
c14.description floor_material,

i.income_sources,m.months_hh_head_away
,c16.description has_land_access,
total_plots_area,
c17.description unit_of_measure,
c18.description land_tenure,
c19.description has_non_agricultural_land,
c20.description has_real_estate,head_on_livestock_months_away,

c21.description any_member_fish,
 c22.description house_hold_raise_livestock_id,
 v0.asset_number cattle,v1.asset_number goats_sheep,v2.asset_number chikcen,v3.asset_number horses,v4.asset_number camels,v6.asset_number donkeys,
v6.asset_number air_conditioner,v7.asset_number refrigerator,v8.asset_number washing_machine,v9.asset_number charcoal_stove,v10.asset_number electric_stove,
v11.asset_number gas_stove,v12.asset_number television,v13.asset_number computer_equipment,v14.asset_number satellite_dish,v15.asset_number generator,v16.asset_number solar_panel,
v17.asset_number car,v18.asset_number motorcycle,v19.asset_number truck,v20.asset_number mini_bus,v21.asset_number tractor,v22.asset_number boat_motorized,v23.asset_number boat_non_monitorized
 ,s0.primary_school_non_quranic,s0.primary_school_quranic,s0.time_to_reach_health_facility,s0.health_facility_distance,
 s0.freq_mobile_clinic_visits
 ,t1.id as household_id,t1.welfare_score,t1.ref_id as parent_key
 
 FROM households t1
INNER JOIN geo_view t2 ON t2.district_id=t1.district_id
INNER JOIN communities t3 ON t3.id=t1.community_id
inner JOIN system_code_details t4 ON  t4.id=t1.is_applicant_head_id
inner JOIN system_code_details t5 ON  t5.id=t1.survey_consented_id

INNER JOIN household_characteristics c1 ON c1.household_id=t1.id
LEFT JOIN system_code_details c2 ON c2.id=c1.house_type_id
INNER JOIN system_code_details c3 ON c3.id=c1.house_ownership_id
INNER JOIN system_code_details c4 ON  c4.id=c1.is_idp_household_id
LEFT JOIN system_code_details c5 ON  c5.id=c1.is_living_in_idp_camp_id 
LEFT  JOIN system_code_details c25 ON  c25.id=c1.is_non_idp_living_around_camp_id 
LEFT JOIN system_code_details c6 ON  c6.id=c1.is_household_returnee_id 
INNER JOIN system_code_details c23 On c23.id=c1.is_nomad_household_id

LEFT JOIN system_code_details c7 ON  c7.id=c1.water_source_id

LEFT JOIN system_code_details c8 ON  c8.id=c1.electricity_source_id
LEFT JOIN system_code_details c9 ON  c9.id=c1.energy_source_id
 
INNER JOIN system_code_details c10 ON  c10.id=c1.has_toilet_facility_id 
LEFT JOIN system_code_details c11 ON  c11.id=c1.toilet_id 
LEFT JOIN system_code_details c12 ON c12.id=c1.is_toilet_facility_shared_other_id

LEFT JOIN system_code_detail_view c13 ON   c13.id=c1.roof_material_id
LEFT JOIN system_code_detail_view c14 ON   c14.id=c1.floor_material_id

INNER JOIN system_code_details c16 ON  c16.id=c1.has_land_access_id 
LEFT JOIN system_code_details c17 ON  c17.id=c1.unit_of_measure_id
LEFT JOIN system_code_details c18 ON  c18.id=c1.land_ownership_id 
INNER JOIN system_code_details c19 ON  c19.id=c1.has_non_agricultural_land_id  
INNER JOIN system_code_details c20 ON  c20.id=c1.has_real_estate_id 
INNER JOIN system_code_details c21 ON  c21.id=c1.any_member_fish_id 
INNER JOIN system_code_details c22 ON  c22.id=c1.house_hold_raise_livestock_id 

LEFT JOIN household_asset_view v0 ON v0.household_id=t1.id AND v0.description='Cattle'
LEFT JOIN household_asset_view v1 ON v1.household_id=t1.id AND v1.description='Goats or sheep'
LEFT JOIN household_asset_view v2 ON v2.household_id=t1.id AND v2.description='Chickens'
LEFT JOIN household_asset_view v3 ON v3.household_id=t1.id AND v3.description='Horses'
LEFT JOIN household_asset_view v4 ON v4.household_id=t1.id AND v4.description='Camels'
LEFT JOIN household_asset_view v5 ON v5.household_id=t1.id AND v5.description='Donkeys'
LEFT JOIN household_asset_view v6 ON v6.household_id=t1.id AND v6.description='Air conditioner'
LEFT JOIN household_asset_view v7 ON v7.household_id=t1.id AND v7.description='Refrigerator'
LEFT JOIN household_asset_view v8 ON v8.household_id=t1.id AND v8.description='Washing machine'
LEFT JOIN household_asset_view v9 ON v9.household_id=t1.id AND v9.description='Charcoal stove'
LEFT JOIN household_asset_view v10 ON v10.household_id=t1.id AND v10.description='Electric stove or hot plate'
LEFT JOIN household_asset_view v11 ON v11.household_id=t1.id AND v11.description='Gas stove'
LEFT JOIN household_asset_view v12 ON v12.household_id=t1.id AND v12.description='TV'
LEFT JOIN household_asset_view v13 ON v13.household_id=t1.id AND v13.description='Computer equipment and accessories'
LEFT JOIN household_asset_view v14 ON v14.household_id=t1.id AND v14.description='Satellite dish'
LEFT JOIN household_asset_view v15 ON v15.household_id=t1.id AND v15.description='Generator'
LEFT JOIN household_asset_view v16 ON v16.household_id=t1.id AND v16.description='Solar panel'
LEFT JOIN household_asset_view v17 ON v17.household_id=t1.id AND v17.description='Car'
LEFT JOIN household_asset_view v18 ON v18.household_id=t1.id AND v18.description='Motorcycle or scooter'
LEFT JOIN household_asset_view v19 ON v19.household_id=t1.id AND v19.description='Truck'
LEFT JOIN household_asset_view v20 ON v20.household_id=t1.id AND v20.description='Mini-bus'
LEFT JOIN household_asset_view v21 ON v21.household_id=t1.id AND v21.description='Tractor, other motorized agricultural equipment'
LEFT JOIN household_asset_view v22 ON v22.household_id=t1.id AND v22.description='Boat with a motor'
LEFT JOIN household_asset_view v23 ON v23.household_id=t1.id AND v23.description='Non-motorized boat'
LEFT JOIN  household_services_view s0 ON s0.household_id=t1.id
LEFT JOIN  household_income_view i on i.household_id=t1.id
LEFT JOIN  household_months_away_view m on m.household_id=t1.id
;

--limit 100;


/****************************************************************************************************************************************************************/

DROP VIEW household_members_data_view;
-- View: public.household_members_data_view

-- DROP VIEW public.household_members_data_view;

CREATE OR REPLACE VIEW public.household_members_data_view
 AS
 SELECT CONCAT(x.srn,'/', t1.serial_number) serial_number,x.srn,
    t1.first_name,
    t1.middle_name,
    t1.last_name,
    t1.other_names,
    t2.description AS sex,
    to_char(t1.date_of_birth, 'YYYY/MM/DD'::text) AS date_of_birth,
    t3.description AS pregnant_lactating,
    t4.description AS relationship,
    t5.description AS mother_resides_in_hh,
    t1.mother_serial_number,
    t6.description AS father_resides_in_hh,
    t1.father_serial_number,
    t7.description AS marital_status,
    t8.description AS can_read,
    t9.description AS can_write,
    t10.description AS attending_school,
    t11.description AS current_school_level,
    t12.description AS has_attended_school,
    t13.description AS highest_school_level,
    t14.description AS has_disability,
    t15.description AS has_chronic_illness,
    t16.description AS has_health_insurance,
    t17.description AS is_malnutritioned,
    t18.description AS has_received_treatment,
    t19.description AS has_received_vaccine,
    t20.description AS has_received_pre_natal_care,
    t21.description AS worked_last_7days,
    t22.description AS main_activity_last7days,
    t23.description AS sector_last7days,
    t4.description AS willing_to_work,
    t1.household_id,
    t1.id,
    x2.state,
    x2.region,
    x2.district,
    x3.name AS village
   FROM household_members t1
     JOIN households x ON x.id = t1.household_id
     JOIN geo_view x2 ON x2.district_id = x.district_id
     JOIN communities x3 ON x3.id = x.community_id
     JOIN system_code_detail_view t2 ON t2.id = t1.sex_id
     LEFT JOIN system_code_detail_view t3 ON t3.id = t1.is_pregnant_id
     LEFT JOIN system_code_detail_view t4 ON t4.id = t1.relationship_id
     LEFT JOIN system_code_detail_view t5 ON t5.id = t1.is_mother_resident_id
     LEFT JOIN system_code_detail_view t6 ON t6.id = t1.is_father_resident_id
     LEFT JOIN system_code_detail_view t7 ON t7.id = t1.marital_status_id
     LEFT JOIN system_code_detail_view t8 ON t8.id = t1.member_can_read_id
     LEFT JOIN system_code_detail_view t9 ON t9.id = t1.member_can_write_id
     LEFT JOIN system_code_detail_view t10 ON t10.id = t1.is_attending_school_id
     LEFT JOIN system_code_detail_view t11 ON t11.id = t1.current_school_level_id
     LEFT JOIN system_code_detail_view t12 ON t12.id = t1.has_attended_school_id
     LEFT JOIN system_code_detail_view t13 ON t13.id = t1.highest_school_level_id
     LEFT JOIN system_code_detail_view t14 ON t14.id = t1.has_disability_id
     LEFT JOIN system_code_detail_view t15 ON t15.id = t1.has_chronic_illness_id
     LEFT JOIN system_code_detail_view t16 ON t16.id = t1.has_health_insurance_id
     LEFT JOIN system_code_detail_view t17 ON t17.id = t1.is_malnutritioned_id
     LEFT JOIN system_code_detail_view t18 ON t18.id = t1.has_received_treatment_id
     LEFT JOIN system_code_detail_view t19 ON t19.id = t1.has_received_vaccine_id
     LEFT JOIN system_code_detail_view t20 ON t20.id = t1.has_received_pre_natal_care_id
     LEFT JOIN system_code_detail_view t21 ON t21.id = t1.has_worked_in_month_id
     LEFT JOIN system_code_detail_view t22 ON t22.id = t1.month_main_activity_id
     LEFT JOIN system_code_detail_view t23 ON t23.id = t1.sector_id
     LEFT JOIN system_code_detail_view t24 ON t24.id = t1.is_job_searching_id;




