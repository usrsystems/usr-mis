--DROP VIEW public.household_asset_view;
 
 CREATE OR REPLACE VIEW public.household_asset_view
 AS 
 SELECT t1.asset_id,t1.household_id,t2.description,t1.asset_number 
 FROM household_assets t1
 INNER JOIN  system_code_details t2 ON t2.id=t1.asset_id;

/*********************************************************************************************/

--DROP VIEW public.household_services_view;
CREATE OR REPLACE VIEW public.household_services_view
 AS 
 SELECT s0.household_id,s1.description primary_school_non_quranic,S2.description primary_school_quranic,s3.description time_to_reach_health_facility,health_facility_distance,
 s4.description freq_mobile_clinic_visits
 
 FROM 
 
 household_services s0
 LEFT JOIN  system_code_details s1 ON s1.id=s0.primary_school_nearby_id
 LEFT JOIN  system_code_details s2 ON s2.id=s0.quranic_school_near_by_id
LEFT JOIN  system_code_details s3 ON s3.id=s0.health_facility_travel_time_id
LEFT JOIN  system_code_details s4 ON s4.id=s0.clinic_frequency_id;
 

/*********************************************************************************************/ 
 
--DROP VIEW public.household_income_view;
CREATE OR REPLACE VIEW public.household_income_view
 AS  
  
SELECT t1.household_id, string_agg(t2.description, ',') AS income_sources  FROM 
household_incomes t1 
INNER JOIN system_code_details t2 ON t2.id=t1.income_type_id
GROUP BY t1.household_id;

/*********************************************************************************************/ 

--DROP VIEW public.household_months_away_view;
CREATE OR REPLACE VIEW public.household_months_away_view
 AS  
SELECT t1.household_id, string_agg(t2.description, ',') AS months_hh_head_away  FROM 
household_months_away t1 
INNER JOIN system_code_details t2 ON t2.id=t1.month_id
GROUP BY t1.household_id