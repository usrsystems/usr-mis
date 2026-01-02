START TRANSACTION;

ALTER TABLE wfp_households ADD serial_no_in_individuals_sheet text NULL;

ALTER TABLE wfp_households ADD programme_type text NULL;

ALTER TABLE wfp_households ADD registration_date text NULL;


INSERT INTO "__EFMigrationsHistory" (migration_id, product_version)
VALUES ('20230522134606_WfpData105', '7.0.4');

COMMIT;