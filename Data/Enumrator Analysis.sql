WITH x AS(
SELECT t1.username
,SUM( CASE WHEN t2.members_count=3 THEN 1 ELSE 0 END) AS "3MemberHousholds"
,SUM( CASE WHEN t2.members_count=5 THEN 1 ELSE 0 END) AS "5MemberHousholds"
,SUM( CASE WHEN t2.members_count=10 THEN 1 ELSE 0 END) AS "10MemberHousholds"
 FROM enumerators t1
INNER JOIN households t2 ON t2.enumerator_id=t1.id
WHERE t2.type_id=1 AND  t1.first_name LIKE '%RG%' --AND t1.first_name='RG_TEST_EN4'
GROUP BY t1.username)
SELECT t1.first_name,t1.middle_name,t1.last_name,x.* FROM x 
INNER JOIN enumerators t1 ON t1.username=x.username