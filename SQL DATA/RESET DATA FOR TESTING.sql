DELETE FROM EnumeratorDevices

DELETE FROM DataCollectionFirmDevices

DELETE FROM DevicePositions

Update Households set DeviceId =164

Update ThirdPartyHouseholds set DeviceId =164


DELETE FROM Devices where Id != 164

Update Households set EnumeratorId =1

Update ThirdPartyHouseholds set EnumeratorId =1

Update RegistrationCentres set SupervisorId =2

Update Households set SupervisorId =2

Update ProposedMasterNames set CreatedById =1

DELETE  FROM AssignedEnumeratorHouseholds

Update ThirdPartyHouseholds set SupervisorId =2

Delete from Enumerators Where id not in (1,2)

DELETE  FROM SelfRegisteredEnumerators


DELETE  FROM SelfRegisteredPartners

DELETE  FROM HouseholdEnrolmentDetails

DELETE  FROM HouseholdEnrolments

DELETE  FROM FeedBackBenefits

DELETE  FROM FeedbackUpdateDetails

DELETE  FROM FeedbackUpdates


DELETE  FROM PartnerDocuments


DELETE  FROM PartnerProgrammes


DELETE  FROM PartnerUsers


DELETE  FROM ThirdPartySampleLocations

DELETE FROM ThirdPartyHouseholdAssets

DELETE FROM ThirdPartyHouseholdIncomes

DELETE  FROM ThirdPartyHouseholdCharacteristics

DELETE FROM ThirdPartyHouseholdMembers

DELETE  FROM ThirdPartyHouseholdServices

DELETE FROM ThirdPartyHouseholds

DELETE  FROM ThirdPartySampleDetails

DELETE FROM VariabilityCheckDetails

DELETE FROM VariabilityVariablesResults

DELETE FROM VariabilityCheckHeaders

DELETE  FROM ThirdPartySampleHeaders

DELETE  FROM DataRequestDetails

DELETE FROM DataRequestHouseholds

DELETE FROM DataRequestHouseholds

DELETE FROM DataRequestFields

DELETE FROM DataRequests

UPDATE Partners
SET Email = LEFT(con, CHARINDEX('@', Email) - 1) 
           + CAST(ABS(CHECKSUM(NEWID())) % 1000 AS VARCHAR(10)) 
           + SUBSTRING(Email, CHARINDEX('@', Email), LEN(Email))
WHERE Email LIKE '%@%';

select *
from Partners