select distinct t1.state,t1.district,village
from crf_households t1
INNER JOIN geo_view t2 ON LOWER(t1.state)=LOWER(t2.state) AND LOWER(t2.district)=LOWER(t1.district)
LEFT JOIN communities T3 ON LOWER(T3.name)=LOWER(village) and t3.district_id=t2.district_id
where t3.Id is null;