

--DROP FUNCTION usr_household_details;
create or replace function usr_household_details(
     _type_id INT default 1,
	 _state_id INT default null,
	 _region_id INT default null,
	 _district_id INT default null,
	 _centre_id INT default null,
 	 _status_id INT default null,
 	_designation_id INT default null,
	_order_by TEXT default 'ASC'
)  RETURNS TABLE (
	 srn TEXT
     ,identity_number TEXT
	 ,identity_type TEXT
	,applicant_name TEXT
	,is_applicant_head TEXT
	,phone_number varchar
	,address TEXT
     ,district TEXT
	  ,region TEXT
	  ,state TEXT
	,registration_point TEXT
	,registration_plan TEXT
	 ,survey_date TEXT
 	 ,welfare_score NUMERIC
 	,designation TEXT
 	 ,Status TEXT
) 
as $$
    begin
	
	 IF _order_by='Asc' THEN
	
		RETURN QUERY 
		SELECT t1.srn
		,t1.identity_number
		,t3.description as identity_type
		,CONCAT (t1.first_name,' ',t1.last_name,t1.other_names) as applicant_name
		,t4.description as is_applicant_head
		,t1.phone_number
		,t1.address	
		,t2.district,t2.region,t2.state 
		,t6.name as registration_point
		,t7.name as registration_plan
		,to_char(t1.survey_date,'YYYY/MM/DD')
		,round(t8.welfare_score,4) as welfare_score
		,t10.description as designation
		,t5.description as Status
		FROM households t1
		INNER JOIN geo_view t2 ON t2.district_id=t1.district_id
		LEFT JOIN system_code_details t3 ON t3.id=t1.identity_type_id
		INNER JOIN system_code_details t4 ON t4.id=t1.is_applicant_head_id 
		INNER JOIN system_code_details t5 ON t5.id=t1.status_id 
		INNER JOIN registration_centres t6 ON t6.id=t1.registration_centre_id 
		INNER JOIN registration_periods t7 ON t7.id=t1.registration_period_id 
		 INNER JOIN usr_households t8 ON t8.household_id=t1.id
		INNER JOIN communities t9 ON t9.id = t1.community_id
		INNER JOIN system_code_details t10 ON t10.id=t9.designation_id 
		WHERE t1.type_id=_type_id
		and (t2.state_id=_state_id or _state_id is null)
		and (t2.district_id=_district_id or _district_id is null)
		and (t2.region_id=_region_id or _region_id is null)
		and (t1.registration_centre_id=_centre_id or _centre_id is null)
		and (t2.region_id=_region_id or _region_id is null)
		and (t1.status_id=_status_id or _status_id is null)
		and (t9.designation_id=_designation_id or _designation_id is null)

		ORDER by t8.welfare_score ASC;
 	
 	ELSE
		
 		RETURN QUERY 
		 SELECT t1.srn
			,t1.identity_number
			,t3.description as identity_type
			,CONCAT (t1.first_name,' ',t1.last_name,t1.other_names) as applicant_name
			,t4.description as is_applicant_head
			,t1.phone_number
			,t1.address	
			,t2.district,t2.region,t2.state 
			,t6.name as registration_point
			,t7.name as registration_plan
			,to_char(t1.survey_date,'YYYY/MM/DD')
			,round(t8.welfare_score,4) as welfare_score
			,t10.description as designation
			,t5.description as Status
			FROM households t1
			INNER JOIN geo_view t2 ON t2.district_id=t1.district_id
			LEFT JOIN system_code_details t3 ON t3.id=t1.identity_type_id
			INNER JOIN system_code_details t4 ON t4.id=t1.is_applicant_head_id 
			INNER JOIN system_code_details t5 ON t5.id=t1.status_id 
			INNER JOIN registration_centres t6 ON t6.id=t1.registration_centre_id 
			INNER JOIN registration_periods t7 ON t7.id=t1.registration_period_id 
			INNER JOIN usr_households t8 ON t8.household_id=t1.id
			INNER JOIN communities t9 ON t9.id = t1.community_id
			INNER JOIN system_code_details t10 ON t10.id=t9.designation_id 
			WHERE t1.type_id=_type_id
			and (t2.state_id=_state_id or _state_id is null)
			and (t2.district_id=_district_id or _district_id is null)
			and (t2.region_id=_region_id or _region_id is null)
			and (t1.registration_centre_id=_centre_id or _centre_id is null)
			and (t2.region_id=_region_id or _region_id is null)
			and (t1.status_id=_status_id or _status_id is null)
			and (t9.designation_id=_designation_id or _designation_id is null)
			ORDER by t8.welfare_score DESC;
		
 		END IF;
end;
$$ language plpgsql;


/*:::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::*/


create or replace function usr_household_summary(
     _type_id INT default 1,
	 _state_id INT default null,
	 _region_id INT default null,
	 _district_id INT default null,
	 _centre_id INT default null,
 	 _status_id INT default null,
 	_designation_id INT default null,
	_order_by TEXT default 'ASC'
)  RETURNS TABLE (count BIGINT,district TEXT,region TEXT,state TEXT) 
as $$
    begin RETURN QUERY 
		SELECT COUNT(*) as Count,t2.district,t2.region,t2.state
		FROM households t1
		INNER JOIN geo_view t2 ON t2.district_id=t1.district_id
		LEFT JOIN system_code_details t3 ON t3.id=t1.identity_type_id
		INNER JOIN system_code_details t4 ON t4.id=t1.is_applicant_head_id 
		INNER JOIN system_code_details t5 ON t5.id=t1.status_id 
		INNER JOIN registration_centres t6 ON t6.id=t1.registration_centre_id 
		INNER JOIN registration_periods t7 ON t7.id=t1.registration_period_id 
		 INNER JOIN usr_households t8 ON t8.household_id=t1.id
		INNER JOIN communities t9 ON t9.id = t1.community_id
		INNER JOIN system_code_details t10 ON t10.id=t9.designation_id 
		WHERE t1.type_id=_type_id
		and (t2.state_id=_state_id or _state_id is null)
		and (t2.district_id=_district_id or _district_id is null)
		and (t2.region_id=_region_id or _region_id is null)
		and (t1.registration_centre_id=_centre_id or _centre_id is null)
		and (t2.region_id=_region_id or _region_id is null)
		and (t1.status_id=_status_id or _status_id is null)
		and (t9.designation_id=_designation_id or _designation_id is null)

		GROUP BY t2.district,t2.region,t2.state;
		
end;
$$ language plpgsql;		