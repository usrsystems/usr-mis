with x as (
select t2.PARENT_KEY from data_validation_exceptions t1 inner join crf_household_members t2 on t2.id=t1.crf_household_member_id
	where crf_household_member_id is not null
)

select count(*) from crf_households t1
left join data_validation_exceptions t2 on t2.crf_household_id =t1.id
left join x on x.PARENT_KEY=t1.PARENT_KEY
where t2.crf_household_id is null and x.PARENT_KEY is null





drop table crf_households_clean;
with x as (
select t2.PARENT_KEY from data_validation_exceptions t1 inner join crf_household_members t2 on t2.id=t1.crf_household_member_id
	where crf_household_member_id is not null
)

select t1.PARENT_KEY into crf_households_clean  from crf_households t1
left join data_validation_exceptions t2 on t2.crf_household_id =t1.id
left join x on x.PARENT_KEY=t1.PARENT_KEY
where t2.crf_household_id is null and x.PARENT_KEY is null


UPDATE crf_households AS t1
SET clean=true
FROM crf_households_clean t2
WHERE t1.PARENT_KEY=t2.PARENT_KEY;


-- Clean by programme - Households

select count(*),programme_recipient_type  from crf_households t1
left join data_validation_exceptions t2 on t2.crf_household_id =t1.id
where t2.crf_household_id is null 
group by programme_recipient_type;

-- Clean Members

	
select count(*),programme_recipient_type  
from crf_household_members t2 
inner join crf_households t3 on t3.PARENT_KEY=t2.PARENT_KEY
left join data_validation_exceptions t1 on t1.crf_household_member_id=t2.id
where t1.crf_household_member_id is null
group by programme_recipient_type;



-- Dirty by programme and Members
select count(*),programme_recipient_type 
from data_validation_exceptions t1 
inner join crf_household_members t2 on t2.id=t1.crf_household_member_id
inner join crf_households t3 on t3.PARENT_KEY=t2.PARENT_KEY
where crf_household_member_id is not null
group by programme_recipient_type;



/*Update Members*/






-- Exception by Programme 

select t3.description,count(*)  from crf_households t1
inner join data_validation_exceptions t2 on t2.crf_household_id =t1.id
inner join data_validation_rules t3 on t3.id=t2.data_validation_rule_id
where programme_recipient_type='SNHCP-Regular Baxnaano'
group by t3.description

-- Members
select t3.description,count(*)  from crf_household_members m
inner join crf_households t1 on  t1.PARENT_KEY=m.PARENT_KEY
inner join data_validation_exceptions t2 on t2.crf_household_member_id =m.id
inner join data_validation_rules t3 on t3.id=t2.data_validation_rule_id
where programme_recipient_type='SNHCP-Regular Baxnaano'
group by t3.description

--Numbers by Programme]
select programme_recipient_type,count(*)  from crf_household_members m
inner join crf_households t1 on  t1.PARENT_KEY=m.PARENT_KEY
group by programme_recipient_type






-- Clean HH + Members
with x as (
select t2.PARENT_KEY from data_validation_exceptions t1 inner join crf_household_members t2 on t2.id=t1.crf_household_member_id
	where crf_household_member_id is not null
)
select programme_recipient_type,count(*)  from crf_households t1
left join data_validation_exceptions t2 on t2.crf_household_id =t1.id
left join x on x.PARENT_KEY=t1.PARENT_KEY
where t2.crf_household_id is null and x.PARENT_KEY is null
group by programme_recipient_type;