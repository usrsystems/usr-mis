DROP FUNCTION household_enrolment_details;
create or replace function household_enrolment_details(
     _type_id INT default null,
	 _state_id INT default null,
	 _region_id INT default null,
	 _district_id INT default null,
	 _centre_id INT default null,
	 _status_id INT default null,
	 _programme_id INT default null
)  RETURNS TABLE (
        srn TEXT
     ,identity_number TEXT
	 ,identity_type TEXT
	,applicant_name TEXT
	,is_applicant_head TEXT
	,phone_number varchar
	,address TEXT
     ,district TEXT
	 ,region TEXT
	 ,state TEXT
	 ,enrolment_date TEXT
	 ,programme TEXT
) 
as $$
begin
    RETURN QUERY 
	
	SELECT 
	t1.srn
	,t1.identity_number
	,t3.description as identity_type
	,CONCAT (t1.first_name,' ',t1.last_name,t1.other_names) as applicant_name
	,t4.description as is_applicant_head
	,t1.phone_number
	,t1.address	
	,t2.district,t2.region,t2.state 
    ,to_char(t0.enrolment_date,'YYYY-MM-DD') as enrolment_date
	,t5.description as programme
	FROM household_enrolments t0
	INNER JOIN households t1 on t1.id=t0.household_id
INNER JOIN geo_view t2 ON t2.district_id=t1.district_id
LEFT JOIN system_code_details t3 ON t3.id=t1.identity_type_id
INNER JOIN system_code_details t4 ON t4.id=t1.is_applicant_head_id 
INNER JOIN system_code_details t5 ON t5.id=t0.programme_id
INNER JOIN feedback_update_details t6 ON t6.id=t0.feedback_update_detail_id
INNER JOIN feedback_updates t7 ON t7.id=t6.feedback_update_id
WHERE t7.status_id=290 
and (t2.state_id=_state_id or _state_id is null)
and (t2.district_id=_district_id or _district_id is null)
and (t2.region_id=_region_id or _region_id is null)
and (t1.status_id=_status_id or _status_id is null)
and (t0.programme_id=_programme_id or _programme_id is null);
end;
$$ language plpgsql;

DROP FUNCTION household_enrolment_summary;
create or replace function household_enrolment_summary(
 _type_id INT default null,
	 _state_id INT default null,
	 _region_id INT default null,
	 _district_id INT default null,
	 _centre_id INT default null,
	 _status_id INT default null,
	 _programme_id INT default null
)  RETURNS TABLE (
        count BIGINT,
        district TEXT,region TEXT,state TEXT
) 
as $$
begin
    RETURN QUERY 
	SELECT COUNT(*) as Count,t2.district,t2.region,t2.state 
	FROM household_enrolments t0
	INNER JOIN households t1 on t1.id=t0.household_id
INNER JOIN geo_view t2 ON t2.district_id=t1.district_id
INNER JOIN feedback_update_details t6 ON t6.id=t0.feedback_update_detail_id
INNER JOIN feedback_updates t7 ON t7.id=t6.feedback_update_id
WHERE t7.status_id=290 
and (t2.state_id=_state_id or _state_id is null)
and (t2.district_id=_district_id or _district_id is null)
and (t2.region_id=_region_id or _region_id is null)
and (t1.status_id=_status_id or _status_id is null)
and (t0.programme_id=_programme_id or _programme_id is null)
GROUP BY t2.district,t2.region,t2.state;
end;
$$ language plpgsql;