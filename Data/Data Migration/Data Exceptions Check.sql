/**********Sources of income****************************/
select housing_drinking_water_source,count(*) as households
FROM wfp_households t1 
LEFT JOIN system_code_detail_view t2 ON LOWER(t2.description)=LOWER(t1.housing_drinking_water_source) 
WHERE t2.ID IS NULL
GROUP BY housing_drinking_water_source
order by households desc

/**********energy_cooking****************************/
select housing_energy_cooking,count(*) as households
FROM wfp_households t1 
LEFT JOIN system_code_detail_view t2 ON LOWER(t2.description)=LOWER(t1.housing_energy_cooking) 
WHERE t2.ID IS NULL
GROUP BY housing_energy_cooking
order by households desc

/**********housing_housetype****************************/
select housing_housetype,count(*) as households
FROM wfp_households t1 
LEFT JOIN system_code_detail_view t2 ON LOWER(t2.description)=LOWER(t1.housing_housetype) 
WHERE t2.ID IS NULL
GROUP BY housing_housetype
order by households desc

/**********housing_living_arrangement****************************/
select housing_living_arrangement,count(*) as households
FROM wfp_households t1 
LEFT JOIN system_code_detail_view t2 ON LOWER(t2.description)=LOWER(t1.housing_living_arrangement) 
WHERE t2.ID IS NULL
GROUP BY housing_living_arrangement
order by households desc


/**********housing_living_arrangement****************************/
select housing_living_arrangement,count(*) as households
FROM wfp_households t1 
LEFT JOIN system_code_detail_view t2 ON LOWER(t2.description)=LOWER(t1.housing_living_arrangement) 
WHERE t2.ID IS NULL
GROUP BY housing_living_arrangement
order by households desc








/**********lighting_source****************************/
select housing_lighting_source,count(*) as households
FROM wfp_households t1 
LEFT JOIN system_code_detail_view t2 ON LOWER(t2.description)=LOWER(t1.housing_lighting_source) 
WHERE t2.ID IS NULL
GROUP BY housing_lighting_source
order by households desc

/**********housing_toilet_type****************************/
select housing_toilet_type,count(*) as households
FROM wfp_households t1 
LEFT JOIN system_code_detail_view t2 ON LOWER(TRIM(t2.description))=LOWER(TRIM(t1.housing_toilet_type))
WHERE t2.ID IS NULL
GROUP BY housing_toilet_type
order by households desc

/**********housing_roof_material****************************/
select housing_roof_material,count(*) as households
FROM wfp_households t1 
LEFT JOIN system_code_detail_view t2 ON LOWER(TRIM(t2.description))=LOWER(TRIM(t1.housing_roof_material))
WHERE t2.ID IS NULL
GROUP BY housing_roof_material
order by households desc

/**********housing_floor_material****************************/
select housing_floor_material,count(*) as households
FROM wfp_households t1 
LEFT JOIN system_code_detail_view t2 ON LOWER(TRIM(t2.description))=LOWER(TRIM(t1.housing_floor_material))
WHERE t2.ID IS NULL
GROUP BY housing_floor_material
order by households desc

/**********sources_of_income_unit_of_land_measure****************************/
select sources_of_income_unit_of_land_measure,count(*) as households
FROM wfp_households t1 
LEFT JOIN system_code_detail_view t2 ON LOWER(TRIM(t2.description))=LOWER(TRIM(t1.sources_of_income_unit_of_land_measure))
WHERE t2.ID IS NULL
GROUP BY sources_of_income_unit_of_land_measure
order by households desc

/**********sources_of_income_land_tenure****************************/
select sources_of_income_land_tenure,count(*) as households
FROM wfp_households t1 
LEFT JOIN system_code_detail_view t2 ON LOWER(TRIM(t2.description))=LOWER(TRIM(t1.sources_of_income_land_tenure))
WHERE t2.ID IS NULL
GROUP BY sources_of_income_land_tenure
order by households desc

/**********access_to_services_time_to_reach_health_facility****************************/
select access_to_services_time_to_reach_health_facility,count(*) as households
FROM wfp_households t1 
LEFT JOIN system_code_detail_view t2 ON LOWER(TRIM(t2.description))=LOWER(TRIM(t1.access_to_services_time_to_reach_health_facility))
WHERE t2.ID IS NULL
GROUP BY access_to_services_time_to_reach_health_facility
order by households desc









/**********main_activity_last7days****************************/
select main_activity_last7days,count(*) as members
FROM wfp_household_members t1 
LEFT JOIN system_code_detail_view t2 ON LOWER(TRIM(t2.description))=LOWER(TRIM(t1.main_activity_last7days))
WHERE t2.ID IS NULL
GROUP BY main_activity_last7days
order by members desc

/**********sector_last7days****************************/
select sector_last7days,count(*) as members
FROM wfp_household_members t1 
LEFT JOIN system_code_detail_view t2 ON LOWER(TRIM(t2.description))=LOWER(TRIM(t1.sector_last7days))
WHERE t2.ID IS NULL
GROUP BY sector_last7days
order by members desc

/**********Relationship****************************/
select relationship,count(*) as members
FROM wfp_household_members t1 
LEFT JOIN system_code_detail_view t2 ON LOWER(TRIM(t2.description))=LOWER(TRIM(t1.relationship))
WHERE t2.ID IS NULL
GROUP BY relationship
order by members desc






/**********Sources of income****************************/
with x as(SELECT t1.id,unnest(string_to_array(livelihood_income_sources,';')) 
from households t1
inner join wfp_households t2 on t2.Key=t1.ref_id
)		  
select x.unnest as livelihood_income_source  from x
left join system_code_detail_view t2 on t2.parent_code='Sources of income' and trim(t2.description)=trim(x.unnest)
where t2.id is null
group by x.unnest