-- Initial List
delete from communities where id>1
ALTER SEQUENCE communities_id_seq RESTART WITH 2

INSERT INTO public.communities(
	created_on, created_by_id,name, designation_id, district_id)
select current_date,'8027e130-c299-443a-8fd6-5da19f9b60ad',village,462 as designation_id,t2.district_id
from geo_master_list t1
INNER JOIN geo_view t2 ON t1.state=t2.state AND t2.region=t1.region AND t2.district=t1.district




update crf_households set state=upper(state),district=upper(district),village=upper(village);
update states set name=upper(name);
update districts set name=upper(name);
update communities set name=upper(name);




INSERT INTO public.communities(
	created_on, created_by_id,name, designation_id, district_id)
select distinct current_date,'8027e130-c299-443a-8fd6-5da19f9b60ad',village,461 as designation_id,t2.district_id
from crf_households t1
INNER JOIN geo_view t2 ON LOWER(t1.state)= LOWER(t2.state) AND  LOWER(t2.district)= LOWER(t1.district)
LEFT JOIN communities T3 ON  LOWER(T3.name)= LOWER(village) and t3.district_id=t2.district_id
where t3.Id is null;



INSERT INTO public.communities(
	created_on, created_by_id,name, designation_id, district_id)
select distinct current_date,'8027e130-c299-443a-8fd6-5da19f9b60ad',correct_name,t4.id as designation_id,t2.district_id
from new_communities t1
INNER JOIN geo_view t2 ON t1.state=t2.state AND t2.district=t1.district
INNER JOIN system_code_detail_view t4 on t4.parent_code='PMTRegionModel' and TRIM(LOWER(t4.description))=TRIM(LOWER(t1.settlement))
LEFT JOIN communities T3 ON T3.name=correct_name and t3.district_id=t2.district_id
where t3.Id is null;
