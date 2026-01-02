select state,count(*) FROM households t1
INNER JOIN geo_view t2 ON t1.district_id=t2.district_id
group by state


select state,region,district,count(*) FROM households t1
INNER JOIN geo_view t2 ON t1.district_id=t2.district_id
group by state,region,district
order by state,region,district

select phone_number,count(*) FROM households t1
INNER JOIN geo_view t2 ON t1.district_id=t2.district_id
group by phone_number
having count(*)>1


select identity_number,count(*) FROM households t1
INNER JOIN geo_view t2 ON t1.district_id=t2.district_id
group by identity_number
having count(*)>1


select t1.household_id,CONCAT(t1.first_name,' ',t1.middle_name,' ',t1.last_name) AS name,
CONCAT(t2.first_name,' ',t2.middle_name,' ', t2.last_name) as mother
into household_member_mothers
FROM household_members t1
INNER JOIN household_members t2 ON t1.mother_serial_number=t2.serial_number AND t2.household_id=t1.household_id
ORDER BY t1.household_id

select * from household_member_mothers t1
inner join household_member_mothers t2 on t1.name=t2.name and t1.mother=t2.mother and t1.household_id<>t2.household_id

--update households set status_id=293 where id in (878,1427)

