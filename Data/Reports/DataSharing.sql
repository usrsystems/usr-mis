--DROP FUNCTION data_sharing_details;
create or replace function data_sharing_details(
      _partner_id INT default null,
       _status_id INT default null
)  RETURNS TABLE (
       partner varchar
       ,created_on Text
		,status text
		,data_format text
) 
as $$
begin
    RETURN QUERY 
	SELECT 	
	t1.partner_name as partner
	,to_char(t1.created_on,'YYYY-MM-DD') as created_on
	,t2.description as status
	,t3.description as data_format 
	FROM data_requests t0
	INNER JOIN partners t1 on t1.id=t0.partner_id
	INNER JOIN system_code_details t2 on t2.id=t0.status_id
	INNER JOIN system_code_details t3 on t3.id=t0.data_format_id
WHERE  (t0.status_id=_status_id or _status_id is null)
and (t0.partner_id=_partner_id or _partner_id is null);

end;
$$ language plpgsql;


--DROP FUNCTION data_sharing_summary;
create or replace function data_sharing_summary(
      _partner_id INT default null,
       _status_id INT default null
)  RETURNS TABLE (
        pending BIGINT,
	    approved BIGINT,
	 rejected BIGINT,
	 total BIGINT,
     partner varchar
) 
as $$
begin
    RETURN QUERY 
	SELECT 
	SUM(CASE WHEN t2.code='Pending' then 1 else 0 end) as pending
	,SUM(CASE WHEN t2.code='Approved' then 1 else 0 end) as approved
	,SUM(CASE WHEN t2.code='Rejected' then 1 else 0 end) as rejected
	,COUNT(*) as total,
	t1.partner_name as partner
	FROM data_requests t0
	INNER JOIN partners t1 on t1.id=t0.partner_id
	INNER JOIN system_code_details t2 on t2.id=t0.status_id
WHERE  (t0.status_id=_status_id or _status_id is null)
and (t0.partner_id=_partner_id or _partner_id is null)
GROUP BY t1.partner_name;
end;
$$ language plpgsql;