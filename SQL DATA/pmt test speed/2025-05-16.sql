
select max(len(name)) from 
HouseholdWelfareScoreConstants

ALTER table HouseholdWelfareScoreConstants ALTER column [Name] VARCHAR(100) NOT NULL
GO
CREATE   NONCLUSTERED INDEX IX_HouseholdWelfareScoreConstants_Name   ON  HouseholdWelfareScoreConstants( [Name])  ;
GO

update t1 set t1.CRF13WelfareScore = null from   Households t1 where 

select COUNT(1) from Households where CRF13WelfareScore is  null


exec dbo.getproposedindices

 [dbo].[WelfareScoreAlgorithmCRF13v2]


select count(1) from Households where CRF13WelfareScore is not null

go
[dbo].[WelfareScoreAlgorithmCRF13v3]
        @HouseholdId = 79753
go
[dbo].[WelfareScoreAlgorithmCRF13]
        @HouseholdId = 79753

 /*
UPDATE T1 SET T1.CRF13WelfareScore = NULL   FROM Households T1 WHERE T1.CRF13WelfareScore IS NOT NULL 
GO

delete from x_CheckCalls
go 
*/