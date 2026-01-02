-- FUNCTION: public.welfare_score_run(integer, integer)

DROP FUNCTION IF EXISTS public.welfare_score_run_test;

CREATE FUNCTION public.welfare_score_run_test(
	household integer,
	category integer)
    RETURNS TABLE(score_id bigint,householdid integer, household_id_size_constant integer,score numeric,record_timestamp timestamp) 
    LANGUAGE 'plpgsql'
    COST 100
    VOLATILE PARALLEL UNSAFE
    ROWS 1000

AS $BODY$
DECLARE model_id integer;
DECLARE household_size_constant integer :=1;
DECLARE household_size integer;
DECLARE household_size_weight numeric;

DECLARE squared_household_constant integer :=2;
DECLARE squared_household_size_weight numeric;

DECLARE dependency_ratio_constant integer :=3;
DECLARE dependency_ratio_computed numeric;
DECLARE dependency_ratio_weight numeric;

DECLARE members_15plusyears_constant integer :=4;
DECLARE members_15plusyears integer;
DECLARE members_15plusyears_weight numeric;

DECLARE members_readers_constant integer :=5;
DECLARE members_readers numeric;
DECLARE members_readers_weight numeric;

DECLARE member_educator_constant integer :=6;
DECLARE member_educator integer;
DECLARE member_educator_weight numeric;

DECLARE is_non_idp_household_constant integer :=7;
DECLARE is_non_idp_household integer;
DECLARE is_non_idp_household_weight numeric;

DECLARE resident_host_community_constant integer :=8;
DECLARE resident_host_community integer;
DECLARE resident_host_community_weight numeric;

DECLARE members_workedLastWeek_constant integer :=9;
DECLARE members_workedLastWeek integer;
DECLARE members_workedLastWeek_weight numeric;

DECLARE members_worked_construction_constant integer :=10;
DECLARE members_worked_construction integer;
DECLARE members_worked_construction_weight numeric;

DECLARE members_worked_transportation_constant integer :=11;
DECLARE members_worked_transportation integer;
DECLARE members_worked_transportation_weight numeric;

DECLARE members_worked_professional_constant integer :=12;
DECLARE members_worked_professional integer;
DECLARE members_worked_professional_weight numeric;

DECLARE members_worked_health_constant integer :=13;
DECLARE members_worked_health integer;
DECLARE members_worked_health_weight numeric;

DECLARE household_head_widow_constant integer :=14;
DECLARE household_head_widow integer;
DECLARE household_head_widow_weight numeric;

DECLARE household_head_65plus_constant integer :=15;
DECLARE household_head_65plus integer;
DECLARE household_head_65plus_weight numeric;

DECLARE household_head_pastoral_constant integer :=16;
DECLARE household_head_pastoral integer;
DECLARE household_head_pastoral_weight numeric;

DECLARE household_fishes_constant integer :=17;
DECLARE household_fishes integer;
DECLARE household_fishes_weight numeric;

DECLARE household_head_age_constant integer :=18;
DECLARE household_head_age integer;
DECLARE household_head_age_weight numeric;

DECLARE household_head_squared_age_constant integer :=19;
DECLARE household_head_squared_age integer;
DECLARE household_head_squared_age_weight numeric;

DECLARE member_own_nonfarm_count_constant integer :=20;
DECLARE member_own_nonfarm_count integer;
DECLARE member_own_nonfarm_count_weight numeric;

DECLARE member_works_household_owned_nonfarm_count_constant integer :=21;
DECLARE member_works_household_owned_nonfarm_count integer;
DECLARE member_works_household_owned_nonfarm_count_weight numeric;

DECLARE household_members_educated_aged15plus_constant integer :=22;
DECLARE household_members_educated_aged15plus integer;
DECLARE household_members_educated_aged15plus_weight numeric;

DECLARE household_head_works_agriculture_constant integer :=23;
DECLARE household_head_works_agriculture integer;
DECLARE household_head_works_agriculture_weight numeric;

DECLARE household_head_works_nonfarm_count_constant integer :=24;
DECLARE household_head_works_nonfarm_count integer;
DECLARE household_head_works_nonfarm_count_weight numeric;

DECLARE household_conditioner_count_constant integer :=25;
DECLARE household_conditioner_count integer;
DECLARE household_conditioner_count_weight numeric;

DECLARE household_washer_count_constant integer :=26;
DECLARE household_washer_count integer;
DECLARE household_washer_count_weight numeric;

DECLARE household_charcoal_count_constant integer :=27;
DECLARE household_charcoal_count integer;
DECLARE household_charcoal_count_weight numeric;

DECLARE household_electric_count_constant integer :=28;
DECLARE household_electric_count integer;
DECLARE household_electric_count_weight numeric;

DECLARE household_gas_count_constant integer :=29;
DECLARE household_gas_count integer;
DECLARE household_gas_count_weight numeric;

DECLARE household_tv_count_constant integer :=30;
DECLARE household_tv_count integer;
DECLARE household_tv_count_weight numeric;

DECLARE household_computer_count_constant integer :=31;
DECLARE household_computer_count integer;
DECLARE household_computer_count_weight numeric;

DECLARE household_satellitedish_count_constant integer :=32;
DECLARE household_satellitedish_count integer;
DECLARE household_satellitedish_count_weight numeric;

DECLARE household_generator_count_constant integer :=33;
DECLARE household_generator_count integer;
DECLARE household_generator_count_weight numeric;

DECLARE household_car_count_constant integer :=34;
DECLARE household_car_count integer;
DECLARE household_car_count_weight numeric;

DECLARE household_fishingboat_count_constant integer :=35;
DECLARE household_fishingboat_count integer;
DECLARE household_fishingboat_count_weight numeric;

DECLARE household_durablesA_count_constant integer :=36;
DECLARE household_durablesA_count integer;
DECLARE household_durablesA_count_weight numeric;

DECLARE household_vehicle_count_constant integer :=37;
DECLARE household_vehicle_count integer;
DECLARE household_vehicle_count_weight numeric;

DECLARE household_owns_major_durable_constant integer :=38;
DECLARE household_owns_major_durable integer;
DECLARE household_owns_major_durable_weight numeric;

DECLARE household_major_durable_count_constant integer :=39;
DECLARE household_major_durable_count integer;
DECLARE household_major_durable_count_weight numeric;

DECLARE household_own_livestock_constant integer :=40;
DECLARE household_own_livestock integer;
DECLARE household_own_livestock_weight numeric;

DECLARE household_sheep_goat_count_constant integer :=41;
DECLARE household_sheep_goat_count integer;
DECLARE household_sheep_goat_count_weight numeric;

DECLARE household_owns_20plus_chicken_constant integer :=42;
DECLARE household_owns_20plus_chicken integer;
DECLARE household_owns_20plus_chicken_weight numeric;

DECLARE household_owns_30plus_sheep_constant integer :=43;
DECLARE household_owns_30plus_sheep integer;
DECLARE household_owns_30plus_sheep_weight numeric;

DECLARE household_owns_5plus_cattle_constant integer :=44;
DECLARE household_owns_5plus_cattle integer;
DECLARE household_owns_5plus_cattle_weight numeric;

DECLARE household_owns_4plus_camels_horses_constant integer :=45;
DECLARE household_owns_4plus_camels_horses integer;
DECLARE household_owns_4plus_camels_horses_weight numeric;

DECLARE household_owns_2plus_donkeys_constant integer :=46;
DECLARE household_owns_2plus_donkeys integer;
DECLARE household_owns_2plus_donkeys_weight numeric;

DECLARE household_livestock_count_constant integer := 47;
DECLARE household_livestock_count integer;
DECLARE household_livestock_count_weight numeric;

DECLARE household_land_access_constant integer :=48;
DECLARE household_land_access integer;
DECLARE household_land_access_weight numeric;

DECLARE household_resides_separate_apartment_constant integer :=50;
DECLARE household_resides_separate_apartment integer;
DECLARE household_resides_separate_apartment_weight numeric;

DECLARE household_resides_stickhouse_constant integer :=51;
DECLARE household_resides_stickhouse integer;
DECLARE household_resides_stickhouse_weight numeric;

DECLARE household_resides_tent_constant integer :=52;
DECLARE household_resides_tent integer;
DECLARE household_resides_tent_weight numeric;

DECLARE household_resides_separate_house_constant integer :=49;
DECLARE household_resides_separate_house integer;
DECLARE household_resides_separate_house_weight numeric;

DECLARE household_resides_jingaad_house_constant integer :=53;
DECLARE household_resides_jingaad_house integer;
DECLARE household_resides_jingaad_house_weight numeric;

DECLARE household_owns_dwelling_constant integer :=54;
DECLARE household_owns_dwelling integer;
DECLARE household_owns_dwelling_weight numeric;

DECLARE lighting_grid_constant integer :=55;
DECLARE lighting_grid integer;
DECLARE lighting_grid_weight numeric;

DECLARE lighting_solar_gas_constant integer :=56;
DECLARE lighting_solar_gas integer;
DECLARE lighting_solar_gas_weight numeric;

DECLARE lighting_none_constant integer :=57;
DECLARE lighting_none integer;
DECLARE lighting_none_weight numeric;

DECLARE lighting_multiple_constant integer :=58;
DECLARE lighting_multiple integer;
DECLARE lighting_multiple_weight numeric;

DECLARE water_piped_home_constant integer :=59;
DECLARE water_piped_home integer;
DECLARE water_piped_home_weight numeric;

DECLARE water_piped_compound_constant integer :=60;
DECLARE water_piped_compound integer;
DECLARE water_piped_compound_weight numeric;

DECLARE water_public_tap_constant integer :=61;
DECLARE water_public_tap integer;
DECLARE water_public_tap_weight numeric;

DECLARE water_tubewell_constant integer :=62;
DECLARE water_tubewell integer;
DECLARE water_tubewell_weight numeric;

DECLARE water_protected_dugwell_constant integer :=63;
DECLARE water_protected_dugwell integer;
DECLARE water_protected_dugwell_weight numeric;

DECLARE water_unprotected_dugwell_constant integer :=64;
DECLARE water_unprotected_dugwell integer;
DECLARE water_unprotected_dugwell_weight numeric;

DECLARE water_protected_spring_constant integer :=65;
DECLARE water_protected_spring integer;
DECLARE water_protected_spring_weight integer :=65;

DECLARE water_catchment_constant integer :=66;
DECLARE water_catchment integer;
DECLARE water_catchment_weight numeric;

DECLARE water_rain_constant integer :=67;
DECLARE water_rain integer;
DECLARE water_rain_weight numeric;

DECLARE water_bottled_constant integer :=68;
DECLARE water_bottled integer;
DECLARE water_bottled_weight numeric;

DECLARE water_donkey_cart_constant integer :=69;
DECLARE water_donkey_cart integer;
DECLARE water_donkey_cart_weight numeric;

DECLARE water_tanker_truck_constant integer :=70;
DECLARE water_tanker_truck integer;
DECLARE water_tanker_truck_weight numeric;

DECLARE water_on_surface_constant integer :=71;
DECLARE water_on_surface integer;
DECLARE water_on_surface_weight numeric;

DECLARE water_other_constant integer :=72;
DECLARE water_other integer;
DECLARE water_other_weight numeric;

DECLARE no_toilet_facility_constant integer :=73;
DECLARE no_toilet_facility integer;
DECLARE no_toilet_facility_weight numeric;

DECLARE toilet_flushes_constant integer :=74;
DECLARE toilet_flushes integer;
DECLARE toilet_flushes_weight numeric;

DECLARE toilet_noflush_constant integer :=75;
DECLARE toilet_noflush integer;
DECLARE toilet_noflush_weight numeric;

DECLARE toilet_pit_constant integer :=76;
DECLARE toilet_pit integer;
DECLARE toilet_pit_weight numeric;

DECLARE toilet_shared_constant integer :=77;
DECLARE toilet_shared integer;
DECLARE toilet_shared_weight numeric;

DECLARE toilet_other_constant integer :=78;
DECLARE toilet_other integer;
DECLARE toilet_other_weight numeric;

DECLARE toilet_shared_4plus_households_constant integer :=79;
DECLARE toilet_shared_4plus_households integer;
DECLARE toilet_shared_4plus_households_weight numeric;

DECLARE roof_metal_constant integer :=80;
DECLARE roof_metal integer;
DECLARE roof_metal_weight numeric;

DECLARE roof_tile_constant integer :=81;
DECLARE roof_tile integer;
DECLARE roof_tile_weight numeric;

DECLARE roof_haraar_constant integer :=82;
DECLARE roof_haraar integer;
DECLARE roof_haraar_weight numeric;

DECLARE roof_raar_constant integer :=83;
DECLARE roof_raar integer;
DECLARE roof_raar_weight numeric;

DECLARE roof_wood_constant integer :=84;
DECLARE roof_wood integer;
DECLARE roof_wood_weight numeric;

DECLARE roof_plastic_constant integer :=85;
DECLARE roof_plastic integer;
DECLARE roof_plastic_weight numeric;

DECLARE roof_concrete_constant integer :=86;
DECLARE roof_concrete integer;
DECLARE roof_concrete_weight numeric;

DECLARE roof_other_constant integer :=87;
DECLARE roof_other integer;
DECLARE roof_other_weight numeric;

DECLARE floor_ceramic_constant integer :=88;
DECLARE floor_ceramic integer;
DECLARE floor_ceramic_weight numeric;

DECLARE floor_mud_constant integer :=89;
DECLARE floor_mud integer;
DECLARE floor_mud_weight numeric;

DECLARE floor_wood_constant integer :=90;
DECLARE floor_wood integer;
DECLARE floor_wood_weight numeric;

DECLARE floor_other_constant integer :=91;
DECLARE floor_other integer;
DECLARE floor_other_weight numeric;

DECLARE floor_cement_constant integer :=92;
DECLARE floor_cement integer;
DECLARE floor_cement_weight numeric;

DECLARE health_facility_time_constant integer :=93;
DECLARE health_facility_time integer;
DECLARE health_facility_time_weight numeric;

DECLARE pmt_actual_constant integer :=94;
DECLARE pmt_actual integer :=1;
DECLARE pmt_actual_weight numeric;

DECLARE household_region_constant integer;
DECLARE household_region_code text;
DECLARE household_region integer;
DECLARE household_region_weight numeric;

DECLARE age_14_and_below timestamp :=NOW()- INTERVAL '14 year';
DECLARE age_15_and_below timestamp :=NOW()- INTERVAL '15 year';

DECLARE age_65_and_above timestamp := NOW() - INTERVAL '65 year';
--DECLARE category int :=461;
DECLARE record_timestamp timestamp :=now();

DECLARE msg text;
DECLARE status_code int;
--DECLARE created_by text;
BEGIN
    

IF NOT EXISTS (SELECT id FROM households WHERE id=household) THEN
    RAISE EXCEPTION 'Household not found';
    --  RETURN QUERY SELECT 0.00 as totalscore;
end if;
DELETE FROM hws_scores WHERE household_id=household;
--default user
--created_by := (SELECT created_by FROM households WHERE id=household);

household_region_code := (	SELECT regions.code as statecode
							FROM households
							Left JOIN districts on households.district_id=districts.id
							Left JOIN regions on regions.id=districts.region_id
							WHERE households.id=household);
household_region_constant := (SELECT id from hws_constants WHERE name=household_region_code);
household_region_weight := (SELECT weight FROM hws_weights WHERE hws_constant_id=household_region_constant AND category_id=category);

IF NOT EXISTS (SELECT id from hws_constants WHERE name=household_region_code) THEN
	RAISE EXCEPTION 'Region for household not found';
end if;

household_size_constant := (SELECT id from hws_constants WHERE name='Household size');
household_size :=(SELECT count(*) From household_members WHERE household_id=household);
household_size_weight := (SELECT weight FROM hws_weights WHERE hws_constant_id=household_size_constant AND category_id=category);
             
squared_household_constant := (SELECT id from hws_constants WHERE name='Squared household size');
squared_household_size_weight := (SELECT weight FROM hws_weights WHERE hws_constant_id=squared_household_constant AND category_id=category);

dependency_ratio_constant := (SELECT id from hws_constants WHERE name='Dependency ratio (Members 0-14 and 65 plus years old / Members age 15-65)');
dependency_ratio_computed := (SELECT COALESCE(sum ((SELECT count(id) From household_members WHERE household_id=household AND date_of_birth>age_15_and_below )
                                  +(SELECT count(id) From household_members WHERE household_id=household AND date_of_birth<age_65_and_above ))/
                               NULLIF(( SELECT cast(count(id) as numeric)  From household_members WHERE household_id=household
 								AND date_of_birth> age_65_and_above AND date_of_birth< age_15_and_below  ),0),0) as ratio);

dependency_ratio_weight :=(SELECT weight FROM hws_weights WHERE hws_constant_id=dependency_ratio_constant AND category_id=category);
              

members_15plusyears_constant := (SELECT id from hws_constants WHERE name='Number of household members 15 and older');
members_15plusyears :=(SELECT count(id) From household_members WHERE household_id=household AND date_of_birth< age_15_and_below); 
members_15plusyears_weight :=(SELECT weight FROM hws_weights WHERE hws_constant_id=members_15plusyears_constant AND category_id=category);
              

members_readers_constant := (SELECT id from hws_constants WHERE name='Share of members who can read (but not necessarily write) among all members age 15 or more');
members_readers :=  (SELECT COALESCE(((SELECT count(id) FROM household_members WHERE household_id=household AND member_can_read_id=5 AND date_of_birth<age_15_and_below) /
  NULLIF((SELECT cast(count(id) as numeric(7,4)) FROM household_members WHERE household_id=household  AND date_of_birth<age_15_and_below),0),0)) as reader_share);
members_readers_weight :=(SELECT weight FROM hws_weights WHERE hws_constant_id=members_readers_constant AND category_id=category);

member_educator_constant := (SELECT id from hws_constants WHERE name='At least one person working in education');
member_educator:= (SELECT (CASE WHEN count(id)>=1 THEN 1 ELSE 0 END) FROM household_members WHERE household_id=household AND sector_id=413);
member_educator_weight :=(SELECT weight FROM hws_weights WHERE hws_constant_id=member_educator_constant AND category_id=category);

is_non_idp_household_constant := (SELECT id from hws_constants WHERE name='Non-camp IDP household');
is_non_idp_household := (SELECT (CASE WHEN is_idp_household_id=5 THEN 1 ELSE 0 END) as is_non_idp FROM 
                         household_characteristics WHERE household_id=household );
is_non_idp_household_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=is_non_idp_household_constant AND category_id=category);

resident_host_community_constant :=(SELECT id from hws_constants WHERE name='Household resides in a host community (in which significant numbers of IDPs are concentrated)');
resident_host_community :=(SELECT (CASE WHEN is_non_idp_living_around_camp_id=5 THEN 1 ELSE 0 END) FROM household_characteristics WHERE 
                           household_id=household );
resident_host_community_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=resident_host_community_constant AND category_id=category);

members_workedLastWeek_constant := (SELECT id from hws_constants WHERE name='Number of household members who are working (in last 7 days)');
members_workedLastWeek := (SELECT count(id) FROM household_members WHERE household_id=household AND has_worked_in_month_id=5 );
members_workedLastWeek_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=members_workedLastWeek_constant AND category_id=category);

members_worked_construction_constant := (SELECT id from hws_constants WHERE name='At least one person working in construction');
members_worked_construction := (SELECT (CASE WHEN count(id)>=1 THEN 1 ELSE 0 END) as condition_met  FROM household_members WHERE household_id=household AND sector_id=302 );
members_worked_construction_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=members_worked_construction_constant AND category_id=category);
                               
members_worked_transportation_constant :=(SELECT id from hws_constants WHERE name='At least one person working in transportation');
members_worked_transportation :=(SELECT (CASE WHEN count(id)>=1 THEN 1 ELSE 0 END) as condition_met FROM household_members WHERE household_id=household AND sector_id=405 );
members_worked_transportation_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=members_worked_transportation_constant AND category_id=category);
                               
members_worked_professional_constant :=(SELECT id from hws_constants WHERE name='At least one person working in professional services');
members_worked_professional := (SELECT (CASE WHEN count(id)>=1 THEN 1 ELSE 0 END) as condition_met FROM household_members WHERE household_id=household AND sector_id=410 );
members_worked_professional_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=members_worked_professional_constant AND category_id=category);

members_worked_health_constant :=(SELECT id from hws_constants WHERE name='At least one person working in health');
members_worked_health := (SELECT (CASE WHEN count(id)>=1 THEN 1 ELSE 0 END) as condition_met FROM household_members WHERE household_id=household AND sector_id=414 );
members_worked_health_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=members_worked_health_constant AND category_id=category);

household_head_widow_constant :=(SELECT id from hws_constants WHERE name='Household head is a widow');
household_head_widow := (SELECT (CASE WHEN marital_status_id=247 THEN 1 ELSE 0 END)as is_widow FROM household_members
                         WHERE household_id=household AND relationship_id=9  );
household_head_widow_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_head_widow_constant AND category_id=category);

household_head_65plus_constant := (SELECT id from hws_constants WHERE name='Head is 65+ years old');
household_head_65plus := (SELECT (CASE WHEN (date_of_birth < age_65_and_above) THEN 1 ELSE 0 END) as is_65plus FROM household_members 
                          WHERE household_id=household AND relationship_id=9 );
household_head_65plus_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_head_65plus_constant AND category_id=category);

household_head_pastoral_constant :=(SELECT id from hws_constants WHERE name='Head is pastoral (away for extended period of time with livestock)');
household_head_pastoral :=  (SELECT (CASE WHEN head_on_livestock_months_away>=1 THEN 1 ELSE 0 END) as months_away FROM 
                         household_characteristics WHERE household_id=household );
household_head_pastoral_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_head_pastoral_constant AND category_id=category);

household_fishes_constant :=(SELECT id from hws_constants WHERE name='Household engages in fishing');
household_fishes := (SELECT (CASE WHEN any_member_fish_id=5 THEN 1 ELSE 0 END) FROM household_characteristics WHERE household_id=household);
household_fishes_weight := (SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_fishes_constant AND category_id=category);

household_head_age_constant := (SELECT id from hws_constants WHERE name='Age of household head');
household_head_age :=(SELECT TO_CHAR(age(date_of_birth), 'YY') as AGE FROM household_members WHERE household_id=household AND relationship_id=9);
household_head_age_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_head_age_constant AND category_id=category);
                               
household_head_squared_age_constant := (SELECT id from hws_constants WHERE name='Squared age of household head');
household_head_squared_age :=household_head_age * household_head_age;
household_head_squared_age_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_head_squared_age_constant AND category_id=category);

member_own_nonfarm_count_constant :=(SELECT id from hws_constants WHERE name='Main employment: At least one member is a non-farm own account work (e.g. business owner)');
member_own_nonfarm_count := (SELECT (CASE WHEN count(id)>1 THEN 1 ELSE 0 END) FROM household_members WHERE household_id=household AND relationship_id!=9 AND month_main_activity_id = 134 );
member_own_nonfarm_count_weight := (SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=member_own_nonfarm_count_constant AND category_id=category);

member_works_household_owned_nonfarm_count_constant :=(SELECT id from hws_constants WHERE name='Main employment: At least one member help in non-farm business owned by the household');
member_works_household_owned_nonfarm_count := (SELECT (CASE WHEN count(id)>1 THEN 1 ELSE 0 END) FROM household_members WHERE household_id=household AND relationship_id!=9 AND month_main_activity_id = 324 );
member_works_household_owned_nonfarm_count_weight := (SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=member_works_household_owned_nonfarm_count_constant AND category_id=category);

household_members_educated_aged15plus_constant := (SELECT id from hws_constants WHERE name='Number of household members 15 and older with any education');
household_members_educated_aged15plus :=(SELECT count(id)
                                                as educated_members FROM household_members WHERE
                                                household_id=household 
                                                AND date_of_birth < age_14_and_below
                                                AND has_attended_school_id =5);
                                         
household_members_educated_aged15plus_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_members_educated_aged15plus_constant AND category_id=category);

household_head_works_agriculture_constant := (SELECT id from hws_constants WHERE name='Household head is working in agriculture');                              
household_head_works_agriculture := (SELECT (CASE WHEN count(id)>=1 THEN 1 ELSE 0 END) FROM household_members WHERE household_id=household AND relationship_id=9 AND sector_id=34);
household_head_works_agriculture_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_head_works_agriculture_constant AND category_id=category);

household_head_works_nonfarm_count_constant := (SELECT id from hws_constants WHERE name='Household head is working in non-farm own account work');
household_head_works_nonfarm_count := (SELECT count(id) FROM household_members WHERE household_id=household
                                       AND relationship_id=9 AND month_main_activity_id=134 );
household_head_works_nonfarm_count_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_head_works_nonfarm_count_constant AND category_id=category);

 household_conditioner_count_constant :=(SELECT id from hws_constants WHERE name='Household own an air conditioner');
 household_conditioner_count := (SELECT (CASE WHEN sum(asset_number)>=1 THEN 1 ELSE 0 END)  FROM household_assets WHERE household_id=household AND asset_type_id=20 AND asset_id=382);
 household_conditioner_count_weight := (SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_conditioner_count_constant AND category_id=category);

 household_washer_count_constant :=(SELECT id from hws_constants WHERE name='Household own a washer');
 household_washer_count := (SELECT (CASE WHEN sum(asset_number)>=1 THEN 1 ELSE 0 END)  FROM household_assets WHERE household_id=household AND asset_type_id=20 AND asset_id=384);
 household_washer_count_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_washer_count_constant AND category_id=category);

 household_charcoal_count_constant :=(SELECT id from hws_constants WHERE name='Household own a charcoal stove');
 household_charcoal_count := (SELECT (CASE WHEN sum(asset_number)>=1 THEN 1 ELSE 0 END)  FROM household_assets WHERE household_id=household AND asset_type_id=20 AND asset_id=385);
 household_charcoal_count_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_charcoal_count_constant AND category_id=category);

 household_electric_count_constant :=(SELECT id from hws_constants WHERE name='Household own an electric stove');
 household_electric_count:= (SELECT (CASE WHEN sum(asset_number)>=1 THEN 1 ELSE 0 END)  FROM household_assets WHERE household_id=household AND asset_type_id=20 AND asset_id=386);
 household_electric_count_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_electric_count_constant AND category_id=category);

 household_gas_count_constant :=(SELECT id from hws_constants WHERE name='Household own a gas stove');
 household_gas_count:= (SELECT (CASE WHEN sum(asset_number)>=1 THEN 1 ELSE 0 END)  FROM household_assets WHERE household_id=household AND asset_type_id=20 AND asset_id=387);
 household_gas_count_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_gas_count_constant AND category_id=category);

 household_tv_count_constant :=(SELECT id from hws_constants WHERE name='Household own a TV');
 household_tv_count:= (SELECT (CASE WHEN sum(asset_number)>=1 THEN 1 ELSE 0 END)  FROM household_assets WHERE household_id=household AND asset_type_id=20 AND asset_id=388);
 household_tv_count_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_tv_count_constant AND category_id=category);

 household_computer_count_constant :=(SELECT id from hws_constants WHERE name='Household own a computer');
 household_computer_count:= (SELECT (CASE WHEN sum(asset_number)>=1 THEN 1 ELSE 0 END)  FROM household_assets WHERE household_id=household AND asset_type_id=20 AND asset_id=389);
 household_computer_count_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_computer_count_constant AND category_id=category);

 household_satellitedish_count_constant :=(SELECT id from hws_constants WHERE name='Household own a satellite dish');
 household_satellitedish_count:= (SELECT (CASE WHEN sum(asset_number)>=1 THEN 1 ELSE 0 END)  FROM household_assets WHERE household_id=household AND asset_type_id=20 AND asset_id=390);
 household_satellitedish_count_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_satellitedish_count_constant AND category_id=category);

 household_generator_count_constant :=(SELECT id from hws_constants WHERE name='Household own a generator');
 household_generator_count:= (SELECT (CASE WHEN sum(asset_number)>=1 THEN 1 ELSE 0 END)  FROM household_assets WHERE household_id=household AND asset_type_id=20 AND asset_id=391);
 household_generator_count_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_generator_count_constant AND category_id=category);

 household_car_count_constant :=(SELECT id from hws_constants WHERE name='Household own a car');
 household_car_count:= (SELECT (CASE WHEN sum(asset_number)>=1 THEN 1 ELSE 0 END)  FROM household_assets WHERE household_id=household AND asset_type_id=20 AND asset_id=104);
 household_car_count_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_car_count_constant AND category_id=category);

 household_fishingboat_count_constant :=(SELECT id from hws_constants WHERE name='Household owns a fishing boat');
 household_fishingboat_count:= (SELECT (CASE WHEN sum(asset_number)>=1 THEN 1 ELSE 0 END)  FROM household_assets WHERE household_id=household AND asset_type_id=20 AND (asset_id=108 OR asset_id=109) );
 household_fishingboat_count_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_fishingboat_count_constant AND category_id=category);

household_durablesA_count_constant :=(SELECT id from hws_constants WHERE name='Number of household durables (type A)');
 --household_durablesA_count= household_generator_count+ household_conditioner_count+household_washer_count+household_satellitedish_count+household_charcoal_count+household_tv_count+household_gas_count+household_electric_count ;
 household_durablesA_count := (SELECT count(*) as major_durables
                              FROM household_assets WHERE household_id=household AND asset_type_id=20 AND asset_number>=1 AND
                               (asset_id=382 OR asset_id=383 OR asset_id=384 OR asset_id=385 OR asset_id=386 OR asset_id=387
                                OR asset_id=388 OR asset_id=390 OR asset_id=391 OR asset_id=105 
                               ));
 household_durablesA_count_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_durablesA_count_constant AND category_id=category);

household_vehicle_count_constant :=(SELECT id from hws_constants WHERE name='Number of cars, trucks, boats');
household_vehicle_count:= (SELECT count(*) FROM household_assets WHERE household_id=household AND asset_type_id=20  AND asset_number>=1
                            AND (asset_id=104 OR asset_id=106 OR asset_id=108 OR asset_id=109) );

 household_vehicle_count_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_vehicle_count_constant AND category_id=category);

 household_owns_major_durable_constant :=(SELECT id from hws_constants WHERE name='Household ows a major durable item (AC, refrigerator, washer, charcoal/elect/gas stove, motorcycle, car, satellite dish, TV, generator, fishing boat)');
 household_owns_major_durable = (SELECT ( CASE WHEN sum(asset_number) >= 1 THEN  1 ELSE 0 END  ) as major_durables
                              FROM household_assets WHERE household_id=household AND asset_type_id=20 AND
                               (asset_id=382 OR asset_id=384 OR asset_id=385 OR asset_id=386 OR asset_id=387
                                OR asset_id=388 OR asset_id=389 OR asset_id=390 OR asset_id=391 OR asset_id=104
                                OR asset_id=108 OR asset_id=109 OR asset_id=105 OR asset_id=383
                               ));
 household_owns_major_durable_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_owns_major_durable_constant AND category_id=category);

 household_major_durable_count_constant :=(SELECT id from hws_constants WHERE name='Number of major durables');
 household_major_durable_count:=(SELECT COALESCE(sum(asset_number),0) as major_durables
                              FROM household_assets WHERE household_id=household AND asset_type_id=20 AND asset_number>=1 AND
                               (asset_id=382 OR asset_id=383 OR asset_id=384 OR asset_id=385 OR asset_id=386 OR asset_id=387
                                OR asset_id=388 OR asset_id=390 OR asset_id=391 OR asset_id=104 OR asset_id=105
                                OR (asset_id=108 OR asset_id=109)  
                               ));

 household_major_durable_count_weight := (SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_major_durable_count_constant AND category_id=category);

 household_own_livestock_constant :=(SELECT id from hws_constants WHERE name='Household own livestock');
 household_own_livestock :=(SELECT ( CASE WHEN sum(asset_number) >= 1 THEN  1 ELSE 0 END  ) as owns_livestock
                              FROM household_assets WHERE household_id=household AND asset_type_id=19 AND
                               (asset_id=97 OR asset_id=98 OR asset_id=100 OR asset_id=101 OR asset_id=102
                               ));
 household_own_livestock_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_own_livestock_constant AND category_id=category);

 household_sheep_goat_count_constant :=(SELECT id from hws_constants WHERE name='Number sheep or goats owned by household');
 household_sheep_goat_count :=(SELECT sum(asset_number) as livestock_count FROM household_assets WHERE
                                     household_id=household AND asset_type_id=19 AND asset_id=98);
 household_sheep_goat_count_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_sheep_goat_count_constant AND category_id=category);

 household_owns_20plus_chicken_constant :=(SELECT id from hws_constants WHERE name='Household owns over 20 chickens');
 household_owns_20plus_chicken :=(SELECT ( CASE WHEN sum(asset_number) >= 20 THEN  1 ELSE 0 END  ) as owns_chickens
                              		FROM household_assets WHERE household_id=household AND asset_type_id=19 AND asset_id=465
                               		);
 household_owns_20plus_chicken_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_owns_20plus_chicken_constant AND category_id=category);

 household_owns_30plus_sheep_constant :=(SELECT id from hws_constants WHERE name='Household owns over 30+ sheep');
 household_owns_30plus_sheep :=(SELECT ( CASE WHEN sum(asset_number) >= 30 THEN  1 ELSE 0 END  ) as own_30plus_sheep FROM household_assets WHERE
                                     household_id=household AND asset_type_id=19 AND asset_id=98);
 household_owns_30plus_sheep_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_owns_30plus_sheep_constant AND category_id=category);

 household_owns_5plus_cattle_constant :=(SELECT id from hws_constants WHERE name='Household owns over 5 or more cattle');
 household_owns_5plus_cattle :=(SELECT ( CASE WHEN sum(asset_number) >= 5 THEN  1 ELSE 0 END  ) as own_5plus_cattle FROM household_assets WHERE
                                     household_id=household AND asset_type_id=19 AND asset_id=97);
 household_owns_5plus_cattle_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_owns_5plus_cattle_constant AND category_id=category);

 household_owns_4plus_camels_horses_constant :=(SELECT id from hws_constants WHERE name='Household owns over 4 or more camels or horses');
 household_owns_4plus_camels_horses :=(SELECT ( CASE WHEN sum(asset_number) >= 4 THEN  1 ELSE 0 END  ) as owns_4pluscamels_horses
                              FROM household_assets WHERE household_id=household AND asset_type_id=19 AND
                               (asset_id=100 OR asset_id=101 ));
 household_owns_4plus_camels_horses_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_owns_4plus_camels_horses_constant AND category_id=category);

 household_owns_2plus_donkeys_constant :=(SELECT id from hws_constants WHERE name='Household owns over 2 or more donkeys');
 household_owns_2plus_donkeys :=(SELECT ( CASE WHEN sum(asset_number) >= 2 THEN  1 ELSE 0 END  ) as own_2plus_donkeys FROM household_assets WHERE
                                     household_id=household AND asset_type_id=19 AND asset_id=102);
 household_owns_2plus_donkeys_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_owns_2plus_donkeys_constant AND category_id=category);

 household_livestock_count_constant :=(SELECT id from hws_constants WHERE name='Number of sheep, goats, camels, and horses');
 household_livestock_count :=(SELECT sum(asset_number) as livestock_count
                              FROM household_assets WHERE household_id=household AND asset_type_id=19 AND
                               (asset_id=98 OR asset_id=100 OR asset_id=101));
 household_livestock_count_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_livestock_count_constant AND category_id=category);

 household_land_access_constant :=(SELECT id from hws_constants WHERE name='Household has access to access to any plot of land used for agriculture');
 household_land_access :=(SELECT ( CASE WHEN  has_land_access_id =5 THEN  1 ELSE 0 END  ) as land_access FROM household_characteristics WHERE
                                     household_id=household );
 household_land_access_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_land_access_constant AND category_id=category);

 household_resides_separate_apartment_constant :=(SELECT id from hws_constants WHERE name='Household resides in a separate appartment');
 household_resides_separate_apartment := (SELECT ( CASE 
                                                     WHEN  house_type_id =38 THEN  1 
                                                     ELSE 0 END  )
                                                as residence_in_apartment FROM household_characteristics WHERE
                                                household_id=household );
 household_resides_separate_apartment_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_resides_separate_apartment_constant AND category_id=category);

 household_resides_stickhouse_constant :=(SELECT id from hws_constants WHERE name='Household resides in Stick house (Kamar/Dhis/Buul)');
 household_resides_stickhouse := (SELECT (CASE 
                                         WHEN  house_type_id =372 THEN  1 
                                         ELSE 0 END  )
                                         as residence_in_stickhouse FROM household_characteristics WHERE
                                        household_id=household );

 household_resides_stickhouse_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_resides_stickhouse_constant AND category_id=category);

  household_resides_tent_constant :=(SELECT id from hws_constants WHERE name='Household resides in Tent (including tarpaulin and canvas tents)');
  household_resides_tent := (SELECT (CASE 
                                    WHEN  house_type_id =43 THEN  1 
                                    ELSE 0 END  )
                                    as residence_in_tent FROM household_characteristics WHERE
                                household_id=household );

 household_resides_tent_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_resides_tent_constant AND category_id=category);

 household_resides_separate_house_constant :=(SELECT id from hws_constants WHERE name='Household resides in a separate house');
 household_resides_separate_house := (SELECT (CASE 
                                    WHEN  house_type_id =39 THEN  1 
                                    ELSE 0 END  )
                                    as residence_in_house FROM household_characteristics WHERE
                                household_id=household );

 household_resides_separate_house_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_resides_separate_house_constant AND category_id=category);

 household_resides_jingaad_house_constant :=(SELECT id from hws_constants WHERE name='Household resides in a jingaad house');
 household_resides_jingaad_house := (SELECT (CASE 
                                    WHEN  house_type_id =42 THEN  1 
                                    ELSE 0 END  )
                                    as residence_in_jingaad FROM household_characteristics WHERE
                                household_id=household );

 household_resides_jingaad_house_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_resides_jingaad_house_constant AND category_id=category);

 household_owns_dwelling_constant :=(SELECT id from hws_constants WHERE name='Household owns its dwelling');
 household_owns_dwelling := (SELECT (CASE 
                                    WHEN  house_ownership_id =45 THEN  1 
                                    ELSE 0 END  )
                                    as home_owner FROM household_characteristics WHERE
                                household_id=household );

 household_owns_dwelling_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=household_owns_dwelling_constant AND category_id=category);

lighting_grid_constant :=(SELECT id from hws_constants WHERE name='Source of lighting: grid');
lighting_grid := (SELECT (CASE 
                        WHEN  electricity_source_id =65 THEN  1 
                        ELSE 0 END  )
                        as grid_source FROM household_characteristics WHERE
                        household_id=household );
 lighting_grid_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=lighting_grid_constant AND category_id=category);
							   
lighting_solar_gas_constant :=(SELECT id from hws_constants WHERE name='Source of lighting: solar or gas');
lighting_solar_gas := (SELECT (CASE 
                        WHEN  electricity_source_id =68 THEN  1
                        WHEN  electricity_source_id =67 THEN  1 
                        WHEN  electricity_source_id =369 THEN  1  
                        ELSE 0 END  )
                        as solar_gas_source FROM household_characteristics WHERE
                        household_id=household );

 lighting_solar_gas_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=lighting_solar_gas_constant AND category_id=category);
lighting_none_constant :=(SELECT id from hws_constants WHERE name='Source of lighting: None');
lighting_none := (SELECT (CASE 
                        WHEN  electricity_source_id =370 THEN  1 
                        ELSE 0 END  )
                        as no_source FROM household_characteristics WHERE
                        household_id=household );
lighting_none_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=lighting_none_constant AND category_id=category);

lighting_multiple_constant :=(SELECT id from hws_constants WHERE name='Source of lighting: Candle, Open wick lamp, Hurricane lamp with glass cover, Pressurized mantle lamp, Firewood, Other');
lighting_multiple :=(SELECT (CASE 
                        WHEN  electricity_source_id =71 THEN  1
                        WHEN  electricity_source_id =345 THEN  1
                        WHEN  electricity_source_id =365 THEN  1 
                        WHEN  electricity_source_id =366 THEN  1  
                        WHEN  electricity_source_id =367 THEN  1  
                        WHEN  electricity_source_id =368 THEN  1  
                        ELSE 0 END  )
                        as multiple_sources FROM household_characteristics WHERE
                        household_id=household );
 lighting_multiple_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=lighting_multiple_constant AND category_id=category);

water_piped_home_constant :=(SELECT id from hws_constants WHERE name='Piped water into the home');
water_piped_home :=(SELECT (CASE 
                        WHEN  water_source_id =50 THEN  1 
                        ELSE 0 END  )
                        as water_piped_home FROM household_characteristics WHERE
                        household_id=household );
 water_piped_home_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=water_piped_home_constant AND category_id=category);

water_piped_compound_constant :=(SELECT id from hws_constants WHERE name='Piped water into compound');
water_piped_compound :=(SELECT (CASE 
                        WHEN  water_source_id =51 THEN  1 
                        ELSE 0 END  )
                        as water_piped_compound FROM household_characteristics WHERE
                        household_id=household );
water_piped_compound_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=water_piped_compound_constant AND category_id=category);

water_public_tap_constant :=(SELECT id from hws_constants WHERE name='Public tap');
water_public_tap :=(SELECT (CASE 
                        WHEN  water_source_id =52 THEN  1 
                        ELSE 0 END  )
                        as water_public_tap FROM household_characteristics WHERE
                        household_id=household );
water_public_tap_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=water_public_tap_constant AND category_id=category);

water_tubewell_constant  :=(SELECT id from hws_constants WHERE name='Tubewell / borehole');
water_tubewell :=(SELECT (CASE 
                        WHEN  water_source_id =53 THEN  1 
                        ELSE 0 END  )
                        as water_tubewell FROM household_characteristics WHERE
                        household_id=household );
water_tubewell_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=water_tubewell_constant AND category_id=category);
							   
							   

water_protected_dugwell_constant  :=(SELECT id from hws_constants WHERE name='Protected dug well');
water_protected_dugwell :=(SELECT (CASE 
                        WHEN  water_source_id =54 THEN  1 
                        ELSE 0 END  )
                        as tubewell FROM household_characteristics WHERE
                        household_id=household );
water_protected_dugwell_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=water_tubewell_constant AND category_id=category);
							   
									   
water_unprotected_dugwell_constant := (SELECT id from hws_constants WHERE name='Unprotected dug well');
water_unprotected_dugwell :=(SELECT (CASE 
                        WHEN  water_source_id =56 THEN  1 
                        ELSE 0 END  )
                        as unprotected_dugwell FROM household_characteristics WHERE
                        household_id=household );
water_unprotected_dugwell_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=water_unprotected_dugwell_constant AND category_id=category);

water_protected_spring_constant :=(SELECT id from hws_constants WHERE name='Protectedspring');
water_protected_spring :=(SELECT (CASE 
                        WHEN  water_source_id =377 THEN  1 
                        ELSE 0 END  )
                        as water_protected_spring FROM household_characteristics WHERE
                        household_id=household );
water_protected_spring_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=water_protected_spring_constant AND category_id=category);

water_catchment_constant :=(SELECT id from hws_constants WHERE name='Water catchment');
water_catchment :=(SELECT (CASE 
                        WHEN  water_source_id =57 THEN  1 
                        ELSE 0 END  )
                        as water_catchment FROM household_characteristics WHERE
                        household_id=household );
water_catchment_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=water_catchment_constant AND category_id=category);

water_rain_constant :=(SELECT id from hws_constants WHERE name='Rainwater collection');
water_rain :=(SELECT (CASE 
                        WHEN  water_source_id =58 THEN  1 
                        ELSE 0 END  )
                        as rain_water FROM household_characteristics WHERE
                        household_id=household );
water_rain_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=water_rain_constant AND category_id=category);
							   
water_bottled_constant :=(SELECT id from hws_constants WHERE name='Bottled water');
water_bottled :=(SELECT (CASE 
                        WHEN  water_source_id =378 THEN  1 
                        ELSE 0 END  )
                        as rain_water FROM household_characteristics WHERE
                        household_id=household );
water_bottled_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=water_bottled_constant AND category_id=category);
							   
 water_donkey_cart_constant :=(SELECT id from hws_constants WHERE name='Donkey carts / carts with small tank or drum');
 water_donkey_cart := (SELECT (CASE 
                        WHEN  water_source_id =59 THEN  1 
                        ELSE 0 END  )
                        as donkey_cart FROM household_characteristics WHERE
                        household_id=household );

 water_donkey_cart_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=water_donkey_cart_constant AND category_id=category);

  water_tanker_truck_constant :=(SELECT id from hws_constants WHERE name='Tanker-truck');
  water_tanker_truck := (SELECT (CASE 
                        WHEN  water_source_id =60 THEN  1 
                        ELSE 0 END  )
                        as donkey_cart FROM household_characteristics WHERE
                        household_id=household );

  water_tanker_truck_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=water_tanker_truck_constant AND category_id=category);
							   
 water_on_surface_constant :=(SELECT id from hws_constants WHERE name='Surface water (river, dam, lake, pond, stream, canal, irrigation channels)');
 
 water_on_surface := (SELECT (CASE 
                        WHEN  water_source_id =61 THEN  1 
                        ELSE 0 END  )
                        as water_on_surface FROM household_characteristics WHERE
                        household_id=household );

 water_on_surface_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=water_on_surface_constant AND category_id=category);
							   
 water_other_constant :=(SELECT id from hws_constants WHERE name='Other');
 water_other := (SELECT (CASE 
                        WHEN  water_source_id =64 THEN  1 
                        ELSE 0 END  )
                        as unprotected_source FROM household_characteristics WHERE
                        household_id=household );

 water_other_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=water_other_constant AND category_id=category);

                        
no_toilet_facility_constant := (SELECT id from hws_constants WHERE name='Toilet type: No facilities');
no_toilet_facility := (SELECT (CASE 
                        WHEN  has_toilet_facility_id =6 THEN  1 
                        ELSE 0 END  )
                        as toilet_facility FROM household_characteristics WHERE
                        household_id=household );
no_toilet_facility_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=no_toilet_facility_constant AND category_id=category);

toilet_flushes_constant := (SELECT id from hws_constants WHERE name='Toilet type: Any flush /pour toilet');
toilet_flushes := (SELECT (CASE 
                        WHEN  toilet_id =72 THEN  1 
                        ELSE 0 END  )
                        as toilet_facility FROM household_characteristics WHERE
                        household_id=household );
toilet_flushes_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=toilet_flushes_constant AND category_id=category);

toilet_noflush_constant := (SELECT id from hws_constants WHERE name='Toilet type: non-flush/pour toilet latrine (VIP or slab)');
toilet_noflush := (SELECT (CASE 
                        WHEN  toilet_id =73 THEN  1 
                        ELSE 0 END  )
                        as non_flush FROM household_characteristics WHERE
                        household_id=household );
toilet_noflush_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=toilet_noflush_constant AND category_id=category);

toilet_pit_constant := (SELECT id from hws_constants WHERE name='Toilet type:  pit latrine');
toilet_pit := (SELECT (CASE 
                        WHEN  toilet_id =74 THEN  1 
                        ELSE 0 END  )
                        as pit_latrine FROM household_characteristics WHERE
                        household_id=household );
					
toilet_pit_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=toilet_pit_constant AND category_id=category);
							   
toilet_shared_constant := (SELECT id from hws_constants WHERE name='Toilet type: shared toilet');
toilet_shared := (SELECT (CASE 
                        WHEN  toilet_id =348 THEN  1 
                        ELSE 0 END  )
                        as toilet_shared FROM household_characteristics WHERE
                        household_id=household );
toilet_shared_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=toilet_shared_constant AND category_id=category);
							   
toilet_other_constant := (SELECT id from hws_constants WHERE name='Toilet type: other');
toilet_other := (SELECT (CASE 
                        WHEN  toilet_id =75 THEN  1 
                        ELSE 0 END  )
                        as other_toilet_type FROM household_characteristics WHERE
                        household_id=household );
toilet_other_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=toilet_other_constant AND category_id=category);

toilet_shared_4plus_households_constant :=(SELECT id from hws_constants WHERE name='Toilet facility (regardless of type) is shared by 4 or more households');
toilet_shared_4plus_households := (SELECT (CASE 
                        WHEN  toilet_facility_shared_by >=4 THEN  1 
                        ELSE 0 END  )
                         toilet_facility_shared_by FROM household_characteristics WHERE
                        household_id=household );
toilet_shared_4plus_households_weight := (SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=toilet_shared_4plus_households_constant AND category_id=category);                       
                        
roof_metal_constant := (SELECT id from hws_constants WHERE name='Material of roof: metal');
roof_metal := (SELECT (CASE 
                        WHEN  roof_material_id =352 THEN  1 
                        ELSE 0 END  )
                        as roof_material_id FROM household_characteristics WHERE
                        household_id=household );
roof_metal_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=roof_metal_constant AND category_id=category);                       
                        
roof_tile_constant :=(SELECT id from hws_constants WHERE name='Material of roof: Tile');
roof_tile :=(SELECT (CASE 
                        WHEN  roof_material_id =353 THEN  1 
                        ELSE 0 END  )
                        as roof_material_id FROM household_characteristics WHERE
                        household_id=household );
roof_tile_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=roof_tile_constant AND category_id=category); 

roof_haraar_constant :=(SELECT id from hws_constants WHERE name='Material of roof: Harar');
roof_haraar := (SELECT (CASE WHEN  roof_material_id =354 THEN  1 ELSE 0 END  )
                        as roof_material_id FROM household_characteristics WHERE
                        household_id=household );
roof_haraar_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=roof_haraar_constant AND category_id=category);                       
                                
roof_raar_constant :=(SELECT id from hws_constants WHERE name='Material of roof: Raar');
roof_raar := (SELECT (CASE WHEN  roof_material_id =355 THEN  1  ELSE 0 END  )
                        as roof_material_id FROM household_characteristics WHERE
                        household_id=household );
roof_raar_weight := (SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=roof_raar_constant AND category_id=category); 

roof_wood_constant :=(SELECT id from hws_constants WHERE name='Material of roof: Wood');
roof_wood := (SELECT (CASE WHEN  roof_material_id =356 THEN  1 ELSE 0 END  )
                        as roof_material_id FROM household_characteristics WHERE
                        household_id=household );
roof_wood_weight := (SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=roof_wood_constant AND category_id=category); 
                               
roof_plastic_constant := (SELECT id from hws_constants WHERE name='Material of roof: Plastic');
roof_plastic := (SELECT (CASE WHEN  roof_material_id =357 THEN  1 ELSE 0 END  )
                        as roof_material_id FROM household_characteristics WHERE
                        household_id=household );
roof_plastic_weight := (SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=roof_plastic_constant AND category_id=category); 
                               
roof_concrete_constant := (SELECT id from hws_constants WHERE name='Material of roof: Concrete');          
roof_concrete := (SELECT (CASE WHEN  roof_material_id =358 THEN  1  ELSE 0 END  )
                        as roof_material_id FROM household_characteristics WHERE
                        household_id=household );
roof_concrete_weight := (SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=roof_concrete_constant AND category_id=category);
                               
                               
roof_other_constant := (SELECT id from hws_constants WHERE name='Material of roof: Other'); 
roof_other := (SELECT (CASE WHEN  roof_material_id =359 THEN  1 ELSE 0 END  )
                        as roof_material_id FROM household_characteristics WHERE
                        household_id=household);
roof_other_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=roof_other_constant AND category_id=category);

floor_ceramic_constant :=(SELECT id from hws_constants WHERE name='Floor material: Ceramic tile');
floor_ceramic := (SELECT (CASE 
                        WHEN  floor_material_id =361 THEN  1 
                        ELSE 0 END  )
                        as floor_material_id FROM household_characteristics WHERE
                        household_id=household );
floor_ceramic_weight :=(SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=floor_ceramic_constant AND category_id=category);

floor_mud_constant :=(SELECT id from hws_constants WHERE name='Floor material: Mud');
floor_mud := (SELECT (CASE 
                        WHEN  floor_material_id =362 THEN  1 
                        ELSE 0 END  )
                        as floor_material_id FROM household_characteristics WHERE
                        household_id=household );
floor_mud_weight := (SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=floor_mud_constant AND category_id=category);

floor_wood_constant :=(SELECT id from hws_constants WHERE name='Floor material: Wood');
floor_wood := (SELECT (CASE 
                        WHEN  floor_material_id =363 THEN  1 
                        ELSE 0 END  )
                        as floor_material_id FROM household_characteristics WHERE
                        household_id=household );
floor_wood_weight := (SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=floor_wood_constant AND category_id=category);

floor_other_constant :=(SELECT id from hws_constants WHERE name='Floor material: Other');
floor_other := (SELECT (CASE 
                        WHEN  floor_material_id =364 THEN  1 
                        ELSE 0 END  )
                        as floor_material_id FROM household_characteristics WHERE
                        household_id=household );
floor_other_weight := (SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=floor_other_constant AND category_id=category);

floor_cement_constant :=(SELECT id from hws_constants WHERE name='Flooring material: Cement');
floor_cement := (SELECT (CASE 
                        WHEN  floor_material_id =360 THEN  1 
                        ELSE 0 END  )
         floor_material_id FROM household_characteristics WHERE
        household_id=household );
floor_cement_weight := (SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=floor_cement_constant AND category_id=category);

health_facility_time_constant := (SELECT id from hws_constants WHERE name='Time to reach a health center: over 2 hours');
health_facility_time := (SELECT (CASE 
        WHEN  health_facility_travel_time_id =396 THEN  1 
        WHEN  health_facility_travel_time_id =397 THEN  1 
        ELSE 0 END  )
         health_facility_travel_time_id FROM household_services WHERE
        household_id=household );
health_facility_time_weight := (SELECT weight FROM hws_weights 
                               WHERE hws_constant_id=health_facility_time_constant AND category_id=category);

pmt_actual_constant :=(SELECT id from hws_constants WHERE name='PMT Constant');
pmt_actual_weight :=(SELECT weight FROM hws_weights WHERE hws_constant_id=pmt_actual_constant AND category_id=category );

--(id,household householdid_id,constant_id,score,created_at,updated_at,deleted_at)

 RETURN QUERY 
SELECT nextval('score_id')score_id,household householdid ,household householdid_size_constant ,( household_size_weight * household_size) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid ,squared_household_constant ,(squared_household_size_weight*(household_size*household_size)) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid ,dependency_ratio_constant ,cast(dependency_ratio_weight*dependency_ratio_computed as numeric(7,4)) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid ,members_15plusyears_constant ,( members_15plusyears_weight * members_15plusyears) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid ,members_readers_constant ,( members_readers_weight * members_readers) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid ,member_educator_constant ,( member_educator_weight * member_educator) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , is_non_idp_household_constant ,( is_non_idp_household_weight * is_non_idp_household) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , resident_host_community_constant ,( resident_host_community_weight * resident_host_community) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , members_workedLastWeek_constant ,( members_workedLastWeek_weight * members_workedLastWeek) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , members_worked_construction_constant ,( members_worked_construction_weight * members_worked_construction) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , members_worked_transportation_constant ,( members_worked_transportation_weight * members_worked_transportation) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , members_worked_professional_constant ,( members_worked_professional_weight * members_worked_professional) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , members_worked_health_constant ,( members_worked_health_weight * members_worked_health) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_head_widow_constant ,( household_head_widow_weight * household_head_widow) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_head_65plus_constant ,( household_head_65plus_weight * household_head_65plus) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_head_pastoral_constant ,( household_head_pastoral_weight * household_head_pastoral) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_fishes_constant ,( household_fishes_weight * household_fishes) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_head_age_constant ,( household_head_age_weight * household_head_age) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_head_squared_age_constant ,( household_head_squared_age_weight * household_head_squared_age) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , member_own_nonfarm_count_constant ,( member_own_nonfarm_count_weight * member_own_nonfarm_count) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , member_works_household_owned_nonfarm_count_constant ,( member_works_household_owned_nonfarm_count_weight * member_works_household_owned_nonfarm_count) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_members_educated_aged15plus_constant ,( household_members_educated_aged15plus_weight * household_members_educated_aged15plus) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_head_works_agriculture_constant ,( household_head_works_agriculture_weight * household_head_works_agriculture) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_head_works_nonfarm_count_constant ,( household_head_works_nonfarm_count_weight * household_head_works_nonfarm_count) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_conditioner_count_constant ,(household_conditioner_count_weight * household_conditioner_count) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_washer_count_constant ,(household_washer_count_weight * household_washer_count) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_charcoal_count_constant ,(household_charcoal_count_weight * household_charcoal_count) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_electric_count_constant ,(household_electric_count_weight * household_electric_count) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_gas_count_constant ,(household_gas_count_weight * household_gas_count) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_tv_count_constant ,(household_tv_count_weight * household_tv_count) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_computer_count_constant ,(household_computer_count_weight * household_computer_count) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_satellitedish_count_constant ,(household_satellitedish_count_weight * household_satellitedish_count) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_generator_count_constant ,(household_generator_count_weight * household_generator_count) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_car_count_constant ,(household_car_count_weight * household_car_count) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_fishingboat_count_constant ,(household_fishingboat_count_weight * household_fishingboat_count) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_durablesA_count_constant ,(household_durablesA_count_weight * household_durablesA_count) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_vehicle_count_constant ,(household_vehicle_count_weight * household_vehicle_count) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_owns_major_durable_constant ,(household_owns_major_durable_weight * household_owns_major_durable) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_major_durable_count_constant ,(household_major_durable_count_weight * household_major_durable_count) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_own_livestock_constant ,(household_own_livestock_weight * household_own_livestock) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_sheep_goat_count_constant ,(household_sheep_goat_count_weight * household_sheep_goat_count) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_owns_20plus_chicken_constant ,(household_owns_20plus_chicken_weight * household_owns_20plus_chicken) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_owns_30plus_sheep_constant ,(household_owns_30plus_sheep_weight * household_owns_30plus_sheep) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_owns_5plus_cattle_constant ,(household_owns_5plus_cattle_weight * household_owns_5plus_cattle) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_owns_4plus_camels_horses_constant ,(household_owns_4plus_camels_horses_weight * household_owns_4plus_camels_horses) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_owns_2plus_donkeys_constant ,(household_owns_2plus_donkeys_weight * household_owns_2plus_donkeys) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_livestock_count_constant ,(household_livestock_count_weight * household_livestock_count) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_land_access_constant ,(household_land_access_weight * household_land_access) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_resides_separate_apartment_constant ,(household_resides_separate_apartment_weight * household_resides_separate_apartment) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_resides_stickhouse_constant ,(household_resides_stickhouse_weight * household_resides_stickhouse) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_resides_tent_constant ,(household_resides_tent_weight * household_resides_tent) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_resides_separate_house_constant ,(household_resides_separate_house_weight * household_resides_separate_house) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_resides_jingaad_house_constant ,(household_resides_jingaad_house_weight * household_resides_jingaad_house) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_owns_dwelling_constant ,(household_owns_dwelling_weight * household_owns_dwelling) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , lighting_grid_constant ,(lighting_grid_weight * lighting_grid) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , lighting_solar_gas_constant ,(lighting_solar_gas_weight * lighting_solar_gas) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , lighting_none_constant ,(lighting_none_weight * lighting_none) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , lighting_multiple_constant ,(lighting_multiple_weight * lighting_multiple) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , water_piped_home_constant ,(water_piped_home_weight * water_piped_home) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , water_piped_compound_constant ,(water_piped_compound_weight * water_piped_compound) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , water_public_tap_constant ,(water_public_tap_weight * water_public_tap) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , water_tubewell_constant ,(water_tubewell_weight * water_tubewell) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , water_protected_dugwell_constant ,(water_protected_dugwell_weight * water_protected_dugwell) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , water_unprotected_dugwell_constant ,(water_unprotected_dugwell_weight * water_unprotected_dugwell) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , water_protected_spring_constant ,(water_protected_spring_weight * water_protected_spring) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , water_catchment_constant ,(water_catchment_weight * water_catchment) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , water_rain_constant ,(water_rain_weight * water_rain) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , water_bottled_constant ,(water_bottled_weight * water_bottled) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , water_donkey_cart_constant ,(water_donkey_cart_weight * water_donkey_cart) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , water_tanker_truck_constant ,(water_tanker_truck_weight * water_tanker_truck) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , water_on_surface_constant ,(water_on_surface_weight * water_on_surface) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , water_other_constant ,(water_other_weight * water_other) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , no_toilet_facility_constant ,(no_toilet_facility_weight * no_toilet_facility) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , toilet_flushes_constant ,(toilet_flushes_weight * toilet_flushes) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , toilet_noflush_constant ,(toilet_noflush_weight * toilet_noflush) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , toilet_pit_constant ,(toilet_pit_weight * toilet_pit) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , toilet_shared_constant ,(toilet_shared_weight * toilet_shared) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , toilet_other_constant ,(toilet_other_weight * toilet_other) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , toilet_shared_4plus_households_constant ,(toilet_shared_4plus_households_weight * toilet_shared_4plus_households) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , roof_metal_constant ,(roof_metal_weight * roof_metal) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , roof_tile_constant ,(roof_tile_weight * roof_tile) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , roof_haraar_constant ,(roof_haraar_weight * roof_haraar) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , roof_raar_constant ,(roof_raar_weight * roof_raar) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , roof_wood_constant ,(roof_wood_weight * roof_wood) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , roof_plastic_constant ,(roof_plastic_weight * roof_plastic) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , roof_concrete_constant ,(roof_concrete_weight * roof_concrete) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , roof_other_constant ,(roof_other_weight * roof_other) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , floor_ceramic_constant ,(floor_ceramic_weight * floor_ceramic) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , floor_mud_constant ,(floor_mud_weight * floor_mud) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , floor_wood_constant ,(floor_wood_weight * floor_wood) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , floor_cement_constant ,(floor_cement_weight * floor_cement) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , floor_other_constant ,(floor_other_weight * floor_other) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , health_facility_time_constant ,(health_facility_time_weight * health_facility_time) score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , pmt_actual_constant, pmt_actual_weight score,record_timestamp
union
SELECT nextval('score_id')score_id,household householdid , household_region_constant, COALESCE(household_region_weight,8888888888) score,record_timestamp;

--RETURN QUERY SELECT cast(sum(score) as numeric) as totalscore from  hws_scores WHERE household_id=household;
 --RETURN ref;  
END 
$BODY$;
