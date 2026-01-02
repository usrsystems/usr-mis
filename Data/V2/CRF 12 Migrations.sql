ALTER TABLE household_members DROP CONSTRAINT fk_household_members_system_code_details_is_pregnant_lactating;

ALTER TABLE household_members RENAME COLUMN is_pregnant_lactating_id TO is_pregnant_id;

ALTER INDEX ix_household_members_is_pregnant_lactating_id RENAME TO ix_household_members_is_pregnant_id;

ALTER TABLE household_members ADD agriculture_types text NULL;

ALTER TABLE household_members ADD is_lactating_id integer NULL;

ALTER TABLE household_members ADD other_identity_number text NULL;

ALTER TABLE household_characteristics ADD idp_camp_id integer NULL;

ALTER TABLE household_characteristics ADD is_refugee_id integer NULL;

ALTER TABLE household_characteristics ADD origin_district_id integer NULL;

ALTER TABLE household_characteristics ADD origin_state_id integer NULL;

ALTER TABLE household_characteristics ADD other_refugee_country text NULL;

ALTER TABLE household_characteristics ADD other_returnee_country text NULL;

ALTER TABLE household_characteristics ADD refugee_country_id integer NULL;

ALTER TABLE household_characteristics ADD returnee_country_id integer NULL;

ALTER TABLE household_characteristics ADD returnee_district_id integer NULL;

ALTER TABLE household_characteristics ADD returnee_from_id integer NULL;

ALTER TABLE household_characteristics ADD returnee_state_id integer NULL;

ALTER TABLE household_characteristics ADD water_source_time_id integer NULL;

CREATE INDEX ix_household_members_is_lactating_id ON household_members (is_lactating_id);

CREATE INDEX ix_household_characteristics_idp_camp_id ON household_characteristics (idp_camp_id);

CREATE INDEX ix_household_characteristics_is_refugee_id ON household_characteristics (is_refugee_id);

CREATE INDEX ix_household_characteristics_origin_district_id ON household_characteristics (origin_district_id);

CREATE INDEX ix_household_characteristics_origin_state_id ON household_characteristics (origin_state_id);

CREATE INDEX ix_household_characteristics_refugee_country_id ON household_characteristics (refugee_country_id);

CREATE INDEX ix_household_characteristics_returnee_country_id ON household_characteristics (returnee_country_id);

CREATE INDEX ix_household_characteristics_returnee_district_id ON household_characteristics (returnee_district_id);

CREATE INDEX ix_household_characteristics_returnee_from_id ON household_characteristics (returnee_from_id);

CREATE INDEX ix_household_characteristics_returnee_state_id ON household_characteristics (returnee_state_id);

CREATE INDEX ix_household_characteristics_water_source_time_id ON household_characteristics (water_source_time_id);

ALTER TABLE household_characteristics ADD CONSTRAINT fk_household_characteristics_districts_origin_district_id FOREIGN KEY (origin_district_id) REFERENCES districts (id) ON DELETE RESTRICT;

ALTER TABLE household_characteristics ADD CONSTRAINT fk_household_characteristics_districts_refugee_country_id FOREIGN KEY (refugee_country_id) REFERENCES districts (id) ON DELETE RESTRICT;

ALTER TABLE household_characteristics ADD CONSTRAINT fk_household_characteristics_districts_returnee_country_id FOREIGN KEY (returnee_country_id) REFERENCES districts (id) ON DELETE RESTRICT;

ALTER TABLE household_characteristics ADD CONSTRAINT fk_household_characteristics_districts_returnee_district_id FOREIGN KEY (returnee_district_id) REFERENCES districts (id) ON DELETE RESTRICT;

ALTER TABLE household_characteristics ADD CONSTRAINT fk_household_characteristics_states_is_refugee_id FOREIGN KEY (is_refugee_id) REFERENCES states (id) ON DELETE RESTRICT;

ALTER TABLE household_characteristics ADD CONSTRAINT fk_household_characteristics_states_origin_state_id FOREIGN KEY (origin_state_id) REFERENCES states (id) ON DELETE RESTRICT;

ALTER TABLE household_characteristics ADD CONSTRAINT fk_household_characteristics_states_returnee_from_id FOREIGN KEY (returnee_from_id) REFERENCES states (id) ON DELETE RESTRICT;

ALTER TABLE household_characteristics ADD CONSTRAINT fk_household_characteristics_states_returnee_state_id FOREIGN KEY (returnee_state_id) REFERENCES states (id) ON DELETE RESTRICT;

ALTER TABLE household_characteristics ADD CONSTRAINT fk_household_characteristics_system_code_details_idp_camp_id FOREIGN KEY (idp_camp_id) REFERENCES system_code_details (id) ON DELETE RESTRICT;

ALTER TABLE household_characteristics ADD CONSTRAINT fk_household_characteristics_system_code_details_water_source_1 FOREIGN KEY (water_source_time_id) REFERENCES system_code_details (id) ON DELETE RESTRICT;

ALTER TABLE household_members ADD CONSTRAINT fk_household_members_system_code_details_is_lactating_id FOREIGN KEY (is_lactating_id) REFERENCES system_code_details (id) ON DELETE RESTRICT;

ALTER TABLE household_members ADD CONSTRAINT fk_household_members_system_code_details_is_pregnant_id FOREIGN KEY (is_pregnant_id) REFERENCES system_code_details (id) ON DELETE RESTRICT;

INSERT INTO "__EFMigrationsHistory" (migration_id, product_version)
VALUES ('20230914122528_Mig03', '7.0.4');




CREATE TABLE crf_household_members (
    id integer GENERATED BY DEFAULT AS IDENTITY,
    member_serial_no text NULL,
    first_member_name text NULL,
    second_member_name text NULL,
    third_member_name text NULL,
    fourth_member_name text NULL,
    national_id_no text NULL,
    other_id_type text NULL,
    other_id_type_other text NULL,
    other_id_type_number text NULL,
    ho_h_mother_1st_name text NULL,
    ho_h_mother_2nd_name text NULL,
    ho_h_mother_3rd_name text NULL,
    ho_h_mother_4th_name text NULL,
    sex text NULL,
    know_exact_age text NULL,
    date_of_birth text NULL,
    age_years integer NULL,
    age_in_months_less_than_1_yr integer NULL,
    birth_month text NULL,
    relationship_to_ho_h text NULL,
    relationship_to_ho_h_other text NULL,
    mother_resides_in_hh text NULL,
    serial_number_mother integer NULL,
    father_resides_in_hh text NULL,
    serial_number_father integer NULL,
    marital_status text NULL,
    lactating text NULL,
    pregnant text NULL,
    can_read text NULL,
    can_write text NULL,
    schooling_currently text NULL,
    level_of_schooling text NULL,
    schooled_before text NULL,
    highest_education text NULL,
    malnutrition text NULL,
    treatment text NULL,
    vaccination text NULL,
    pre_natal_care text NULL,
    disability text NULL,
    chronic_illness text NULL,
    health_insurance text NULL,
    worked_last_7days text NULL,
    main_activity_last7days text NULL,
    sector_last7days text NULL,
    sector_last7days_other text NULL,
    agriculture_types text NULL,
    willing_to_work_last7_days text NULL,
    parent_key text NULL,
    roster_key text NULL,
    CONSTRAINT pk_crf_household_members PRIMARY KEY (id)
);

CREATE TABLE crf_households (
    id integer GENERATED BY DEFAULT AS IDENTITY,
    registration_date text NULL,
    consent_given text NULL,
    declaration_first_name text NULL,
    declaration_second_name text NULL,
    declaration_third_name text NULL,
    declaration_fourth_name text NULL,
    unique_id_type text NULL,
    unique_id_type_other text NULL,
    unique_id_no text NULL,
    state text NULL,
    district text NULL,
    village text NULL,
    first_name text NULL,
    second_name text NULL,
    third_name text NULL,
    fourth_name text NULL,
    is_household_member text NULL,
    relationship_of_applicant text NULL,
    is_hh_head text NULL,
    main_phone_no text NULL,
    main_phone_no_owner text NULL,
    has_alternative_phone_no text NULL,
    alternative_phone_no text NULL,
    onwer_alternative_phone_no text NULL,
    address text NULL,
    gps_location_latitude double precision NOT NULL,
    gps_location_longitude double precision NOT NULL,
    gps_location_altitude text NULL,
    no_of_members_in_hh integer NOT NULL,
    is_a_resident text NULL,
    resident_period text NULL,
    hh_an_idp_household text NULL,
    state_idp text NULL,
    district_idp text NULL,
    hh_in_idp_camp text NULL,
    idp_camp text NULL,
    hh_in_host_community text NULL,
    hh_returnee text NULL,
    returnee_from text NULL,
    returnee_state text NULL,
    returnee_district text NULL,
    returnee_country text NULL,
    returnee_country_other text NULL,
    refugee_status text NULL,
    refugees_country text NULL,
    refugees_country_other text NULL,
    members_move text NULL,
    movement_months text NULL,
    housing_housetype text NULL,
    housing_housetype_other text NULL,
    housing_living_arrangement text NULL,
    housing_living_arrangement_other text NULL,
    housing_drinking_water_source text NULL,
    housing_drinking_water_source_other text NULL,
    housing_time_to_water_source text NULL,
    housing_lighting_source text NULL,
    housing_lighting_source_other text NULL,
    housing_energy_cooking text NULL,
    housing_energy_cooking_other text NULL,
    housing_toilet_present text NULL,
    housing_toilet_type text NULL,
    housing_toilet_type_other text NULL,
    housing_toilet_shared_with_other_hhs text NULL,
    housing_hh_sharing_toilet integer NULL,
    housing_rooms integer NULL,
    housing_roof_material text NULL,
    housing_roof_material_other text NULL,
    housing_floor_material text NULL,
    housing_floor_material_other text NULL,
    livelihood_income_sources text NULL,
    livelihood_income_sources_other text NULL,
    livelihood_main_income_source text NULL,
    livelihood_months_hh_head_away integer NULL,
    livelihood_engage_fishing text NULL,
    access_to_agric_land text NULL,
    area_agric_land integer NULL,
    unit_of_land_measure text NULL,
    land_tenure text NULL,
    land_tenure_other text NULL,
    hh_members_own_non_agric_land text NULL,
    hh_own_real_estate text NULL,
    raise_livestock text NULL,
    cattle integer NULL,
    goats_sheep integer NULL,
    chikcen integer NULL,
    horses integer NULL,
    camels integer NULL,
    donkeys integer NULL,
    air_conditioner integer NULL,
    refrigerator integer NULL,
    washing_machine integer NULL,
    charcoal_stove integer NULL,
    electric_stove integer NULL,
    gas_stove integer NULL,
    television integer NULL,
    computer_equipment integer NULL,
    satellite_dish integer NULL,
    generator integer NULL,
    solar_panel integer NULL,
    car integer NULL,
    motorcycle integer NULL,
    truck integer NULL,
    mini_bus integer NULL,
    tractor integer NULL,
    boat_motorized integer NULL,
    boat_non_monitorized integer NULL,
    access_to_services_primary_school_non_quranic text NULL,
    access_to_services_primary_school_quranic text NULL,
    access_to_services_time_to_reach_health_facility text NULL,
    access_to_services_distance_health_facility text NULL,
    access_to_services_freq_mobile_clinic_visits text NULL,
    parent_key text NULL,
    CONSTRAINT pk_crf_households PRIMARY KEY (id)
);

INSERT INTO "__EFMigrationsHistory" (migration_id, product_version)
VALUES ('20230914143753_Mig04', '7.0.4');



ALTER TABLE crf_households ALTER COLUMN washing_machine TYPE text;

ALTER TABLE crf_households ALTER COLUMN truck TYPE text;

ALTER TABLE crf_households ALTER COLUMN tractor TYPE text;

ALTER TABLE crf_households ALTER COLUMN television TYPE text;

ALTER TABLE crf_households ALTER COLUMN solar_panel TYPE text;

ALTER TABLE crf_households ALTER COLUMN satellite_dish TYPE text;

ALTER TABLE crf_households ALTER COLUMN refrigerator TYPE text;

ALTER TABLE crf_households ALTER COLUMN motorcycle TYPE text;

ALTER TABLE crf_households ALTER COLUMN mini_bus TYPE text;

ALTER TABLE crf_households ALTER COLUMN livelihood_months_hh_head_away TYPE text;

ALTER TABLE crf_households ALTER COLUMN housing_rooms TYPE text;

ALTER TABLE crf_households ALTER COLUMN housing_hh_sharing_toilet TYPE text;

ALTER TABLE crf_households ALTER COLUMN horses TYPE text;

ALTER TABLE crf_households ALTER COLUMN goats_sheep TYPE text;

ALTER TABLE crf_households ALTER COLUMN generator TYPE text;

ALTER TABLE crf_households ALTER COLUMN gas_stove TYPE text;

ALTER TABLE crf_households ALTER COLUMN electric_stove TYPE text;

ALTER TABLE crf_households ALTER COLUMN donkeys TYPE text;

ALTER TABLE crf_households ALTER COLUMN computer_equipment TYPE text;

ALTER TABLE crf_households ALTER COLUMN chikcen TYPE text;

ALTER TABLE crf_households ALTER COLUMN charcoal_stove TYPE text;

ALTER TABLE crf_households ALTER COLUMN cattle TYPE text;

ALTER TABLE crf_households ALTER COLUMN car TYPE text;

ALTER TABLE crf_households ALTER COLUMN camels TYPE text;

ALTER TABLE crf_households ALTER COLUMN boat_non_monitorized TYPE text;

ALTER TABLE crf_households ALTER COLUMN boat_motorized TYPE text;

ALTER TABLE crf_households ALTER COLUMN area_agric_land TYPE text;

ALTER TABLE crf_households ALTER COLUMN air_conditioner TYPE text;

ALTER TABLE crf_household_members ALTER COLUMN serial_number_mother TYPE text;

ALTER TABLE crf_household_members ALTER COLUMN serial_number_father TYPE text;

ALTER TABLE crf_household_members ALTER COLUMN age_years TYPE text;

ALTER TABLE crf_household_members ALTER COLUMN age_in_months_less_than_1_yr TYPE text;


ALTER TABLE household_characteristics ALTER COLUMN is_living_in_idp_camp_id DROP NOT NULL;

ALTER TABLE household_characteristics ALTER COLUMN is_idp_household_id DROP NOT NULL;

ALTER TABLE household_characteristics ALTER COLUMN is_household_returnee_id DROP NOT NULL;

alter table crf_households add serial_no_in_individuals_sheet text;


INSERT INTO "__EFMigrationsHistory" (migration_id, product_version)
VALUES ('20230914171255_Mig05', '7.0.4');
