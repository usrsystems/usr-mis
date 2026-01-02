
INSERT INTO Districts
           (Id
		   ,Code
           ,Name
           ,Region_Id)
    select t1.id
		   ,t1.Code
           ,t1.Name
           ,t1.Region_Id
		  FROM districts2 t1
		  left join Districts t2 on t2.Id=t1.id
		  where t2.Id is null;
		  
		  
		  INSERT INTO communities
           (Id,
		   Code
           ,Name
           ,district_Id)
    select 
	       t1.Id,
		   t1.Code
           ,t1.Name
           ,t1.district_Id
		  FROM communities2 t1
		  left join communities t2 on t2.Id=t1.id
		  where t2.Id is null;
		  
		  
		  UPDATE regions AS t1
SET name=t2.name,code=t2.code,state_id=t2.state_id
FROM regions2 t2
WHERE t1.id=t2.id;


UPDATE districts AS t1
SET name=t2.name,code=t2.code,region_id=t2.region_id
FROM districts2 t2
WHERE t1.id=t2.id;

UPDATE communities AS t1
SET name=t2.name,code=t2.code,district_id=t2.district_id
FROM communities2 t2
WHERE t1.id=t2.id;