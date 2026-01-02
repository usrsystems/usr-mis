SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER   PROCEDURE [dbo].[GetEnumeratorHouseholdSizeSummary]
 @PartnerId INT = NULL,
 @Name VARCHAR = NULL,
 @NationalIdNo INT = NULL,
 @PhoneNumber INT = NULL,
 @Username VARCHAR = NULL
AS

SELECT t2.Id,
        CONCAT(t2.FirstName, ' ', t2.MiddleName, ' ', t2.LastName) AS EnumeratorName,
        t4.Id AS PartnerId,
        t4.PartnerName,
        COUNT(t1.Id) AS TotalHouseholds,
        COUNT(t3.Id) AS TotalHouseholdMembers,
        ROUND(COUNT(t3.Id) / COUNT(t1.Id), 0) AS AverageHouseholdSize
FROM Households t1
        INNER JOIN Enumerators t2 ON t1.EnumeratorId = t2.Id
        INNER JOIN HouseholdMembers t3 ON t1.Id = t3.HouseholdId
        INNER JOIN Partners t4 ON t2.PartnerId = t4.Id
       WHERE (@PartnerId IS NULL OR t4.Id = @PartnerId)
       AND ((t2.FirstName LIKE '%@Name%' OR t2.MiddleName LIKE '%@Name%' OR t2.LastName LIKE '%@Name%') OR (@Name IS NULL))
       AND (@PhoneNumber IS NULL OR t2.PhoneNumber = @PhoneNumber)
       AND (@NationalIdNo IS NULL OR t2.IdNumber = @NationalIdNo)
       AND (@Username IS NULL OR t2.Username = @Username)
GROUP BY t2.Id, t2.FirstName, t2.MiddleName, t2.LastName, t4.Id, t4.PartnerName

GO
