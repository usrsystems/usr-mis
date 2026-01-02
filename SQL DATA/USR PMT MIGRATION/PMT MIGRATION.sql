
SELECT T3.Weight AS VariableCoefficient,T1.ConstantResult AS PredictorValue,T1.Score AS IndicatorScore,T2.Name AS IndipendentVariable FROM HouseholdWelfareScores T1
INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
INNER JOIN HouseholdWelfareScoreWeights T3 ON T1.HWSConstantId=T3.HWSConstantId
WHERE HouseholdId = 771118





DECLARE @HouseholdId INT;

DECLARE HouseholdCursor CURSOR FOR
SELECT Id FROM Households;

OPEN HouseholdCursor;
FETCH NEXT FROM HouseholdCursor INTO @HouseholdId;

WHILE @@FETCH_STATUS = 0
BEGIN
    EXEC WelfareScoreAlgorithmCRF13 @HouseholdId;

    FETCH NEXT FROM HouseholdCursor INTO @HouseholdId;
END

CLOSE HouseholdCursor;
DEALLOCATE HouseholdCursor;



SELECT count(1) FROM Households where CRF13WelfareScore IS NOT NULL


SELECT * FROM Households where srn='S010103428837'


SELECT T3.Weight AS VariableCoefficient, T1.ConstantResult AS PredictorValue, T1.Score AS IndicatorScore, T2.Name AS IndipendentVariable
FROM HouseholdWelfareScores T1
        INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId=T2.Id
        INNER JOIN HouseholdWelfareScoreWeights T3 ON T1.HWSConstantId=T3.HWSConstantId
WHERE HouseholdId = 771083



SELECT DISTINCT COUNT(1) FROM [SomaliaUSR].[dbo].[DroughtResponseHouseholds]

SELECT * FROM DataRequests WHERE Id =5

SELECT TOP 4 * FROM DataRequestHouseholds

select distinct  count(HouseholdId) from DataRequestHouseholds where DataRequestId =5


SELECT COUNT(1) AS Totals from DataRequestHouseholdsExportView T1
WHERE T1.DataRequestId=5 AND T1.MemberSerialNumber =1
GROUP BY T1.SerialNumber
--AND T2.SRN IS NULL

--LEFT JOIN SPDSVALIDATEDFILE T2 ON T1.SerialNumber = T2.SRN



DECLARE @HouseholdId INT;

DECLARE HouseholdCursor CURSOR FOR
SELECT  T1.Id AS HouseholdId FROM Households T1 WHERE T1.CRF13WelfareScore IS NULL ORDER BY T1.Id ASC
OFFSET     0 ROWS        
FETCH NEXT 10000 ROWS ONLY;  
OPEN HouseholdCursor;
FETCH NEXT FROM HouseholdCursor INTO @HouseholdId;

WHILE @@FETCH_STATUS = 0
BEGIN
    EXEC WelfareScoreAlgorithmCRF13 @HouseholdId;

    FETCH NEXT FROM HouseholdCursor INTO @HouseholdId;
END

CLOSE HouseholdCursor;
DEALLOCATE HouseholdCursor;