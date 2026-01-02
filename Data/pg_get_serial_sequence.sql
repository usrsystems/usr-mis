SELECT pg_catalog.setval(pg_get_serial_sequence('"AuditTrail"', 'id'), MAX(id)) FROM "AuditTrail";

SELECT pg_catalog.setval(pg_get_serial_sequence('households', 'id'), MAX(id)) FROM households;

ALTER SEQUENCE households_id_seq RESTART WITH 20;
