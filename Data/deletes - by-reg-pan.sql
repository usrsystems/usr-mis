
delete from household_characteristics where household_id in 
(select id from households t1 where t1.registration_centre_id in( select id from registration_centres WHERE NAME NOT IN ('Reg Centre 21','RG_ENHANCED_TESTING_SKA_HOTEL','USR_Walkthrough_TEAMS','Taleex','RG_Internal_Point_IV')));

delete from household_services where household_id in 
(select id from households t1 where t1.registration_centre_id in( select id from registration_centres WHERE NAME NOT IN ('Reg Centre 21','RG_ENHANCED_TESTING_SKA_HOTEL','USR_Walkthrough_TEAMS','Taleex','RG_Internal_Point_IV')));

delete from household_enrolment_details where  household_enrolment_id in (
select id from household_enrolments where household_id in 
(select id from households t1 where t1.registration_centre_id in( select id from registration_centres WHERE NAME NOT IN ('Reg Centre 21','RG_ENHANCED_TESTING_SKA_HOTEL','USR_Walkthrough_TEAMS','Taleex','RG_Internal_Point_IV')))
);
 
 
delete from household_enrolments where household_id in 
(select id from households t1 where t1.registration_centre_id in( select id from registration_centres WHERE NAME NOT IN ('Reg Centre 21','RG_ENHANCED_TESTING_SKA_HOTEL','USR_Walkthrough_TEAMS','Taleex','RG_Internal_Point_IV')));


delete from household_incomes where household_id in 
(select id from households t1 where t1.registration_centre_id in( select id from registration_centres WHERE NAME NOT IN ('Reg Centre 21','RG_ENHANCED_TESTING_SKA_HOTEL','USR_Walkthrough_TEAMS','Taleex','RG_Internal_Point_IV')));

delete from household_assets where household_id in 
(select id from households t1 where t1.registration_centre_id in( select id from registration_centres WHERE NAME NOT IN ('Reg Centre 21','RG_ENHANCED_TESTING_SKA_HOTEL','USR_Walkthrough_TEAMS','Taleex','RG_Internal_Point_IV')));

delete from household_enrolments where household_id in 
(select id from households t1 where t1.registration_centre_id in( select id from registration_centres WHERE NAME NOT IN ('Reg Centre 21','RG_ENHANCED_TESTING_SKA_HOTEL','USR_Walkthrough_TEAMS','Taleex','RG_Internal_Point_IV')));

delete from verification_visit_households where household_id in 
(select id from households t1 where t1.registration_centre_id in( select id from registration_centres WHERE NAME NOT IN ('Reg Centre 21','RG_ENHANCED_TESTING_SKA_HOTEL','USR_Walkthrough_TEAMS','Taleex','RG_Internal_Point_IV')));

delete from household_members where household_id in 
(select id from households t1 where t1.registration_centre_id in( select id from registration_centres WHERE NAME NOT IN ('Reg Centre 21','RG_ENHANCED_TESTING_SKA_HOTEL','USR_Walkthrough_TEAMS','Taleex','RG_Internal_Point_IV')));

delete from usr_households t1 where t1.household_id in (
select id from households t1 where t1.registration_centre_id in( select id from registration_centres WHERE NAME NOT IN ('Reg Centre 21','RG_ENHANCED_TESTING_SKA_HOTEL','USR_Walkthrough_TEAMS','Taleex','RG_Internal_Point_IV'))
);

delete from households t1 where t1.registration_centre_id in( select id from registration_centres WHERE NAME NOT IN ('Reg Centre 21','RG_ENHANCED_TESTING_SKA_HOTEL','USR_Walkthrough_TEAMS','Taleex','RG_Internal_Point_IV'));












