;WITH DuplicateGroups AS
(
    SELECT 
        HM.HouseholdId,
        CONCAT(TRIM(HM.FirstName), ' ', TRIM(HM.MiddleName), ' ', TRIM(HM.LastName)) AS FullName,
        HM.SexId,
        HM.DateOfBirth
    FROM HouseholdMembers HM
    GROUP BY 
        HM.HouseholdId,
        CONCAT(TRIM(HM.FirstName), ' ', TRIM(HM.MiddleName), ' ', TRIM(HM.LastName)),
        HM.SexId,
        HM.DateOfBirth
    HAVING COUNT(*) > 1
)
SELECT 
T2.TrackingNo AS HouseholdNumber,
    HM.HouseholdId,
    HM.Id AS MemberId,
    CONCAT(TRIM(E.FirstName), ' ', TRIM(E.MiddleName), ' ', TRIM(E.LastName)) AS EnumeratorName,
    CONCAT(TRIM(HM.FirstName), ' ', TRIM(HM.MiddleName), ' ', TRIM(HM.LastName)) AS DuplicateMemberName,
    T1.Description AS Gender,
    CONVERT(DATE, HM.DateOfBirth) AS DateOfBirth,
	GC.Community,
	H.SurveyDate,
    H.CreatedOn AS UploadedOn,
 HM.MemberUniqueId AS AppUniqueTrackingCode,
	H.MembersCount AS NoOfHouseholdMembers,
	HM.SerialNumber AS MemberSerialNumber
FROM HouseholdMembers HM
INNER JOIN Households H 
    ON HM.HouseholdId = H.Id
	INNER JOIN RegistrationTrackingDetails T2 ON H.TrackingDetailId = T2.Id
INNER JOIN Enumerators E 
    ON H.EnumeratorId = E.Id
INNER JOIN SystemCodeDetails T1 
    ON HM.SexId = T1.Id
INNER JOIN GeoViewCommunity GC ON H.CommunityId=GC.CommunityId
INNER JOIN DuplicateGroups D 
    ON D.HouseholdId = HM.HouseholdId
    AND D.FullName = CONCAT(TRIM(HM.FirstName), ' ', TRIM(HM.MiddleName), ' ', TRIM(HM.LastName))
    AND D.SexId = HM.SexId
    AND D.DateOfBirth = HM.DateOfBirth
ORDER BY 
    FullName
