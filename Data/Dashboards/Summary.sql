
DROP FUNCTION dashboard_summary_data;

create or replace function dashboard_summary_data(
     _user_id TEXT default null
)  

RETURNS TABLE (	
     households bigint
	 ,districts bigint
	 ,grievances bigint
	 ,closed bigint
) 
as $$
DECLARE sla INT;

BEGIN 
sla:=(SELECT Description from system_code_detail_view WHERE parent_code='GF' and code='SLA_DAYS');
RETURN QUERY 

SELECT t1.households, t2.districts,t3.grievances,t4.closed
FROM 
    (SELECT  count(*) households from households ) t1
CROSS JOIN
    (select count(distinct district_id) districts from households) t2
CROSS JOIN
(select count(*) grievances from grievances) t3
CROSS JOIN
(select count(*) closed from grievances where closed_by_id is not null) t4	;
	
end;
$$ language plpgsql;