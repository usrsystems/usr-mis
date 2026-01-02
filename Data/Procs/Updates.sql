drop function anonymize_data;
create or replace FUNCTION anonymize_data(
   _user_id VARCHAR  default null, 
   _id INT default null
 )  RETURNS integer
language plpgsql as
 $$
 declare _status_id integer;
BEGIN
_status_id:=(select id from system_code_detail_view where parent_code='HRS' AND code='CW');

update households set phone_number=
(
    SELECT CONCAT('1000',string_agg(chr(floor(random() * 10 + 48)::integer), ''))
    FROM generate_series(1, 6)
)
where id=_id and phone_number is not null;

update households set other_phone_number=
(
    SELECT CONCAT('1000',string_agg(chr(floor(random() * 10 + 48)::integer), ''))
    FROM generate_series(1, 6)
)
where id=_id and other_phone_number is not null;

update households set address=
(
   SELECT string_agg(chr(floor(random() * 26 + 65)::integer), '') FROM generate_series(1, 10)
)
where id=_id and address is not null;

update household_members set first_name=(SELECT string_agg(chr(floor(random() * 26 + 65)::integer), '') FROM generate_series(1, 10))
,middle_name=(SELECT string_agg(chr(floor(random() * 26 + 65)::integer), '') FROM generate_series(1, 10))
,last_name=(SELECT string_agg(chr(floor(random() * 26 + 65)::integer), '') FROM generate_series(1, 10))
,other_names=(SELECT string_agg(chr(floor(random() * 26 + 65)::integer), '') FROM generate_series(1, 10))
where household_id=_id;


update household_members set identity_number=(SELECT string_agg(chr(floor(random() * 26 + 65)::integer), '') FROM generate_series(1, 10))
where household_id=_id and identity_number is not null;

UPDATE households AS h
SET first_name=t1.first_name,
middle_name=t1.middle_name,
last_name=t1.last_name,
other_names=t1.other_names,
identity_type_id=t1.identity_type_id,
identity_number=t1.identity_number
,status_id=_status_id
FROM household_members t1 
WHERE h.applicant_id=t1.id and h.id=_id;


RETURN 1;
/*EXCEPTION
   WHEN OTHERS THEN
   ROLLBACK;*/
END;$$
