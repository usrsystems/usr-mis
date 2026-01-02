
INSERT INTO public.household_members(household_id, ref_id, serial_no, serial_number,
--identity_type_id,mother_id,father_id
 identity_number,identity_type_id,Other_Identity_Number,first_name,middle_name, last_name,other_names,sex_id
,Knows_DOB_Id,date_of_birth,Age_In_Years,Age_In_Months,Month_Of_Birth_Id
,relationship_id,relationship_other,is_mother_resident_id, mother_serial_number, is_father_resident_id, father_serial_number,

									 
marital_status_id, is_pregnant_id,is_lactating_id, member_can_read_id, member_can_write_id, is_attending_school_id, current_school_level_id, has_attended_school_id, highest_school_level_id,
	  is_malnutritioned_id, has_received_treatment_id, has_received_vaccine_id, has_disability_id, has_chronic_illness_id, has_health_insurance_id, has_worked_in_month_id, month_main_activity_id, 
	  sector_id,sector_other, is_job_searching_id, has_received_pre_natal_care_id
	 
	  )

SELECT 
h.id as household_id,t1.ROSTER_KEY,t1.member_serial_no,t1.member_serial_no,
national_id_no,v1.id as identity_type_id,other_id_type_number,first_member_name,second_member_name,third_member_name,fourth_member_name,t3.id sex_id
,v2.id as Knows_DOB_Id
, TO_DATE(date_of_birth,'dd/mm/yyyy')
,NULLIF(age_years,'')::decimal
,NULLIF(age_in_months_less_than_1_yr,'')::integer
,v3.id as Month_Of_Birth_Id
,t4.id relationship_id,relationship_to_Ho_H_other as relationship_other
,t6.id AS is_mother_resident_id,serial_number_mother,t8.id AS is_father_resident_id,serial_number_father,t9.id AS marital_status_id
,v4.id as is_pregnant_id,t10.id AS is_lactating_id,
t11.id AS member_can_read_id,t12.id AS member_can_write_id,t13.id AS is_attending_school_id,t14.id AS current_school_level_id,t15.id AS has_attended_school_id,t16.id AS highest_school_level_id,
t17.id as is_malnutritioned_id,t18.id AS has_received_treatment_id,t19.id AS has_received_vaccine_id,t20.id AS has_disability_id,t21.id AS has_chronic_illness_id,t22.Id AS has_health_insurance_id,
t23.id AS has_worked_in_month_id,t24.Id AS month_main_activity_id,t25.id AS sector_id,sector_last7days_other,t26.id AS is_job_searching_id,t27.id AS has_received_pre_natal_care_id
FROM crf_household_members t1
INNER JOIN households h on h.ref_id=t1.PARENT_KEY
INNER JOIN  system_code_details t3 ON TRIM(LOWER(t3.description))=TRIM(LOWER(t1.sex))
INNER JOIN  system_code_detail_view t4 ON TRIM(LOWER(t4.description))=TRIM(LOWER(t1.relationship_to_Ho_H)) and t4.parent_code='Relationship'
--INNER JOIN  system_code_details t5 ON t5.description))=TRIM(LOWER(t1.mother_alive
LEFT JOIN  system_code_details t6 ON TRIM(LOWER(t6.description))=TRIM(LOWER(t1.mother_resides_in_HH)) and t6.system_code_Id=3 --Boolean Answers
--INNER JOIN  system_code_details t7 ON t7.description))=TRIM(LOWER(t1.father_alive
LEFT JOIN  system_code_details t8  ON TRIM(LOWER(t8.description))=TRIM(LOWER(t1.father_resides_in_HH)) and t8.system_code_Id=3
LEFT JOIN  system_code_details t9  ON TRIM(LOWER(t9.description))=TRIM(LOWER(t1.marital_status))
LEFT JOIN  system_code_details t10 ON TRIM(LOWER(t10.description))=TRIM(LOWER(t1.lactating)) and t10.system_code_Id=3
LEFT JOIN  system_code_details t11 ON TRIM(LOWER(t11.description))=TRIM(LOWER(t1.can_read)) and t11.system_code_Id=3
LEFT JOIN  system_code_details t12 ON TRIM(LOWER(t12.description))=TRIM(LOWER(t1.can_write)) and t12.system_code_Id=3
LEFT JOIN  system_code_details t13 ON TRIM(LOWER(t13.description))=TRIM(LOWER(t1.schooling_currently)) and t13.system_code_Id=3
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
LEFT JOIN  system_code_details t27 ON TRIM(LOWER(t27.description))=TRIM(LOWER(t1.pre_natal_care)) and t27.system_code_Id=3
LEFT JOIN  system_code_detail_view v1 ON TRIM(LOWER(v1.description))=TRIM(LOWER(t1.other_id_type)) and v1.parent_code='IDType'
LEFT JOIN  system_code_details v2 ON TRIM(LOWER(v2.description))=TRIM(LOWER(t1.know_exact_age)) and v2.system_code_Id=3
LEFT JOIN  system_code_details v3 ON TRIM(LOWER(v3.description))=TRIM(LOWER(t1.Birth_month)) 
LEFT JOIN  system_code_details v4 ON TRIM(LOWER(v4.description))=TRIM(LOWER(t1.pregnant)) and v4.system_code_Id=3;




UPDATE households AS h
SET applicant_id=t1.id,first_name=t1.first_name,
middle_name=t1.middle_name,
last_name=t1.last_name,
other_names=t1.other_names,
identity_type_id=t1.identity_type_id,
identity_number=t1.identity_number
FROM household_members t1 
inner join households t3 on t3.id=t1.household_id 
INNER JOIN crf_households t2 ON t2.Parent_Key=t3.ref_id
WHERE h.id=t1.household_id and t1.serial_no::integer=t2.serial_no_in_individuals_sheet::integer;



/*
UPDATE households AS h
SET community_id=t3.id
FROM wfp_households t1
INNER JOIN geo_view t2 ON t1.state=t2.state AND t2.region=t1.region AND t2.district=t1.district
inner join communities t3 on t3.name=t1.village 
where h.ref_id=t1.Key and t3.district_id=h.district_id;
*/

/*agriculture_types*/
with x as(SELECT t1.id,unnest(string_to_array(agriculture_types,',')) 
from household_members t1
inner join households t0 on t0.id=t1.household_id
inner join crf_household_members t2 on t2.member_serial_no=t1.serial_number and t2.parent_key=t0.ref_id and agriculture_types is not null
)

INSERT INTO public.Member_Agriculture_Activities(Household_Member_Id, Agriculture_Activity_Id)
select x.id,t2.id from x
inner join system_code_detail_view t2 on t2.parent_code='AgricultureActivities' and trim(t2.description)=trim(x.unnest)


