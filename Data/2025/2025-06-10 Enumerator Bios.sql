USE USRMISV4
GO


CREATE OR ALTER PROCEDURE [dbo].[UpdateEnumeratorFingerPrints]
    @EnumeratorId INT,
    @FingerPrints NVARCHAR(MAX),
    @MissingFingerPrints NVARCHAR(MAX)
AS
BEGIN
    -- Delete fingerprints that are missing for this enumerator
    DELETE T1    FROM EnumeratorFingerPrints T1
    INNER JOIN (
        SELECT 
            EnumeratorId, FingerCode
        FROM OPENJSON(@MissingFingerPrints)
        WITH (
            EnumeratorId INT '$.EnumeratorId',
            FingerCode NVARCHAR(50) '$.FingerCode'
        )
    ) T2 ON T1.EnumeratorId = T2.EnumeratorId
    INNER JOIN SystemCodeDetailView T3 ON T2.FingerCode = T3.Code
        AND T1.FingerTypeId = T3.Id
        AND T1.EnumeratorId = @EnumeratorId

    -- Insert new fingerprints for this enumerator
    INSERT INTO EnumeratorFingerPrints (EnumeratorId, Bmp, Iso, Wsq, FingerTypeId)
    SELECT 
        T1.EnumeratorId, T1.Bmp, T1.Iso, T1.Wsq, T3.Id
    FROM (
        SELECT 
            EnumeratorId, FingerType, Bmp, Iso, Wsq FROM OPENJSON(@FingerPrints)
        WITH (
            EnumeratorId INT '$.EnumeratorId',
            FingerType NVARCHAR(50) '$.FingerType',
            Bmp NVARCHAR(128) '$.Bmp',
            Iso NVARCHAR(128) '$.Iso',
            Wsq NVARCHAR(128) '$.Wsq'
        )
    ) T1
    INNER JOIN SystemCodeDetailView T3 ON T1.FingerType = T3.Code
    WHERE T1.EnumeratorId = @EnumeratorId
END
GO
