-- FUNCTION: public.check_crf_household_members(character varying, integer, timestamp without time zone)

-- DROP FUNCTION IF EXISTS public.check_crf_household_members(character varying, integer, timestamp without time zone);

CREATE OR REPLACE FUNCTION public.check_crf_household_members(
	_user_id character varying DEFAULT NULL::character varying,
	_id integer DEFAULT NULL::integer,
	_effective_date timestamp without time zone DEFAULT NULL::timestamp without time zone)
    RETURNS integer
    LANGUAGE 'plpgsql'
    COST 100
    VOLATILE PARALLEL UNSAFE
AS $BODY$
BEGIN

PERFORM update_crf_household_members_empty_columns();



INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 84,t1.id  from crf_household_members t1  where first_member_name  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 85,t1.id  from crf_household_members t1  where second_member_name  is null;

--INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
--select 86,t1.id  from crf_household_members t1  where third_member_name  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 87,t1.id  from crf_household_members t1  where third_member_name  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 88,t1.id  from crf_household_members t1  where fourth_member_name  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 93,t1.id  from crf_household_members t1  where  sex  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 94,t1.id  from crf_household_members t1  where know_exact_age ='Yes' and  length(date_of_birth)=0;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 95,t1.id  from crf_household_members t1  where know_exact_age ='No' and age_years is null  and age_in_months_less_than_1_yr IS null;



INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 97,t1.id  from crf_household_members t1  where  age_years='0.0' and  length(age_in_months_less_than_1_yr)=0;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id,exception_value)
select 98,t1.id,t1.relationship_to_ho_h  from crf_household_members t1  
left join system_code_details  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.relationship_to_ho_h))  where t2.id  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 99,t1.id  from crf_household_members t1  where relationship_to_ho_h='Other' and relationship_to_ho_h_other  is null is null;

/*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 101,t1.id  from crf_household_members t1  where mother_resides_in_hh='Yes' and serial_number_mother is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 103,t1.id  from crf_household_members t1  where  father_resides_in_hh='Yes' and serial_number_father  is null;



INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 106,t1.id  from crf_household_members t1  where 
(( age_years::decimal not between 12 and 49) )
and pregnant is not null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 109,t1.id  from crf_household_members t1  where 
 ( age_years::decimal>=5)
and can_read  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 110,t1.id  from crf_household_members t1  where 
(age_years::decimal<5) 
and can_read is not null;

/*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 111,t1.id  from crf_household_members t1  where 
 ( age_years::decimal)>=5
and can_write  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 112,t1.id  from crf_household_members t1  where 
 ((age_years::decimal)<5)
and can_write is not null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 114,t1.id  from crf_household_members t1  where 
 ((age_years::decimal)<3)
and schooling_currently is not null;

update crf_household_members set  level_of_schooling=REPLACE(level_of_schooling, 'to', '-') where level_of_schooling like '%to%';

update crf_household_members set  highest_education= REPLACE(highest_education, 'to', '-') where highest_education like '%to%';

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 116,t1.id  from crf_household_members t1  where schooling_currently='No' and schooled_before  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 118,t1.id  from crf_household_members t1  where 
 ((age_years::decimal<5)  or t1.pregnant='Yes' or t1.lactating ='Yes')
and t1.malnutrition  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 119,t1.id  from crf_household_members t1  where malnutrition='Yes' and treatment  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 120,t1.id  from crf_household_members t1  where 
 ((age_years::decimal)<5  or t1.pregnant='Yes')
and t1.vaccination  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 133,t1.id  from crf_household_members t1  
where (age_years::decimal<5 AND t1.pregnant<>'NO')
and t1.vaccination  is not null;

/*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 121,t1.id  from crf_household_members t1  where 
 (t1.pregnant='Yes' or T1.lactating ='Yes')
and t1.pre_natal_care  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 134,t1.id  from crf_household_members t1  where 
 (t1.pregnant='No' and T1.lactating='No')
and t1.pre_natal_care  is NOT null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 122,t1.id  from crf_household_members t1  where  disability  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 123,t1.id  from crf_household_members t1  where chronic_illness  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 124,t1.id  from crf_household_members t1  where health_insurance  is null;
INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 125,t1.id  from crf_household_members t1  where 
 ((age_years::decimal)>=10 )
and t1.worked_last_7days  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 126,t1.id  from crf_household_members t1  where 
 ((age_years::decimal)<10)
and t1.worked_last_7days  is not null;



INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id,exception_value)
select 128,t1.id,sector_last7days  from crf_household_members t1 
left join system_code_details  t2 on TRIM(LOWER(t2.description)) = TRIM(LOWER(t1.sector_last7days))   
where worked_last_7days ='Yes' and t2.id  is null;

INSERT INTO public.data_validation_exceptions(data_validation_rule_id, crf_household_member_id)
select 131,t1.id  from crf_household_members t1  where worked_last_7days ='No' and willing_to_work_last7_days  is null;

update scope_data_imports  set with_exceptions=(select COUNT(DISTINCT crf_household_member_id)
from data_validation_exceptions t1 inner join data_validation_rules t2 on t2.id=t1.data_validation_rule_id where t2.type_id=_id) where id=_id;

update scope_data_imports  set records=(select COUNT(*) from crf_household_members)  where id=_id;

 RETURN 1;
 
END;
$BODY$;

ALTER FUNCTION public.check_crf_household_members(character varying, integer, timestamp without time zone)
    OWNER TO postgres;
	
	
	
