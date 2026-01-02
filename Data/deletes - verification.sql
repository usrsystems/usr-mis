DELETE FROM verification_visit_households;

DELETE FROM verification_visits;

delete from household_characteristics where household_id in 
(select id from households t1 where t1.type_id=2);

delete from household_services where household_id in 
(select id from households t1 where t1.type_id=2);


delete from household_incomes where household_id in 
(select id from households t1 where t1.type_id=2);

delete from household_assets where household_id in 
(select id from households t1 where t1.type_id=2);

delete from household_enrolments where household_id in 
(select id from households t1 where t1.type_id=2);

delete from verification_visit_households where household_id in 
(select id from households t1 where t1.type_id=2);

delete from household_members where household_id in 
(select id from households t1 where t1.type_id=2);

delete from usr_households where household_id in 
(select id from households t1 where t1.type_id=2);

delete from households t1 where t1.type_id=2;






