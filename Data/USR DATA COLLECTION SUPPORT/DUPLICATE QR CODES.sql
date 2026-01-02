WITH ErrorData AS
(
    SELECT 
        CONCAT(T2.FirstName, ' ', T2.MiddleName, ' ', T2.LastName) AS SupervisorName,
        -- Extract Tracking Number (13 chars starting with BGRSTRHN)
        SUBSTRING(
            ErrorDescription,
            PATINDEX('%BGRSTRHN[0-9]%', ErrorDescription),
            13
        ) AS TrackingNumber,

        -- Extract Enumerator Number (digits immediately after 'Enumerator')
        CAST(
            SUBSTRING(
                ErrorDescription,
                PATINDEX('%Enumerator[0-9]%', ErrorDescription) + LEN('Enumerator'),
                PATINDEX('%[^0-9]%', SUBSTRING(ErrorDescription, PATINDEX('%Enumerator[0-9]%', ErrorDescription) + LEN('Enumerator'), 10) + 'X') - 1
            ) AS INT
        ) AS EnumeratorNumber
    FROM RegistrationErrorLogs T1
    INNER JOIN Enumerators T2 ON T1.EnumeratorId = T2.Id
    WHERE PATINDEX('%BGRSTRHN[0-9]%', ErrorDescription) > 0
)

SELECT 
    MAX(E.SupervisorName) AS SupervisorName,
    E.TrackingNumber,
    -- Handle NULL or empty EnumeratorName
    COALESCE(
        MAX(NULLIF(CONCAT(En.FirstName, ' ', En.MiddleName, ' ', En.LastName), '')),
        'Waiting for the App Response'
    ) AS EnumeratorName
FROM ErrorData E
LEFT JOIN Enumerators En ON En.Id = E.EnumeratorNumber
GROUP BY E.TrackingNumber
ORDER BY E.TrackingNumber;





WITH MemberStatus AS
(
    SELECT 
        M.Id AS MemberId,
        M.FirstName,
        M.LastName,
        M.MemberFingerprintConsentId,
		M.MemberConsentReasonId,
        -- Check if fingerprints exist
        CASE 
            WHEN EXISTS (SELECT 1 FROM HouseholdMemberFingerPrints F WHERE F.HouseholdMemberId = M.Id)
                THEN 1 ELSE 0
        END AS HasFingerprints,

        -- Check if missing finger records exist
        CASE 
            WHEN EXISTS (SELECT 1 FROM HouseholdMemberMissingFingerPrints MF WHERE MF.HouseholdMemberId = M.Id)
                THEN 1 ELSE 0
        END AS HasMissingFingers
    FROM HouseholdMembers M
    WHERE M.MemberFingerprintConsentId = 5
)
SELECT 
    MemberId,
    FirstName,
    LastName,
    MemberFingerprintConsentId,
	MemberConsentReasonId,
    HasFingerprints,
    HasMissingFingers,
    CASE 
        WHEN HasFingerprints = 1 AND HasMissingFingers = 0 THEN 'With Biometrics Collected'
        WHEN HasFingerprints = 1 AND HasMissingFingers = 1 THEN 'With Biometrics and Missing Fingers'
        WHEN HasFingerprints = 0 AND HasMissingFingers = 1 THEN 'Consented, Only Missing Fingers Recorded'
        WHEN HasFingerprints = 0 AND HasMissingFingers = 0 THEN 'Consented, No Fingerprints or Missing Reasons'
    END AS FingerprintStatus
FROM MemberStatus
WHERE HasMissingFingers = 0 AND HasFingerprints =0  AND MemberConsentReasonId IS NULL
ORDER BY FingerprintStatus, LastName, FirstName;

--select 44753 -39348





SELECT DISTINCT
    EnumeratorId,
    -- Extract tracking number immediately after the marker, remove Enumerator part, and remove trailing period
    CASE 
        WHEN RIGHT(TRIM(
            CASE 
                WHEN CHARINDEX('Enumerator', TRIM(
                    SUBSTRING(
                        ErrorDescription,
                        CHARINDEX(
                            'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                            ErrorDescription
                        ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.'),
                        CHARINDEX(' ', ErrorDescription + ' ', 
                            CHARINDEX(
                                'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                ErrorDescription
                            ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                        ) 
                        - (
                            CHARINDEX(
                                'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                ErrorDescription
                            ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                        )
                    )
                )) > 0
                THEN LEFT(
                    TRIM(
                        SUBSTRING(
                            ErrorDescription,
                            CHARINDEX(
                                'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                ErrorDescription
                            ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.'),
                            CHARINDEX(' ', ErrorDescription + ' ', 
                                CHARINDEX(
                                    'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                    ErrorDescription
                                ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                            ) 
                            - (
                                CHARINDEX(
                                    'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                    ErrorDescription
                                ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                            )
                        )
                    ),
                    CHARINDEX('Enumerator', TRIM(
                        SUBSTRING(
                            ErrorDescription,
                            CHARINDEX(
                                'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                ErrorDescription
                            ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.'),
                            CHARINDEX(' ', ErrorDescription + ' ', 
                                CHARINDEX(
                                    'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                    ErrorDescription
                                ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                            ) 
                            - (
                                CHARINDEX(
                                    'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                    ErrorDescription
                                ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                            )
                        )
                    )) - 1
                )
                ELSE TRIM(
                    SUBSTRING(
                        ErrorDescription,
                        CHARINDEX(
                            'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                            ErrorDescription
                        ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.'),
                        CHARINDEX(' ', ErrorDescription + ' ', 
                            CHARINDEX(
                                'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                ErrorDescription
                            ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                        ) 
                        - (
                            CHARINDEX(
                                'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                ErrorDescription
                            ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                        )
                    )
                )
            END
        ), 1) = '.'
        THEN LEFT(
            CASE 
                WHEN CHARINDEX('Enumerator', TRIM(
                    SUBSTRING(
                        ErrorDescription,
                        CHARINDEX(
                            'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                            ErrorDescription
                        ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.'),
                        CHARINDEX(' ', ErrorDescription + ' ', 
                            CHARINDEX(
                                'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                ErrorDescription
                            ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                        ) 
                        - (
                            CHARINDEX(
                                'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                ErrorDescription
                            ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                        )
                    )
                )) > 0
                THEN LEFT(
                    TRIM(
                        SUBSTRING(
                            ErrorDescription,
                            CHARINDEX(
                                'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                ErrorDescription
                            ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.'),
                            CHARINDEX(' ', ErrorDescription + ' ', 
                                CHARINDEX(
                                    'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                    ErrorDescription
                                ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                            ) 
                            - (
                                CHARINDEX(
                                    'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                    ErrorDescription
                                ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                            )
                        )
                    ),
                    CHARINDEX('Enumerator', TRIM(
                        SUBSTRING(
                            ErrorDescription,
                            CHARINDEX(
                                'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                ErrorDescription
                            ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.'),
                            CHARINDEX(' ', ErrorDescription + ' ', 
                                CHARINDEX(
                                    'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                    ErrorDescription
                                ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                            ) 
                            - (
                                CHARINDEX(
                                    'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                    ErrorDescription
                                ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                            )
                        )
                    )) - 1
                )
                ELSE TRIM(
                    SUBSTRING(
                        ErrorDescription,
                        CHARINDEX(
                            'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                            ErrorDescription
                        ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.'),
                        CHARINDEX(' ', ErrorDescription + ' ', 
                            CHARINDEX(
                                'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                ErrorDescription
                            ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                        ) 
                        - (
                            CHARINDEX(
                                'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                ErrorDescription
                            ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                        )
                    )
                )
            END
            , LEN(TRIM(
                CASE 
                    WHEN CHARINDEX('Enumerator', TRIM(
                        SUBSTRING(
                            ErrorDescription,
                            CHARINDEX(
                                'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                ErrorDescription
                            ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.'),
                            CHARINDEX(' ', ErrorDescription + ' ', 
                                CHARINDEX(
                                    'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                    ErrorDescription
                                ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                            ) 
                            - (
                                CHARINDEX(
                                    'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                    ErrorDescription
                                ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                            )
                        )
                    )) > 0
                    THEN LEFT(
                        TRIM(
                            SUBSTRING(
                                ErrorDescription,
                                CHARINDEX(
                                    'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                    ErrorDescription
                                ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.'),
                                CHARINDEX(' ', ErrorDescription + ' ', 
                                    CHARINDEX(
                                        'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                        ErrorDescription
                                    ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                                ) 
                                - (
                                    CHARINDEX(
                                        'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                        ErrorDescription
                                    ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                                )
                            )
                        ),
                        CHARINDEX('Enumerator', TRIM(
                            SUBSTRING(
                                ErrorDescription,
                                CHARINDEX(
                                    'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                    ErrorDescription
                                ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.'),
                                CHARINDEX(' ', ErrorDescription + ' ', 
                                    CHARINDEX(
                                        'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                        ErrorDescription
                                    ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                                ) 
                                - (
                                    CHARINDEX(
                                        'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                        ErrorDescription
                                    ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                                )
                            )
                        )) - 1
                    )
                    ELSE TRIM(
                        SUBSTRING(
                            ErrorDescription,
                            CHARINDEX(
                                'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                ErrorDescription
                            ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.'),
                            CHARINDEX(' ', ErrorDescription + ' ', 
                                CHARINDEX(
                                    'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                    ErrorDescription
                                ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                            ) 
                            - (
                                CHARINDEX(
                                    'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                    ErrorDescription
                                ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                            )
                        )
                    )
                END
            )) - 1)
        ELSE TRIM(
            CASE 
                WHEN CHARINDEX('Enumerator', TRIM(
                    SUBSTRING(
                        ErrorDescription,
                        CHARINDEX(
                            'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                            ErrorDescription
                        ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.'),
                        CHARINDEX(' ', ErrorDescription + ' ', 
                            CHARINDEX(
                                'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                ErrorDescription
                            ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                        ) 
                        - (
                            CHARINDEX(
                                'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                ErrorDescription
                            ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                        )
                    )
                )) > 0
                THEN LEFT(
                    TRIM(
                        SUBSTRING(
                            ErrorDescription,
                            CHARINDEX(
                                'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                ErrorDescription
                            ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.'),
                            CHARINDEX(' ', ErrorDescription + ' ', 
                                CHARINDEX(
                                    'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                    ErrorDescription
                                ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                            ) 
                            - (
                                CHARINDEX(
                                    'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                    ErrorDescription
                                ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                            )
                        )
                    ),
                    CHARINDEX('Enumerator', TRIM(
                        SUBSTRING(
                            ErrorDescription,
                            CHARINDEX(
                                'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                ErrorDescription
                            ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.'),
                            CHARINDEX(' ', ErrorDescription + ' ', 
                                CHARINDEX(
                                    'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                    ErrorDescription
                                ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                            ) 
                            - (
                                CHARINDEX(
                                    'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                    ErrorDescription
                                ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                            )
                        )
                    )) - 1
                )
                ELSE TRIM(
                    SUBSTRING(
                        ErrorDescription,
                        CHARINDEX(
                            'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                            ErrorDescription
                        ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.'),
                        CHARINDEX(' ', ErrorDescription + ' ', 
                            CHARINDEX(
                                'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                ErrorDescription
                            ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                        ) 
                        - (
                            CHARINDEX(
                                'The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.',
                                ErrorDescription
                            ) + LEN('The Tracking Number cannot be re-used to register multiple households. Please contact your supervisor for assistance.')
                        )
                    )
                )
            END
        )
    END AS TrackingNumber
FROM RegistrationErrorLogs
WHERE ErrorDescription LIKE '%The Tracking Number cannot be re-used to register multiple households%';
