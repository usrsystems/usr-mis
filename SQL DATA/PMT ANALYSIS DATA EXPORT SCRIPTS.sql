
--PLEASE NOTE: This script is used to export data from the USR database. 
--The data is exported in a specific format for further analysis and reporting.

--EXECUTE THE SCRIPT IN THE ORDER GIVEN BELOW AND HAVE THEM ON SEPRATE EXCEL SHEETS


-- This script is used to export USR Household Data
SELECT *  FROM HouseholdDataView ORDER BY HouseholdId Desc


-- This script is used to export USR Household Member Data
SELECT *  FROM HouseholdMembersDataView ORDER BY HouseholdId Desc


--- Exporting Household Individual Indicator Scores with their weights,Indicator Codes and Indicator Descriptions,Indicator Values
SELECT T1.HouseholdId, T2.Name as IndicatorCode, T3.Description AS IndicatorDescription, T1.ConstantResult AS IndicatorValue, T4.Weight AS IndicatorWeight, T1.Score AS IndicatorScore
FROM HouseholdWelfareScores T1
INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId = T2.Id
INNER JOIN HouseholdWelfareScoreWeights T4 on T2.Id = T4.HWSConstantId
INNER JOIN SystemCodeDetailView T3 ON T2.PMTParameterId = T3.Id
ORDER BY T1.HouseholdId Desc




-- This script is used to export PMT Algorithm Variables with their weights
SELECT DISTINCT T2.Name as IndicatorCode, T3.Description AS IndicatorDescription , T1.Weight AS  Coefficient
FROM HouseholdWelfareScoreWeights T1
INNER JOIN HouseholdWelfareScoreConstants T2 ON T1.HWSConstantId = T2.Id
INNER JOIN SystemCodeDetailView T3 ON T2.PMTParameterId = T3.Id


-- This script is used to export Community Data with their categories
Select T2.State,T2.Region,T2.District,T2.DistrictId,T1.Name AS CommunityName,T1.Id AS CommunityId,T3.[Description] AS CommunityCategory From Communities T1
INNER JOIN GEOVIEW T2 ON T1.DistrictId = T2.DistrictId
LEFT JOIN SystemCodeDetailView T3 ON T1.DesignationId = T3.Id