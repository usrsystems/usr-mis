DO $$
declare _id integer;
BEGIN
_id:=513;
delete from household_characteristics where household_id in 
(select id from households t1 where t1.id=_id);

delete from household_services where household_id in 
(select id from households t1 where t1.id=_id);


delete from household_incomes where household_id in 
(select id from households t1 where t1.id=_id);

delete from household_assets where household_id in 
(select id from households t1 where t1.id=_id);

delete from household_enrolments where household_id in 
(select id from households t1 where t1.id=_id);

delete from verification_visit_households where household_id in 
(select id from households t1 where t1.id=_id);

delete from household_members where household_id in 
(select id from households t1 where t1.id=_id);
delete from usr_households t1 where t1.household_id=_id;
delete from households t1 where t1.id=_id;

END $$;





