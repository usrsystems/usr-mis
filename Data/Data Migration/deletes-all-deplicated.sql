--Reset Sequences
/*
CREATE SEQUENCE household_months_away_id_seq
START 1
INCREMENT 1
MINVALUE 1
OWNED BY household_months_away.id;
*/

ALTER SEQUENCE household_assets_id_seq RESTART WITH 1;

ALTER SEQUENCE household_enrolment_details_id_seq RESTART WITH 1;

ALTER SEQUENCE household_enrolments_id_seq RESTART WITH 1;

ALTER SEQUENCE verification_visit_households_id_seq RESTART WITH 1;

ALTER SEQUENCE verification_visits_id_seq RESTART WITH 1;

ALTER SEQUENCE grievances_id_seq RESTART WITH 1;

ALTER SEQUENCE household_members_id_seq RESTART WITH 1;

ALTER SEQUENCE usr_households_id_seq RESTART WITH 1;

ALTER SEQUENCE household_updates_id_seq RESTART WITH 1;


ALTER SEQUENCE households_id_seq RESTART WITH 1;


--delete from wfp_households;
--delete from wfp_household_members;

--Clear Records
delete from household_characteristics;
delete from household_services;
delete from household_incomes;
delete from household_assets;
delete from household_months_away;
delete from household_enrolment_details;
delete from household_enrolments;
delete from verification_visit_households;
delete from verification_visits;
delete from grievance_actions;
delete from grievances;
UPDATE households SET applicant_id=NULL;
delete from household_members;
delete from usr_households;
delete from household_updates;
delete from feedback_update_details;
delete from feedback_updates;
delete from hws_scores ;
delete from community_validation_list_details;
delete from community_validation_lists;
delete from households; 