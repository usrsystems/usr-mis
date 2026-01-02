 select * from welfare_score_run_test(household:=178445,category:=462) order by  score_id . =114

select * from welfare_score_run(household:=178445,category:=462)


SELECT * from hws_constants WHERE id=114


SELECT COALESCE( sum ( (SELECT count(id) From household_members WHERE household_id=248934 AND date_of_birth>NOW()- INTERVAL '15 year' )
                                  +(SELECT count(id) From household_members WHERE household_id=248934 AND date_of_birth<NOW() - INTERVAL '65 year' ))/
								  
								  
                              NULLIF(( SELECT cast(count(id) as numeric)  From household_members WHERE household_id=248934
 								AND date_of_birth> NOW() - INTERVAL '65 year' AND date_of_birth< NOW()- INTERVAL '15 year'  ),0),0) as ratio
								
								
					SELECT id,srn FROM households where welfare_score is null limit 100
					
					select * from Household_Assets where household_id=178445
					
					select * from regions where code not in (select name from hws_constants)
					
					select * from hws_constants where name = 'S0502'
					
					select * from HWS_Weights where hws_constant_id= 113
					
					
					INSERT INTO public.hws_weights(hws_constant_id, category_id, weight)					
					select 114, category_id, weight from HWS_Weights where hws_constant_id= 97
					
					
					select * from hws_constants where id not in (select hws_constant_id from HWS_Weights)
					
					
					
					
					
					
					
select t3.name,score,* from hws_scores t1
inner join HWS_Constants t3 on t3.id=t1.HWS_Constant_id
where t1.household_id=110991
order by t3.id