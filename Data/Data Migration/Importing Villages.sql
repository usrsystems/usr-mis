INSERT INTO public.communities(
	 created_on, name, designation_id, district_id)
	select '2024-01-01',t1.correct_name,t4.id,t2.id
	from new_communities t1
	inner join districts t2 on t2.name=t1.district
	inner join states t3 on t3.name=t1.state
	inner join system_code_details t4 on lower(t4.description)=lower(t1.settlement)
	
	
	/*Insert new IDP Camps */
INSERT INTO public.system_code_details(system_code_id, code, description,order_no)
select distinct t3.id,t1.idp_camp,t1.idp_camp,-10
from crf_households t1
inner join system_codes t3 on t3.code='IDPCamps'
left join system_code_details t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.idp_camp))  
where hh_in_idp_camp='Yes' and t2.id  is null and length(t1.idp_camp)>1 
order by t1.idp_camp;