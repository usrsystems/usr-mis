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

ALTER SEQUENCE changes_id_seq RESTART WITH 1;

-- Community Validation
delete from usr_households;
ALTER SEQUENCE community_validation_list_details_id_seq RESTART WITH 1;
delete from community_validation_list_details;
ALTER SEQUENCE community_validation_lists_id_seq RESTART WITH 1;
delete from community_validation_lists;
ALTER SEQUENCE usr_households_id_seq RESTART WITH 1;
update households set status_id=117 where status_id=529;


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

delete from change_documents;
delete from change_notes;
delete from change_history;
delete from changes;

delete from member_agriculture_activities;

delete from household_members;
delete from usr_households;
delete from household_updates;
delete from feedback_update_details;
delete from feedback_updates;
delete from hws_scores ;
delete from household_duplicates;
delete from household_assets;
delete from households; 


update enumerators set supervisor_id= null; 
ALTER SEQUENCE enumerators_id_seq RESTART WITH 1;


delete from enumerator_devices;
delete from enumerator_test_data;
delete from devices;


delete from registration_period_centres;

update registration_centres set supervisor_id= null; 
update enumerators set registration_centre_id= null; 
delete from registration_centres;

delete from enumerators;
ALTER SEQUENCE registration_centres_id_seq RESTART WITH 1;



delete from household_synchronizations;
update registration_centres set supervisor_id= null; 
delete from registration_periods;


ALTER SEQUENCE registration_periods_id_seq RESTART WITH 1;

delete from data_request_details;
delete FROM data_requests;
delete FROM partner_documents;
delete FROM partner_users;
delete FROM partners;

delete from community_validation_list_details;
delete from community_validation_lists;
delete from community_validations;

delete FROM "AuditTrail";

--UPDATE regions SET created_by_id=(SELECT id FROM "AspNetUsers" WHERE email='admin@test.com');


delete from "AspNetUsers" WHERE email not in ('admin@test.com','usr@test.com');
