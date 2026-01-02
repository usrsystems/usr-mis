use USRMISV2
go

/*
select distinct top 100  t2.Id as HouseholdMemberId,t2.HouseholdId,t1.WelfareScore into HouseholdsTemplatesTemp from Households t1
inner join HouseholdMembers t2 on t2.HouseholdId=t1.Id
inner join HouseholdMembers t3 on t3.HouseholdId=t1.Id and T2.SerialNumber=T3.MotherSerialNumber
where CommunityId=1038 and t2.IsLactatingId=6 and T2.SexId=30 order by t1.WelfareScore

-- select * from HouseholdsTemplatesTemp 

update t1 set t1.HouseholdMemberId=t2.HouseholdMemberId from MemberFingerPrints t1 
inner join HouseholdsTemplatesTemp t2 on t2.Id=t1.Id

select T3.DateOfBirth,t2.DateOfBirth,* from  MemberFingerPrints t1 
inner join HouseholdMembers t2 on t2.Id=t1.HouseholdMemberId
inner join HouseholdMembers t3 on t3.HouseholdId=t2.HouseholdId and T2.SerialNumber=T3.MotherSerialNumber


select T3.DateOfBirth,t2.DateOfBirth,* from  MemberFingerPrints t1 
inner join HouseholdMembers t2 on t2.Id=t1.HouseholdMemberId
inner join HouseholdMembers t3 on t3.HouseholdId=t2.HouseholdId and T2.SerialNumber=T3.MotherSerialNumber
*/

-- Update DateOfBirth in t3 with a random date within 15 months before today's date, where mother has fingerprint
UPDATE t3
SET t3.DateOfBirth = DATEADD(DAY, -ABS(CHECKSUM(NEWID()) % 200), GETDATE())
FROM MemberFingerPrints t1  
INNER JOIN HouseholdMembers t2 ON t2.Id = t1.HouseholdMemberId
INNER JOIN HouseholdMembers t3 ON t3.HouseholdId = t2.HouseholdId 
                               AND t2.SerialNumber = t3.MotherSerialNumber;


-- Upate members with finger print to be Lactating
UPDATE t2
SET t2.IsLactatingId=5
FROM MemberFingerPrints t1  
INNER JOIN HouseholdMembers t2 ON t2.Id = t1.HouseholdMemberId
INNER JOIN HouseholdMembers t3 ON t3.HouseholdId = t2.HouseholdId 
                               AND t2.SerialNumber = t3.MotherSerialNumber;

-- Upate members with finger print to be Pregnant
UPDATE t2
SET t2.IsPregnantId=5
FROM MemberFingerPrints t1  
INNER JOIN HouseholdMembers t2 ON t2.Id = t1.HouseholdMemberId
where t2.AgeInYears between 12 and 49 and t2.SexId=30;
 
 --update welfare to a very low value 

UPDATE h
SET h.WelfareScore = (ABS(CHECKSUM(NEWID())) % 100000) / 100000.0 * 0.165613
FROM MemberFingerPrints t1
INNER JOIN HouseholdMembers t2 ON t2.Id = t1.HouseholdMemberId
INNER JOIN households h ON h.Id = t2.HouseholdId;







SELECT top 100 *,T2.Community FROM Households t1
INNER JOIN GeoViewCommunity t2 on t1.CommunityId = t2.CommunityId
WHERE t2.Community LIKE '%BUQ-DHEER%'

SELECT TOP 20 * FROM HouseholdMembers where HouseholdId IN (
668528
,668556
,668651
,668845
,668853
,669029
,669071
,669091
,669152
,669164
,669229
,669304) ORDER BY NEWID()

SELECT * FROM MemberFingerPrints --left -2114, right -2115


select * from SystemCodeDetails where SystemCodeId =116

--ADE
-- INSERT INTO MemberFingerPrints (HouseholdMemberId, FingerPrintJPEGImage, FingerPrintTemplate, FingerPrintWSQImage, HandTypeId, FingerTypeId)
-- SELECT 383518,'Ade-Left-Pinky.jpg','Ade-Left-Pinky.jpg','Ade-Left-Pinky.jpg',2114,2104
-- UNION
-- SELECT 460770,'Ade-Left-Ring.jpg','Ade-Left-Ring.jpg','Ade-Left-Ring.jpg',2114,2105
-- UNION
-- SELECT 494146,'Ade-Left-Middle.jpg','Ade-Left-Middle.jpg','Ade-Left-Middle.jpg',2114,2106
-- UNION
-- SELECT 433569,'Ade-Left-Index.jpg','Ade-Left-Index.jpg','Ade-Left-Index.jpg',2114,2107
-- UNION
-- SELECT 316782,'Ade-Left-Thumb.jpg','Ade-Left-Thumb.jpg','Ade-Left-Thumb.jpg',2114,2108
-- UNION
-- SELECT 375854,'Ade-Right-Pinky.jpg','Ade-Right-Pinky.jpg','Ade-Right-Pinky.jpg',2115,2104
-- UNION
-- SELECT 476557,'Ade-Right-Ring.jpg','Ade-Right-Ring.jpg','Ade-Right-Ring.jpg',2115,2105
-- UNION
-- SELECT 298852,'Ade-Right-Middle.jpg','Ade-Right-Middle.jpg','Ade-Right-Middle.jpg',2115,2106
-- UNION
-- SELECT 450914,'Ade-Right-Index.jpg','Ade-Right-Index.jpg','Ade-Right-Index.jpg',2115,2107
-- UNION
-- SELECT 437397,'Ade-Right-Thumb.jpg','Ade-Right-Thumb.jpg','Ade-Right-Thumb.jpg',2115,2108



select *
from SystemCodeDetails
where SystemCodeId =116

--Yonis
-- INSERT INTO MemberFingerPrints (HouseholdMemberId, FingerPrintJPEGImage, FingerPrintTemplate, FingerPrintWSQImage, HandTypeId, FingerTypeId)
-- SELECT 356127,'Yonis-right-pink.jpg','Yonis-right-pink.jpg','Yonis-right-pink.jpg',2115,2104
-- UNION
-- SELECT 490231,'Yonis-right-ring.jpg','Yonis-right-ring.jpg','Yonis-right-ring.jpg',2115,2105
-- UNION
-- SELECT 457410,'Yonis-right-middle.jpg','Yonis-right-middle.jpg','Yonis-right-middle.jpg',2115,2106
-- UNION
-- SELECT 531729,'Yonis-right-index.jpg','Yonis-right-index.jpg','Yonis-right-index.jpg',2115,2107
-- UNION
-- SELECT 336506,'Yonis-right-thumb.jpg','Yonis-right-thumb.jpg','Yonis-right-thumb.jpg',2115,2108
-- UNION
-- SELECT 473753,'Yonis-left-pink.jpg','Yonis-left-pink.jpg','Yonis-left-pink.jpg',2114,2104
-- UNION
-- SELECT 432759,'Yonis-left-ring.jpg','Yonis-left-ring.jpg','Yonis-left-ring.jpg',2114,2105
-- UNION
-- SELECT 350533,'Yonis-left-middle.jpg','Yonis-left-middle.jpg','Yonis-left-middle.jpg',2114,2106
-- UNION
-- SELECT 355896,'Yonis-left-index.jpg','Yonis-left-index.jpg','Yonis-left-index.jpg',2114,2107
-- UNION
-- SELECT 460556,'Yonis-left-thumb.jpg','Yonis-left-thumb.jpg','Yonis-left-thumb.jpg',2114,2108



--MOHAMED
-- INSERT INTO MemberFingerPrints (HouseholdMemberId, FingerPrintJPEGImage, FingerPrintTemplate, FingerPrintWSQImage, HandTypeId, FingerTypeId)
-- SELECT 1632395,'Mo-Left-Ring.jpg','Mo-Left-Ring.jpg','Mo-Left-Ring.jpg',2114,2105
-- UNION
-- SELECT 2054066,'Mo-Left-Middle.jpg','Mo-Left-Middle.jpg','Mo-Left-Middle.jpg',2114,2106
-- UNION
-- SELECT 1959714,'Mo-Left-Index.jpg','Mo-Left-Index.jpg','Mo-Left-Index.jpg',2114,2107
-- UNION
-- SELECT 1559365,'Mo-Left-Pinky.jpg','Mo-Left-Pinky.jpg','Mo-Left-Pinky.jpg',2114,2104
-- UNION
-- SELECT 2132489,'Mo-left-thumb.jpg','Mo-left-thumb.jpg','Mo-left-thumb.jpg',2114,2108
-- UNION
-- SELECT 2120443,'Mo-right-ring.jpg','Mo-right-ring.jpg','Mo-right-ring.jpg',2115,2105
-- UNION
-- SELECT 2041710,'Mo-right-middle.jpg','Mo-right-middle.jpg','Mo-right-middle.jpg',2115,2106
-- UNION
-- SELECT 1881253,'Mo-right-index.jpg','Mo-right-index.jpg','Mo-right-index.jpg',2115,2107
-- UNION
-- SELECT 2048033,'Mo-right-pink.jpg','Mo-right-pink.jpg','Mo-right-pink.jpg',2115,2104
-- UNION
-- SELECT 1505348,'Mo-right-thumb.jpg','Mo-right-thumb.jpg','Mo-right-thumb.jpg',2115,2108




-- Update DateOfBirth in t3 with a random date within 15 months before today's date, where mother has fingerprint
UPDATE t3
SET t3.DateOfBirth = DATEADD(DAY, -ABS(CHECKSUM(NEWID()) % 200), GETDATE())
FROM MemberFingerPrints t1
        INNER JOIN HouseholdMembers t2 ON t2.Id = t1.HouseholdMemberId
        INNER JOIN HouseholdMembers t3 ON t3.HouseholdId = t2.HouseholdId
                AND t2.SerialNumber = t3.MotherSerialNumber;


-- Upate members with finger print to be Lactating
UPDATE t2
SET t2.IsLactatingId=5
FROM MemberFingerPrints t1
        INNER JOIN HouseholdMembers t2 ON t2.Id = t1.HouseholdMemberId
        INNER JOIN HouseholdMembers t3 ON t3.HouseholdId = t2.HouseholdId
                AND t2.SerialNumber = t3.MotherSerialNumber;


-- Upate members with finger print to be Pregnant
UPDATE t2
SET t2.IsPregnantId=5
FROM MemberFingerPrints t1
        INNER JOIN HouseholdMembers t2 ON t2.Id = t1.HouseholdMemberId
where t2.AgeInYears between 12 and 49 and t2.SexId=30;



--update welfare to a very low value 

UPDATE h
SET h.WelfareScore = (ABS(CHECKSUM(NEWID())) % 100000) / 100000.0 * 0.165613
FROM MemberFingerPrints t1
        INNER JOIN HouseholdMembers t2 ON t2.Id = t1.HouseholdMemberId
        INNER JOIN households h ON h.Id = t2.HouseholdId;


-- Upate members with finger print who are Pregnant to female
        UPDATE t2
SET t2.SexId=30
FROM MemberFingerPrints t1
        INNER JOIN HouseholdMembers t2 ON t2.Id = t1.HouseholdMemberId
where  t2.SexId =28  AND  t2.IsPregnantId=5;



SELECT * FROM MemberFingerPrints