select * from states where name not in(
select state from geo_master_list
group by state);
select state from geo_master_list where state not in(
select name from states
) group by state

/*____________________*/

select state,region from geo_master_list where region not in(
select name from regions
) group by region,state order by state,region;




select name from regions where name not in(
select region from geo_master_list
group by region) order by name;

/*____________________*/

select state,region,district from geo_master_list where district not in(
select name from districts
) group by region,state,district order by state,region,district;

select name from districts where name not in(
select district from geo_master_list
group by district) order by name;
