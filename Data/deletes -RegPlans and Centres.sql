
delete from enumerator_devices where enumerator_id in(
select id from enumerators WHERE registration_centre_id IN ( select id from registration_centres WHERE NAME NOT IN ('Reg Centre 21','RG_ENHANCED_TESTING_SKA_HOTEL','USR_Walkthrough_TEAMS','Taleex','RG_Internal_Point_IV')));

UPDATE registration_centres SET supervisor_id=null where supervisor_id in(
select id from enumerators WHERE registration_centre_id IN ( select id from registration_centres WHERE NAME NOT IN ('Reg Centre 21','RG_ENHANCED_TESTING_SKA_HOTEL','USR_Walkthrough_TEAMS','Taleex','RG_Internal_Point_IV')));



delete from enumerator_test_data where enumerator_id in(
select id from enumerators WHERE registration_centre_id IN ( select id from registration_centres WHERE NAME NOT IN ('Reg Centre 21','RG_ENHANCED_TESTING_SKA_HOTEL','USR_Walkthrough_TEAMS','Taleex','RG_Internal_Point_IV')));


delete from enumerators WHERE registration_centre_id IN ( select id from registration_centres WHERE NAME NOT IN ('Reg Centre 21','RG_ENHANCED_TESTING_SKA_HOTEL','USR_Walkthrough_TEAMS','Taleex','RG_Internal_Point_IV'));



delete from registration_period_centres WHERE centre_id IN ( select id from registration_centres WHERE NAME NOT IN ('Reg Centre 21','RG_ENHANCED_TESTING_SKA_HOTEL','USR_Walkthrough_TEAMS','Taleex','RG_Internal_Point_IV'));



DELETE FROM registration_centres WHERE NAME NOT IN (
'Reg Centre 21','RG_ENHANCED_TESTING_SKA_HOTEL','USR_Walkthrough_TEAMS','Taleex','RG_Internal_Point_IV')


--SELECT * FROM household_updates WHERE registration_centre_id=11

delete from household_synchronizations WHERE registration_period_id IN (
select id FROM registration_periods WHERE NAME NOT IN (
'QA Reg Plan','Test 101 Reg Plan','RG_TEST_PLAN1','USR_Walkthrough_Test1','Baxnaano_Taleex','RG_Walkthrough_Internal_IV')

)

DELETE FROM registration_periods WHERE NAME NOT IN (
'QA Reg Plan','Test 101 Reg Plan','RG_TEST_PLAN1','USR_Walkthrough_Test1','Baxnaano_Taleex','RG_Walkthrough_Internal_IV')
