SELECT count(*)
 FROM wfp_households t1
 
 /***************/
;with x as(
select t1.village,t1.district,t3.district as geo_master_district,t1.region,t1.state,t1.id,main_mobile_no,Key
from wfp_households t1
left join geo_view_community t3 on TRIM(LOWER(t3.community))=TRIM(LOWER(t1.village))
left join households t0 on t0.ref_id=t1.Key
where t0.ref_id is null order by t1.id
	)
	
	SELECT
	id,
   village,
    district,
    string_agg(geo_master_district, ', ') AS geo_master_district,
	region,state,main_mobile_no,Key
FROM
    x
GROUP BY
    village,
    district,region,state,id,main_mobile_no,Key;
	
	





