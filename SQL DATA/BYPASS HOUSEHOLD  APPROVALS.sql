DECLARE @StatusId INT;
DECLARE @HouseholdId INT;
--PASS THE ID OF THE HOUSEHOLD TO BYPASS
DECLARE @ApprovedById VARCHAR(50) ='ad24efe1-8ff8-4f4e-a752-74f76551cde8';

SELECT @StatusId =  Id
FROM SystemCodeDetailView
WHERE ParentCode = 'HRS' AND Code = 'USRH'

UPDATE Households SET
StatusId = @StatusId,
ApprovalNotes = "Approved",
ApprovedOn = GETDATE()
ApprovedById = @ApprovedById
WHERE  Id = @HouseholdId

EXEC WelfareScoreRun @HouseholdId

INSERT INTO UsrHouseholds
        (HouseholdId, WelfareScore)
SELECT t1.Id, t1.WelfareScore
FROM Households t1
        LEFT JOIN UsrHouseholds t2 ON t1.Id = t2.HouseholdId
WHERE t1.Id = @HouseholdId
        AND t2.HouseholdId IS NULL

