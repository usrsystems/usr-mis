WITH numbered_rows AS (
    SELECT
        id,
        name,
        ROW_NUMBER() OVER (PARTITION BY name,district_id ORDER BY id) AS row_num
    FROM
        communities
)
select * FROM communities
WHERE (name, id,district_id) IN (
    SELECT name, id,district_id
    FROM numbered_rows
    WHERE row_num > 1
);







/* Duplicate Households */


WITH numbered_rows AS (
    SELECT
        id,parent_key,
        ROW_NUMBER() OVER (PARTITION BY parent_key ORDER BY id) AS row_num
    FROM
        crf_households
)
select * into crf_households_duplicates from numbered_rows where  row_num > 1

delete from crf_households where id in (select id from crf_households_duplicates )


/* Duplicate Members */


WITH numbered_rows AS (
    SELECT
        id,parent_key,member_serial_no,
        ROW_NUMBER() OVER (PARTITION BY parent_key,member_serial_no ORDER BY id) AS row_num
    FROM
        crf_household_members
)
select * into crf_household_members_duplicates from numbered_rows where  row_num > 1

delete from crf_household_members_duplicates where id in (select id from crf_household_members_duplicates )
