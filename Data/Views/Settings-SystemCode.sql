CREATE OR REPLACE VIEW geo_view AS
SELECT t1.name AS STATE
,t2.name AS region
,t3.name AS district
,t3.id AS district_id,t1.Id AS state_id,t2.id AS region_id
,t1.code as state_code
,t2.code AS region_code
,t3.code AS district_code
FROM states t1
INNER JOIN regions t2 ON t2.state_id=t1.id
INNER JOIN districts t3 ON t3.region_id=t2.id;



CREATE OR REPLACE VIEW registration_period_centres_view AS
SELECT t1.code,t1.name,t2.id AS period_id
   ,CONCAT(t3.first_name,' ',middle_name,' ',t3.last_name) AS supervisor
   ,g.state,g.region,g.district
	,t1.id AS centre_id,g.state_id,g.region_id,g.district_id
FROM registration_centres t1
INNER JOIN geo_view g ON g.district_id=t1.district_id
LEFT JOIN registration_period_centres t2 ON t2.centre_id=t1.id
LEFT JOIN  enumerators  t3 ON t3.id=t1.supervisor_id
WHERE t1.is_active=true


DROP VIEW system_code_detail_view;
CREATE OR REPLACE VIEW system_code_detail_view AS
SELECT t1.id, t1.code,t1.description,t2.code AS parent_code
FROM system_code_details t1
INNER JOIN system_codes t2 ON t2.id=t1.system_code_id
ORDER BY t1.order_no


CREATE OR REPLACE VIEW geo_view_community AS
SELECT t1.name AS STATE
,t2.name AS region
,t3.name AS district
,t3.id AS district_id,t1.Id AS state_id,t2.id AS region_id
,t1.code as state_code
,t2.code AS region_code
,t3.code AS district_code
,t4.name as community
,t4.id as community_id
FROM states t1
INNER JOIN regions t2 ON t2.state_id=t1.id
INNER JOIN districts t3 ON t3.region_id=t2.id
INNER JOIN communities t4 on t4.district_id=t3.id;
