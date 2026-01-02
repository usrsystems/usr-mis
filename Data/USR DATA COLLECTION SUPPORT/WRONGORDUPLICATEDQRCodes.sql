SELECT 
    T1.SRN,
    T1.TrackingDetailId,
    T1.FirstName,
    T1.MiddleName,
    T1.LastName,
    T1.OtherNames,
    T1.Address,
    T2.TrackingNo AS SystemAssignedTrackingNo,
    T1.WrongTrackingNumber AS WrongTrackingNumberProvidedByEnumerators
FROM Households T1
INNER JOIN RegistrationTrackingDetails T2 ON T1.TrackingDetailId = T2.Id
WHERE T1.WrongTrackingNumber IS NOT NULL

