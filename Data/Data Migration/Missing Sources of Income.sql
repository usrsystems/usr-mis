select count(*),livelihood_income_sources from households t1
inner join wfp_households t3 on t3.Key=t1.ref_id
left join household_incomes t2 on t1.id=t2.household_id
where t2.household_id is null
group by livelihood_income_sources;


/***********************************************************************************************************************/

with x as(
	SELECT t1.id,t1.ref_id,unnest(string_to_array(livelihood_income_sources,';')) 
from households t1
inner join wfp_households t2 on t2.Key=t1.ref_id
)

select x.id,t2.id from x
inner join system_code_detail_view t2 on t2.parent_code='Sources of income' and trim(t2.description)=trim(x.unnest)
where x.ref_id='uuid:bd5d41ed-acee-4a3c-bfcf-c2f869da2042'
;

SELECT t1.id,t1.ref_id,unnest(string_to_array(livelihood_income_sources,';')) 
from households t1
inner join wfp_households t2 on t2.Key=t1.ref_id 
inner join system_code_detail_view t2 on t2.parent_code='Sources of income' and trim(t2.description)=trim(x.unnest)
where ref_id='uuid:bd5d41ed-acee-4a3c-bfcf-c2f869da2042'