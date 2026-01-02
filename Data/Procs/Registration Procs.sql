DROP FUNCTION registration_sample_set;
create or replace FUNCTION registration_sample_set(
   user_id VARCHAR  default null,
   registration_period_id int default null,
   sample_size INT default null,
   state_id INT default null,
   region_id INT default null,
   district_id INT default null,
   notes VARCHAR  default null,
   verification_type_id int default null
   
)  RETURNS integer
language plpgsql as
 $$
declare code_id integer;lastid verification_visits.id%TYPE;totalRecords integer;open_status_id integer;approved_status_id integer;recommended_status_id integer;visit_type VARCHAR;
BEGIN

code_id:=(select id from system_code_detail_view where parent_code='HRS' AND code='Pending');
open_status_id:=(select id from system_code_detail_view where parent_code='RCS' AND code='Open');
visit_type:=(select code from system_code_detail_view where id=verification_type_id);
recommended_status_id:=(select id from system_code_detail_view where parent_code='HRS' AND code='V');
approved_status_id:=(select id from system_code_detail_view where parent_code='HRS' AND code='USRH');
if visit_type='Random' then

totalRecords:=(select count(*) 
			   FROM households t1 
					inner join geo_view t2 on t1.district_id=t2.district_id
					WHERE t1.status_id=approved_status_id 
			        and (t1.district_id=$6 or $6 is null)
					and (t2.region_id=$5 or $5 is null)
					and (t2.state_id=$4 or $4 is null)
			        and (t1.registration_period_id=$2 or $2 is null)
			  );
if totalRecords<sample_size then
RAISE EXCEPTION 'Requested sample size of % is greater than the available % approved record(s)', sample_size,totalRecords;
end if;

INSERT INTO public.verification_visits(
	 registration_period_id, households,captured,verification_type_id, district_id, region_id, state_id, notes, status_id, created_by_id,created_on)
	VALUES (registration_period_id, sample_size,0,verification_type_id, district_id, region_id, state_id, notes, open_status_id, user_id,current_date)
	 RETURNING id into lastid;
 
INSERT INTO PUBLIC.verification_visit_households(verification_visit_id, status_id, household_id)
SELECT  lastid,code_id,t1.id
 FROM households t1 
 inner join geo_view t2 on t1.district_id=t2.district_id
 	WHERE t1.status_id=approved_status_id 
	and (t1.district_id=$6 or $6 is null)
	and (t2.region_id=$5 or $5 is null)
	and (t2.state_id=$4 or $4 is null)
	 and (t1.registration_period_id=$2 or $2 is null)
	 ORDER BY RANDOM()
 LIMIT sample_size;
else

totalRecords:=(select count(*) 
			   FROM households t1 
					inner join geo_view t2 on t1.district_id=t2.district_id
					WHERE t1.status_id=recommended_status_id
	                and  (t1.district_id=$6 or $6 is null)
	                and (t2.region_id=$5 or $5 is null)
	                and (t2.state_id=$4 or $4 is null)
			        and (t1.registration_period_id=$2 or $2 is null)
			  );
if totalRecords<=0 then
RAISE EXCEPTION 'Sorry, there are no households recommended for verification.';
end if;

INSERT INTO public.verification_visits(
	 registration_period_id, households,captured,verification_type_id, district_id, region_id, state_id, notes, status_id, created_by_id,created_on)
	VALUES (registration_period_id, 0,0,verification_type_id, district_id, region_id, state_id, notes, open_status_id, user_id,current_date)
	 RETURNING id into lastid;
 
INSERT INTO PUBLIC.verification_visit_households(verification_visit_id, status_id, household_id)
SELECT  lastid,code_id,t1.id
 FROM households t1 
 inner join geo_view t2 on t1.district_id=t2.district_id
 	WHERE t1.status_id=recommended_status_id
	and  (t1.district_id=$6 or $6 is null)
	and (t2.region_id=$5 or $5 is null)
	and (t2.state_id=$4 or $4 is null);
	
 update public.verification_visits set households=(select count(*) from verification_visit_households where verification_visit_id=lastid )
 where id=lastid;

 
end if;
code_id:=(select id from system_code_detail_view where parent_code='HRS' AND code='InVerification');
update households as t1 
set status_id=code_id from verification_visit_households t2 
where t2.household_id=t1.id and t2.verification_visit_id=lastid;

    RETURN lastid;
--	RETURN 1;
/*EXCEPTION
   WHEN OTHERS THEN
   ROLLBACK;*/
END;$$;


/*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/
--DROP FUNCTION duplicate_check;
CREATE OR REPLACE FUNCTION duplicate_check(
   _id integer default null,
   _phone text default null,
   _name text default null,
   _id_number text default null
 )  RETURNS integer
language plpgsql as
 $$
declare _status_id integer;_reason_id integer;
BEGIN
_status_id:=(select id from system_code_detail_view where parent_code='HRS' AND code='D');

/*Duplicate by Name*/
IF _name IS NOT NULL AND EXISTS (
	SELECT 1 FROM households t1 WHERE CONCAT(t1.first_name,' ',t1.middle_name,' ',t1.last_name,' ',t1.other_names)=_name and t1.id<>_id
)
THEN
  _reason_id:=(select id from system_code_detail_view where parent_code='DR' AND code='Names'); 
update households set status_id=_status_id, duplicate_reason_id=_reason_id where id=_id;

INSERT INTO public.household_duplicates(household_id,duplicate_id, reason_id)
SELECT _id,t1.id,_reason_id FROM households t1 WHERE CONCAT(t1.first_name,' ',t1.middle_name,' ',t1.last_name,' ',t1.other_names)=_name and t1.id<>_id;

END IF;
/*Duplicate by Phone*/
IF _phone IS NOT NULL AND EXISTS (
	SELECT 1 FROM households t1 WHERE phone_number=_phone and t1.id<>_id
)
THEN
  _reason_id:=(select id from system_code_detail_view where parent_code='DR' AND code='Phone'); 
update households set status_id=_status_id, duplicate_reason_id=_reason_id where id=_id;

INSERT INTO public.household_duplicates(household_id,duplicate_id, reason_id)
SELECT _id,t1.id,_reason_id FROM households t1 WHERE phone_number=_phone and t1.id<>_id;

END IF;

/*Duplicate by Id Number*/
IF _id_number IS NOT NULL AND EXISTS (
	SELECT 1 FROM households t1 WHERE identity_number is not null and identity_number=_id_number and t1.id<>_id
)
THEN
  _reason_id:=(select id from system_code_detail_view where parent_code='DR' AND code='ID'); 
update households set status_id=_status_id, duplicate_reason_id=_reason_id where id=_id;

INSERT INTO public.household_duplicates(household_id,duplicate_id, reason_id)
SELECT _id,t1.id,_reason_id FROM households t1 WHERE  identity_number is not null and identity_number=_id_number and t1.id<>_id;


END IF;

RETURN 1;
/*EXCEPTION
   WHEN OTHERS THEN
   ROLLBACK;*/
END;$$