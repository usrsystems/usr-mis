
CREATE OR REPLACE FUNCTION update_crf_household_members_empty_columns()
RETURNS VOID AS $$
DECLARE
    col_name TEXT;
    col_data_type TEXT;
    query_str TEXT;
BEGIN
    FOR col_name IN
        SELECT column_name
        FROM information_schema.columns
        WHERE table_name = 'crf_household_members'
    LOOP
        SELECT data_type INTO col_data_type
        FROM information_schema.columns
        WHERE table_name = 'crf_household_members' AND column_name = col_name;

        IF col_data_type = 'character varying' OR col_data_type = 'text' THEN
            query_str := 'UPDATE crf_household_members SET ' || col_name || ' = NULL WHERE length(' || col_name || ') = 0';
            EXECUTE query_str;
        END IF;
    END LOOP;
END;
$$ LANGUAGE plpgsql;

/************************************/
CREATE OR REPLACE FUNCTION update_crf_households_empty_columns()
RETURNS VOID AS $$
DECLARE
    col_name TEXT;
    col_data_type TEXT;
    query_str TEXT;
BEGIN
    FOR col_name IN
        SELECT column_name
        FROM information_schema.columns
        WHERE table_name = 'crf_households'
    LOOP
        SELECT data_type INTO col_data_type
        FROM information_schema.columns
        WHERE table_name = 'crf_households' AND column_name = col_name;

        IF col_data_type = 'character varying' OR col_data_type = 'text' THEN
            query_str := 'UPDATE crf_households SET ' || col_name || ' = NULL WHERE length(' || col_name || ') = 0';
            EXECUTE query_str;
        END IF;
    END LOOP;
END;
$$ LANGUAGE plpgsql;



SELECT update_crf_households_empty_columns();

SELECT update_crf_household_members_empty_columns();