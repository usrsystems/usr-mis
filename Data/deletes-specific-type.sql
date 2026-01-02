delete from household_characteristics where household_id in 
(select id from households t1 where t1.type_id=3);

delete from household_services where household_id in 
(select id from households t1 where t1.type_id=3);


delete from household_incomes where household_id in 
(select id from households t1 where t1.type_id=3);

delete from household_assets where household_id in 
(select id from households t1 where t1.type_id=3);

delete from household_enrolments where household_id in 
(select id from households t1 where t1.type_id=3);

delete from verification_visit_households where household_id in 
(select id from households t1 where t1.type_id=3);

delete from household_members where household_id in 
(select id from households t1 where t1.type_id=3);

delete from households t1 where t1.type_id=3

/*grievances*/
/*
delete from grievance_actions
delete from grievances

/*

/*Without Members*/
/*
delete from household_characteristics where household_id in 
(select id from households t1 where t1.type_id=1 and t1.Id not in (select household_id from household_members));

delete from household_services where household_id in 
(select id from households t1 where t1.type_id=1 and t1.Id not in (select household_id from household_members));


delete from household_incomes where household_id in 
(select id from households t1 where t1.type_id=1 and t1.Id not in (select household_id from household_members));

delete from household_assets where household_id in 
(select id from households t1 where t1.type_id=1 and t1.Id not in (select household_id from household_members));

delete from household_enrolments where household_id in 
(select id from households t1 where t1.type_id=1 and t1.Id not in (select household_id from household_members));

delete from verification_visit_households where household_id in 
(select id from households t1 where t1.type_id=1 and t1.Id not in (select household_id from household_members));

delete from households t1 where t1.type_id=1 and t1.Id not in (select household_id from household_members)

*/





