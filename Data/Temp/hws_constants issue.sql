select district_id,* from households where id=259343

select * from geo_view where district_id=31


select * from hws_constants where name='S0502'




UPDATE hws_constants AS t1
SET name=t2.code
FROM regions t2
WHERE t1.name=t2.other_name;


select * from regions t1
left join hws_constants t2 on t2.name=t1.code
where t2.name is null;

select * from regions2 order by name;

INSERT INTO public.hws_constants( name, pmt_parameter_id)

select 'S0502',pmt_parameter_id from hws_constants where name= 'S0202'


