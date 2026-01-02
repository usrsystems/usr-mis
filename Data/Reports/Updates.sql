DROP FUNCTION updates_summary;
create or replace function updates_summary(
     _type_id INT default null,
	 _state_id INT default null,
	 _region_id INT default null,
	 _district_id INT default null,
	 _status_id INT default null,
	_change_type_id INT default null
)  RETURNS TABLE (
        count BIGINT,
        district TEXT,region TEXT,state TEXT
) 
as $$
begin
    RETURN QUERY SELECT COUNT(*) as Count,t2.district,t2.region,t2.state 
FROM changes t0
INNER JOIN 	households t1 ON t1.id=t0.household_id
INNER JOIN geo_view t2 ON t2.district_id=t1.district_id
WHERE (t2.state_id=_state_id or _state_id is null)
and (t2.district_id=_district_id or _district_id is null)
and (t2.region_id=_region_id or _region_id is null)
and (t2.region_id=_region_id or _region_id is null)
and (t0.status_id=_status_id or _status_id is null)
and (t0.change_type_id=_change_type_id or _change_type_id is null)
GROUP BY t2.district,t2.region,t2.state;
end;
$$ language plpgsql;

/*:::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/

DROP FUNCTION updates_details;
create or replace function updates_details(
     _type_id INT default null,
	 _state_id INT default null,
	 _region_id INT default null,
	 _district_id INT default null,
	 _status_id INT default null,
	 _change_type_id INT default null
)  RETURNS TABLE (
	 srn TEXT  
	,applicant_name TEXT	
	,phone_number varchar
    ,district TEXT
	,region TEXT
	,state TEXT
	,update_type TEXT
	,created_on TEXT
	,approved_on TEXT
	,status TEXT
) 
as $$
begin
    RETURN QUERY 
	SELECT t1.srn
	
	,CONCAT (t1.first_name,' ',t1.last_name,t1.other_names) as applicant_name
	,t1.phone_number
	,t2.district,t2.region,t2.state 
	,t6.description as update_type
	,to_char(t1.created_on, 'YYYY/MM/DD') as created_on
	,to_char(t1.approved_on, 'YYYY/MM/DD') as approved_on
	,t5.description as Status
FROM changes t0
INNER JOIN 	households t1 ON t1.id=t0.household_id
INNER JOIN geo_view t2 ON t2.district_id=t1.district_id
LEFT JOIN system_code_details t3 ON t3.id=t1.identity_type_id
INNER JOIN system_code_details t4 ON t4.id=t1.is_applicant_head_id 
INNER JOIN system_code_details t5 ON t5.id=t0.status_id 
INNER JOIN system_code_details t6 ON t6.id=t0.change_type_id 
WHERE (t2.state_id=_state_id or _state_id is null)
and (t2.district_id=_district_id or _district_id is null)
and (t2.region_id=_region_id or _region_id is null)
and (t0.change_type_id=_change_type_id or _change_type_id is null)
and (t2.region_id=_region_id or _region_id is null)
and (t0.status_id=_status_id or _status_id is null);

end;
$$ language plpgsql;