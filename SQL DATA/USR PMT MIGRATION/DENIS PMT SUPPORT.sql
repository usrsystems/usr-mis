-- This script is used to export household data
SELECT *  FROM HouseholdDataView
ORDER BY HouseholdId Desc

-- This script is used to export household member data
SELECT *  FROM HouseholdMembersDataView
ORDER BY HouseholdId Desc

--- Exporting the PMT model data for the household welfare scores
SELECT T1.HouseholdId, T2.Name as IndicatorCode, T3.Description AS IndicatorDescription, T1.ConstantResult AS IndicatorValue, T4.Weight AS IndicatorWeight, T1.Score AS IndicatorScore
FROM HouseholdWelfareScores T1
INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId = T2.Id
INNER JOIN HouseholdWelfareScoreWeights T4 on T2.Id = T4.HWSConstantId
INNER JOIN SystemCodeDetailView T3 ON T2.PMTParameterId = T3.Id
ORDER BY T1.HouseholdId Desc





-- This script is used to export the data for the PMT model from the database.
SELECT DISTINCT T2.Name as IndicatorCode,T3.Description AS IndicatorDescription ,T1.Weight AS  Coefficient FROM HouseholdWelfareScoreWeights T1
INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId = T2.Id
INNER JOIN SystemCodeDetailView T3 ON T2.PMTParameterId = T3.Id
