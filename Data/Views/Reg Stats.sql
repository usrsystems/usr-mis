--DROP VIEW public.enumerator_stats_view;

CREATE OR REPLACE VIEW public.enumerator_stats_view
 AS
 SELECT count(*) AS count,
    t1.username,
    (((t1.first_name || ' '::text) || t1.middle_name) || ' '::text) || COALESCE(t1.last_name,'') AS name,
    to_date(to_char(t2.created_on::date::timestamp with time zone, 'yyyy/mm/dd'::text), 'yyyy/mm/dd'::text) AS date,
    SUM(t2.failed_count) AS failed
	, COALESCE(SUM(t2.registration_time_span),'00:03:00') AS time_span
    --EXTRACT(DAY FROM MAX(t2.created_on)-MIN(t2.created_on)) as Days
	,t2.district_id
	,t2.registration_centre_id
	,t2.registration_period_id
    ,t5.supervisor_id
	FROM enumerators t1
     JOIN households t2 ON t2.enumerator_id = t1.id
	  JOIN registration_periods t4 ON t4.id = t2.registration_period_id
     JOIN registration_centres t5 ON t5.id = t2.registration_centre_id
     JOIN enumerators t3 ON t3.id = t5.supervisor_id
     JOIN registration_period_centres t6 ON t6.centre_id = t2.registration_centre_id AND t6.period_id = t2.registration_period_id
	 WHERE t2.type_id=1
  GROUP BY t1.id 
  ,(to_date(to_char(t2.created_on::date::timestamp with time zone, 'yyyy/mm/dd'::text), 'yyyy/mm/dd'::text))
  ,t2.district_id,t2.registration_centre_id,t2.registration_period_id,t5.supervisor_id;

--DROP VIEW public.state_stats_view;

CREATE OR REPLACE VIEW public.state_stats_view
 AS
 SELECT count(*) AS registered,
    t3.id_number AS id_no,
    (((t3.first_name || ' '::text) || t3.middle_name) || ' '::text) || COALESCE(t3.last_name,'') AS name,
    to_date(to_char(t2.created_on::date::timestamp with time zone, 'yyyy/mm/dd'::text), 'yyyy/mm/dd'::text) AS date,
     SUM(t2.failed_count) AS failed,
    t6.target AS estimated, 
    t5.name AS centre,
	t1.username
	,t2.district_id
	,t2.registration_centre_id
	,t2.registration_period_id
   FROM enumerators t1
     JOIN households t2 ON t2.enumerator_id = t1.id
     JOIN registration_periods t4 ON t4.id = t2.registration_period_id
     JOIN registration_centres t5 ON t5.id = t2.registration_centre_id
     JOIN enumerators t3 ON t3.id = t5.supervisor_id
     JOIN registration_period_centres t6 ON t6.centre_id = t2.registration_centre_id AND t6.period_id = t2.registration_period_id
 WHERE t2.type_id=1
 GROUP BY t3.id_number, (to_date(to_char(t2.created_on::date::timestamp with time zone, 'yyyy/mm/dd'::text), 'yyyy/mm/dd'::text)), t3.first_name, t3.middle_name, t3.last_name, t6.target, t5.name,t1.username ,t2.district_id,t2.registration_centre_id,t2.registration_period_id;



--DROP VIEW public.national_stats_view;

CREATE OR REPLACE VIEW public.national_stats_view
 AS
 SELECT count(*) AS registered,
    to_date(to_char(t2.created_on::date::timestamp with time zone, 'yyyy/mm/dd'::text), 'yyyy/mm/dd'::text) AS date,
   SUM(t2.failed_count) AS failed,
    sum(t6.target) AS estimated,
    t7.state AS name
   FROM enumerators t1
     JOIN households t2 ON t2.enumerator_id = t1.id
     JOIN registration_periods t4 ON t4.id = t2.registration_period_id
     JOIN registration_centres t5 ON t5.id = t2.registration_centre_id
     JOIN enumerators t3 ON t3.id = t5.supervisor_id
     JOIN registration_period_centres t6 ON t6.centre_id = t2.registration_centre_id AND t6.period_id = t2.registration_period_id
     JOIN geo_view t7 ON t7.district_id = t5.district_id
	 WHERE t2.type_id=1
  GROUP BY (to_date(to_char(t2.created_on::date::timestamp with time zone, 'yyyy/mm/dd'::text), 'yyyy/mm/dd'::text)), t7.state;


