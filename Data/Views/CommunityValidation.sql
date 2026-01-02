DROP VIEW cv_list_detail_view;
CREATE OR REPLACE VIEW cv_list_detail_view AS
SELECT t1.id,t1.community_validation_list_id,t2.Srn,
CONCAT(t2.first_name,' ',t2.middle_name,' ',t2.last_name,' ',t2.other_names) as applicant_name
,t3.name as community,t4.state,t4.region,t4.district,count(t5.id) as members,t2.address,t6.description as status,t1.remarks,t7.description as reason
FROM community_validation_list_details t1
INNER JOIN households t2 on t2.id=t1.household_id 
INNER JOIN communities t3 on t3.id=t2.community_id
INNER JOIN geo_view t4 on t4.district_id=t2.district_id
INNER JOIN household_members t5 on t5.household_id=t2.id
INNER JOIN system_code_details t6 on t6.id=t1.status_id
LEFT JOIN system_code_details t7 on t7.id=t1.reason_id
group by t1.id,t1.community_validation_list_id,t2.Srn,t2.first_name,t2.middle_name,t2.last_name,t2.other_names,t3.name,t4.state,t4.region,t1.remarks
,t4.district,t2.address,t6.description,t7.description
ORDER BY applicant_name
