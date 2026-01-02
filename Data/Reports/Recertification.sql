--DROP FUNCTION household_summary;
create or replace function recertification_summary(
     _type_id INT default null,
	 _state_id INT default null,
	 _region_id INT default null,
	 _district_id INT default null,
	 _centre_id INT default null,
	 _status_id INT default null
)  RETURNS TABLE (
        count BIGINT,
        district TEXT,region TEXT,state TEXT
) 
as $$
begin
    RETURN QUERY SELECT COUNT(*) as Count,t2.district,t2.region,t2.state 
FROM household_updates t0
INNER JOIN 	households t1 ON t1.id=t0.household_id
INNER JOIN geo_view t2 ON t2.district_id=t1.district_id
WHERE (t2.state_id=_state_id or _state_id is null)
and (t2.district_id=_district_id or _district_id is null)
and (t2.region_id=_region_id or _region_id is null)
and (t1.registration_centre_id=_centre_id or _centre_id is null)
and (t2.region_id=_region_id or _region_id is null)
and (t1.status_id=_status_id or _status_id is null)
GROUP BY t2.district,t2.region,t2.state;
end;
$$ language plpgsql;

--DROP FUNCTION recertification_details;
create or replace function recertification_details(
     _type_id INT default null,
	 _state_id INT default null,
	 _region_id INT default null,
	 _district_id INT default null,
	 _centre_id INT default null,
	 _status_id INT default null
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
	,registration_point TEXT
	,registration_plan TEXT
	 ,survey_date TEXT
	 ,Status TEXT
) 
as $$
begin
    RETURN QUERY 
	SELECT t1.srn
	,t1.identity_number
	,t3.description as identity_type
	,CONCAT (t1.first_name,' ',t1.last_name,t1.other_names) as applicant_name
	,t4.description as is_applicant_head
	,t1.phone_number
	,t1.address	
	,t2.district,t2.region,t2.state 
	,t6.name as registration_point
	,t7.name as registration_plan
	,to_char(t1.survey_date, 'YYYY-MM-DD')
	,t5.description as Status
FROM household_updates t0
INNER JOIN 	households t1 ON t1.id=t0.household_id
INNER JOIN geo_view t2 ON t2.district_id=t1.district_id
LEFT JOIN system_code_details t3 ON t3.id=t1.identity_type_id
INNER JOIN system_code_details t4 ON t4.id=t1.is_applicant_head_id 
INNER JOIN system_code_details t5 ON t5.id=t1.status_id 
INNER JOIN registration_centres t6 ON t6.id=t1.registration_centre_id 
INNER JOIN registration_periods t7 ON t7.id=t1.registration_period_id 
WHERE (t2.state_id=_state_id or _state_id is null)
and (t2.district_id=_district_id or _district_id is null)
and (t2.region_id=_region_id or _region_id is null)
and (t1.registration_centre_id=_centre_id or _centre_id is null)
and (t2.region_id=_region_id or _region_id is null)
and (t1.status_id=_status_id or _status_id is null);

end;
$$ language plpgsql;