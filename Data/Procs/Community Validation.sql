DROP FUNCTION community_validation_set;
create or replace FUNCTION community_validation_set(
   _user_id VARCHAR  default null, 
   _state_id INT default null,
   _region_id INT default null,
   _district_id INT default null,
	_community_id INT default null
   
)  RETURNS integer
language plpgsql as
 $$
declare _status_id integer;pending_status_id integer;lastid verification_visits.id%TYPE;totalRecords integer;approved_status_id integer;cv_status_id integer;
BEGIN
_status_id:=(select id from system_code_detail_view where parent_code='CVS' AND code='Pending');
pending_status_id:=(select id from system_code_detail_view where parent_code='HRS' AND code='Pending');
cv_status_id:=(select id from system_code_detail_view where parent_code='HRS' AND code='CV');
approved_status_id:=(select id from system_code_detail_view where parent_code='HRS' AND code='A');

INSERT INTO public.community_validations(community_id,district_id, region_id, state_id,created_on, created_by_id,status_id,registration_points,households,rejected)
	VALUES (_community_id,_district_id, _region_id, _state_id,CURRENT_DATE, _user_id, _status_id,0,0,0)
	 RETURNING id into lastid;

/*********************************************************/
INSERT INTO public.community_validation_lists(
	community_validation_id,households, community_id, status_id,rejected)
SELECT  lastid,count(*) as households,community_id,_status_id,0
FROM households t1 
inner join geo_view t2 on t1.district_id=t2.district_id
WHERE t1.community_id is not null and (t1.community_id=_community_id or _community_id is null)
and  t1.type_id=1 and t1.status_id=approved_status_id 
and (t1.district_id=_district_id or _district_id is null)
	and (t2.region_id=_region_id or _region_id is null)
	and (t2.state_id=_state_id or _state_id is null)
group by community_id;


 
 update public.community_validations set registration_points=
 (select count(*) from community_validation_lists where community_validation_id=lastid )
 where id=lastid;
/*********************************************************/
INSERT INTO public.community_validation_list_details(community_validation_list_id, household_id, status_id)
WITH x AS(select community_id,id as community_validation_list_id  from community_validation_lists where community_validation_id=lastid)
select x.community_validation_list_id,t1.id,_status_id
FROM households t1 
inner join geo_view t2 on t1.district_id=t2.district_id
inner join x on x.community_id=t1.community_id
WHERE t1.community_id is not null and (t1.community_id=_community_id or _community_id is null)
and t1.type_id=1 and t1.status_id=approved_status_id 
and (t1.district_id=_district_id or _district_id is null)
	and (t2.region_id=_region_id or _region_id is null)
	and (t2.state_id=_state_id or _state_id is null);

UPDATE households AS t1
SET status_id=cv_status_id
FROM community_validation_list_details t2
INNER JOIN community_validation_lists t3 on t3.id=t2.community_validation_list_id
WHERE  t3.community_validation_id=lastid and t1.id=t2.household_id;

--lastid:=(select count(*) from community_validation_lists where community_validation_id=lastid);

 RETURN (select count(*) from community_validation_lists where community_validation_id=lastid);
--	RETURN 1;
/*EXCEPTION
   WHEN OTHERS THEN
   ROLLBACK;*/
END;$$;

 /*::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/


DROP FUNCTION community_validation_approve;
CREATE or replace FUNCTION community_validation_approve(
   _user_id VARCHAR  default null, 
   _id INT default null
  )  RETURNS integer
language plpgsql as
 $$
declare _status_id integer;pending_status_id integer;approved_status_id integer;cv_status_id integer;
BEGIN
_status_id:=(select id from system_code_detail_view where parent_code='HRS' AND code='USRH');
pending_status_id:=(select id from system_code_detail_view where parent_code='CVS' AND code='Pending');
approved_status_id:=(select id from system_code_detail_view where parent_code='CVS' AND code='Approved');

UPDATE public.community_validation_list_details 
set status_id=approved_status_id
,actioned_on=CURRENT_DATE
,actioned_by_id=_user_id
where community_validation_list_id=_id and status_id=pending_status_id;
/*********************************************************/
UPDATE households AS t1
SET status_id=_status_id
FROM community_validation_list_details t2
WHERE t2.community_validation_list_id=_id and t1.id=t2.household_id;
/*********************************************************/

INSERT INTO public.usr_households(community_validation_list_id, household_id, welfare_score)
SELECT _id,t1.household_id,t2.welfare_score FROM community_validation_list_details t1
INNER JOIN households t2 on t2.id=t1.household_id
where t1.community_validation_list_id=_id and t1.status_id=approved_status_id;

 RETURN _id;
--	RETURN 1;
/*EXCEPTION
   WHEN OTHERS THEN
   ROLLBACK;*/
END;$$