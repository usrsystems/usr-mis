--DROP FUNCTION fn_grievances_details;
create or replace function fn_grievances_details(
    _state_id INT default null,
	 _region_id INT default null,
	 _district_id INT default null,	 
	 _status_id INT default null,
	 _sex_id INT default null,
	 _admissibility_id INT default null
)  RETURNS TABLE (
        grievance_number TEXT
		,date_received TEXT
		,receiver_name TEXT
		,receiver_address TEXT
		,receiver_telephone TEXT
		,sex TEXT
		,national_id VARCHAR
		,admissibility TEXT
		,claimant_full_name VARCHAR
		,claimant_address VARCHAR
	    ,claimant_telephone VARCHAR
		,claimant_gender TEXT
		,grievance_category TEXT
		,grievance_description TEXT
		,status TEXT
		,grievance_status TEXT
		,district TEXT
		,region TEXT
		,state  TEXT
) 
as $$
begin RETURN QUERY 
	SELECT  t1.grievance_number
	,TO_CHAR(t1.date_received,'YYYY/MM/DD') as date_received
	,t1.receiver_name
	,t1.receiver_address
	,t1.receiver_telephone
	,t3.description as sex
	,t1.national_id
	,t4.description as admissibility
	,t1.claimant_full_name
	,t1.claimant_address
	,t1.claimant_telephone
	,t5.description as claimant_gender
	,t6.description as grievance_category
	,t1.grievance_description as grievance_description
	,t7.description as status
	,t8.description as grievance_status
	,t2.district,t2.region,t2.state 
	FROM grievances t1
INNER JOIN geo_view t2 ON t2.district_id=t1.district_id
LEFT JOIN system_code_details t3 ON t3.id=t1.sex_id
LEFT JOIN system_code_details t4 ON t4.id=t1.admissibility_id
LEFT JOIN system_code_details t5 ON t5.id=t1.claimant_gender_id
LEFT JOIN system_code_details t6 ON t6.id=t1.grievance_category_id
LEFT JOIN system_code_details t7 ON t7.id=t1.status_id
LEFT JOIN system_code_details t8 ON t8.id=t1.grievance_status_id

WHERE (t2.state_id=_state_id or _state_id is null)
and (t2.district_id=_district_id or _district_id is null)
and (t2.region_id=_region_id or _region_id is null)
and (t1.status_id=_status_id or _status_id is null)
and (t1.claimant_gender_id=_sex_id or _sex_id is null)
and (t1.admissibility_id=_admissibility_id or _admissibility_id is null);

end;
$$ language plpgsql;

--DROP FUNCTION fn_grievances_summary;
create or replace function fn_grievances_summary(
     _state_id INT default null,
	 _region_id INT default null,
	 _district_id INT default null,	 
	 _status_id INT default null,
	 _sex_id INT default null,
	 _admissibility_id INT default null
)  RETURNS TABLE (
        count BIGINT,
        district TEXT,region TEXT,state TEXT
) 
as $$
begin RETURN QUERY 
	SELECT COUNT(*) as Count,t2.district,t2.region,t2.state FROM grievances t1
INNER JOIN geo_view t2 ON t2.district_id=t1.district_id
WHERE (t2.state_id=_state_id or _state_id is null)
and (t2.district_id=_district_id or _district_id is null)
and (t2.region_id=_region_id or _region_id is null)
and (t1.status_id=_status_id or _status_id is null)
and (t1.claimant_gender_id=_sex_id or _sex_id is null)
and (t1.admissibility_id=_admissibility_id or _admissibility_id is null)
GROUP BY t2.district,t2.region,t2.state;
end;
$$ language plpgsql;


/*******************************************************************************************************/


DROP FUNCTION grievance_sla_summary;
create or replace function grievance_sla_summary(
     _category_id INT default null
	 
)  

RETURNS TABLE (	
     OpenWith bigint
	 ,OpenOutside bigint
	 ,ClosedWith bigint
	 ,ClosedOutside bigint
) 
as $$
DECLARE sla INT;

BEGIN 
sla:=(SELECT Description from system_code_detail_view WHERE parent_code='GF' and code='SLA_DAYS');
RETURN QUERY 


SELECT
SUM (CASE WHEN t1.closed_by_id IS NULL AND Extract(day FROM (CURRENT_DATE-t1.created_on))<=sla then 1 else 0 END) OpenWith,
SUM (CASE WHEN t1.closed_by_id IS NULL AND Extract(day FROM (CURRENT_DATE-t1.created_on))> sla then 1 else 0 END) OpenOutside,
SUM (CASE WHEN t1.closed_by_id IS NOT null AND Extract(day FROM (CURRENT_DATE-t1.date_closed))<=sla then 1 else 0 END) ClosedWithin,
SUM (CASE WHEN t1.closed_by_id IS NOT null AND Extract(day FROM (CURRENT_DATE-t1.date_closed))>sla then 1 else 0 END) ClosedOutside
FROM grievances t1 WHERE t1.grievance_category_id=_category_id or _category_id is null;
end;
$$ language plpgsql;	



