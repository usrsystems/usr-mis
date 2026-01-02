update households set district_id=1;
update grievances set district_id=1;
update communities set district_id=1;
update partners set district_id=1;
update registration_centres set district_id=1;

update "AspNetUsers" set district_id=1;


delete from temp_districts where id>1;

SELECT * into temp_districts FROM districts 