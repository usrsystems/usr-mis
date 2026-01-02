
SELECT t2.state,t2.region,t2.district,t3.name AS village,t1.survey_date,phone_number,other_phone_number
--,scope_household_id household_id
,concat(first_name,' ',middle_name,' ', last_name,' ',other_names) AS applicant_name,t4.description AS is_applicant_head_id,
gps_longitude, gps_latitude,members_count AS no_of_members_in_hh,


c2.description house_type,c3.description house_ownership,c4.description is_idp_household,c5.description is_living_in_idp_camp,c25.description hh_in_host_community,c6.description is_household_returnee,c23.description members_move,c7.description water_source,
c8.description electricity_source,
c9.description energy_source_id,
c10.description has_toilet_facility,
c11.description housing_toilet_type,
c12.description housing_toilet_shared_with_other_hhs,
c1.toilet_facility_shared_by as no_hh_sharing_toilet,
c13.description roof_material_id,
c14.description floor_material,
c23.description change_living_arrangment,
c16.description has_land_access,
total_plots_area,
c17.description unit_of_measure,
c18.description land_tenure,
c19.description has_non_agricultural_land,
c20.description has_real_estate,
head_on_livestock_months_away,

c21.description any_member_fish,
 c22.description house_hold_raise_livestock_id
 
 
 FROM households t1
INNER JOIN geo_view t2 ON t1.district_id=t2.district_id
INNER JOIN communities t3 ON t3.id=t1.community_id
inner JOIN system_code_details t4 ON  t4.id=t1.is_applicant_head_id
inner JOIN system_code_details t5 ON  t5.id=t1.survey_consented_id

INNER JOIN household_characteristics c1 ON c1.household_id=t1.id
LEFT 	JOIN system_code_details c2 ON c2.id=c1.house_type_id
INNER 	JOIN system_code_details c3 ON c3.id=c1.house_ownership_id
INNER 	JOIN system_code_details c4 ON  c4.id=c1.is_idp_household_id
INNER 	JOIN system_code_details c5 ON  c5.id=c1.is_living_in_idp_camp_id 
LEFT  JOIN system_code_details c25 ON  c25.id=c1.is_non_idp_living_around_camp_id 
INNER 	JOIN system_code_details c6 ON  c6.id=c1.is_household_returnee_id 
INNER   JOIN system_code_details c23 On c23.id=c1.is_nomad_household_id

LEFT 	JOIN system_code_details c7 ON  c7.id=c1.water_source_id

LEFT 	JOIN system_code_details c8 ON  c8.id=c1.electricity_source_id
LEFT 	JOIN system_code_details c9 ON  c9.id=c1.energy_source_id
 
INNER 	JOIN system_code_details c10 ON  c10.id=c1.has_toilet_facility_id 
LEFT 	JOIN system_code_details c11 ON  c11.id=c1.toilet_id 
LEFT 	JOIN system_code_details c12 ON c12.id=c1.is_toilet_facility_shared_other_id

LEFT 	JOIN system_code_detail_view c13 ON   c13.id=c1.roof_material_id
LEFT 	JOIN system_code_detail_view c14 ON   c14.id=c1.floor_material_id

INNER 	JOIN system_code_details c16 ON  c16.id=c1.has_land_access_id 
LEFT 	JOIN system_code_details c17 ON  c17.id=c1.unit_of_measure_id
LEFT 	JOIN system_code_details c18 ON  c18.id=c1.land_ownership_id 
INNER  JOIN system_code_details c19 ON  c19.id=c1.has_non_agricultural_land_id  
INNER  JOIN system_code_details c20 ON  c20.id=c1.has_real_estate_id 
INNER  JOIN system_code_details c21 ON  c21.id=c1.any_member_fish_id 
INNER  JOIN system_code_details c22 ON  c22.id=c1.house_hold_raise_livestock_id 
