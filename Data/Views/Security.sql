DROP VIEW user_group_view;
CREATE OR REPLACE VIEW user_group_view AS
SELECT t1.id, t1.name,t1.description,t0.description as access_level, 
CONCAT(t2.first_name,' ',t2.middle_name,' ',t2.last_name) as created_by,t1.created_on,
CONCAT(t3.first_name,' ',t3.middle_name,' ',t3.last_name) as modified_by,t1.modified_on,
CONCAT(t5.first_name,' ',t5.middle_name,' ',t5.last_name) as reviewed_by,
COALESCE(reviewed_on,t1.created_on) reviewed_on,
COALESCE(t4.value::int-EXTRACT(DAY FROM current_date-reviewed_on), 
		t4.value::int-EXTRACT(DAY FROM current_date-t1.created_on)
		) remaining_days
FROM "AspNetRoles" t1
INNER JOIN system_code_details t0 on t0.id=t1.access_level_id 
LEFT JOIN "AspNetUsers" t2 ON t2.id=t1.created_by_id
LEFT JOIN "AspNetUsers" t3 ON t3.id=t1.modified_by_id
LEFT JOIN "AspNetUsers" t5 ON t5.id=t1.reviewed_by_id
cross JOIN system_settings T4 where T4.key='USER.RIGTS.REVIEW.DAYS'

ORDER BY t1.name
