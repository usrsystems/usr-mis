UPDATE SystemCodeDetails SET code = 'LEFT_PINKY', Description = 'Left Pinky Finger' WHERE id = 2164;
UPDATE SystemCodeDetails SET code = 'LEFT_RING', Description = 'Left Ring Finger' WHERE id = 2165;
UPDATE SystemCodeDetails SET code = 'LEFT_MIDDLE', Description = 'Left Middle Finger' WHERE id = 2166;
UPDATE SystemCodeDetails SET code = 'LEFT_INDEX', Description = 'Left Index Finger' WHERE id = 2167;
UPDATE SystemCodeDetails SET code = 'LEFT_THUMB', Description = 'Left Thumb Finger' WHERE id = 2168;
UPDATE SystemCodeDetails SET code = 'RIGHT_PINKY', Description = 'Right Pinky Finger' WHERE id = 2169;
UPDATE SystemCodeDetails SET code = 'RIGHT_RING', Description = 'Right Ring Finger' WHERE id = 2170;
UPDATE SystemCodeDetails SET code = 'RIGHT_MIDDLE', Description = 'Right Middle Finger' WHERE id = 2171;
UPDATE SystemCodeDetails SET code = 'RIGHT_INDEX', Description = 'Right Index Finger' WHERE id = 2172;
UPDATE SystemCodeDetails SET code = 'RIGHT_THUMB', Description = 'Right Thumb Finger' WHERE id = 2173;

DECLARE @SystemCodeId INT;
INSERT INTO SystemCodes(Code,Description)
VALUES ('MissingFingerReasons', 'Fingerprint Missing Reasons');


SELECT @SystemCodeId = null;
SELECT @SystemCodeId = Id
from Systemcodes
where Code = 'MissingFingerReasons'
IF(@SystemCodeId IS NOT NULL)
BEGIN
    INSERT INTO SystemCodeDetails (SystemCodeId,[Code],OrderNo,[Description] )
    SELECT T1.SystemCodeId, T1.Code, T1.OrderNo, T1.[Description]
    FROM
        (
      SELECT @SystemCodeId AS SystemCodeId, 'Amputated' AS [Code],1 AS OrderNo, 'Amputated Finger' AS [Description]  
        UNION ALL
      SELECT @SystemCodeId AS SystemCodeId, 'Bandaged' AS [Code],2 AS OrderNo, 'Bandaged Finger' AS [Description] 
        UNION ALL
      SELECT @SystemCodeId AS SystemCodeId, 'Refused' AS [Code],3 AS OrderNo,'Refused to provide Finger' AS [Description]
      UNION ALL
      SELECT @SystemCodeId AS SystemCodeId, 'Injury' AS [Code],3 AS OrderNo, 'Injured Finger' AS [Description]
      UNION ALL
        SELECT @SystemCodeId AS SystemCodeId, 'Other' AS [Code],3 AS OrderNo, 'Other Reasons' AS [Description]
) T1 LEFT JOIN SystemCodeDetails T2 ON T1.Code = T2.Code AND T2.SystemCodeId = @SystemCodeId
    WHERE T2.code is null
END
