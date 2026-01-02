USE USRMISLIVE

---Households
SET IDENTITY_INSERT USRMISLIVE.DBO.Households ON;
INSERT INTO USRMISLIVE.dbo.Households(Id,Srn,RegistrationPeriodId,RegistrationCentreId,DistrictId,CommunityId,IdentityTypeId,OtherIdentityType,ApplicantId,IdentityNumber,FirstName,MiddleName,LastName,OtherNames,IsApplicantHeadId,PhoneNumber,PhoneOwnershipId,OtherPhoneNumber,Address,GpsLongitude,GpsLatitude,SurveyConsentedId,SurveyLocation,SurveyDate,IsActive,StatusId,RejectionReasonId,OtherRejectionReason,ApprovalNotes,EnumeratorComments,SupervisorComments,EnumeratorId,TypeId,MembersCount,FailedCount,RegistrationTimeSpan,Consent,ConsentWithdrawn,ConsentWithdrawnOn,IdentificationPhoto,WelfareScore,RefId,ScopeHouseholdId,DuplicateReasonId,IsApplicantHHMemberId,ApplicantRelationshipId,HasAlternatePhoneId,AlternatePhoneOwnershipId,ResideInCommunityId,CommunityResidenceDurationId,ProgrammeRecipientType,ScopeId,PmtCategoryId,CreatedOn,CreatedById,ModifiedOn,ModifiedById,ApprovedOn,ApprovedById,AppBuild,AppVersion,DeviceId,SupervisedOn,SupervisorId,CRFVersion,Phase,GpsAltitude)
SELECT  Id, Srn, RegistrationPeriodId, RegistrationCentreId, DistrictId, CommunityId, CASE WHEN IdentityTypeId IS NOT NULL THEN 1 END, CASE WHEN OtherIdentityType IS NOT NULL THEN 1 END, ApplicantId, IdentityNumber, FirstName, MiddleName, LastName, OtherNames, CASE WHEN IsApplicantHeadId IS NOT NULL THEN 1 END, PhoneNumber, CASE WHEN PhoneOwnershipId IS NOT NULL THEN 1 END, OtherPhoneNumber, Address, GpsLongitude, GpsLatitude, CASE WHEN SurveyConsentedId IS NOT NULL THEN 1 END, SurveyLocation, SurveyDate, IsActive,StatusId, RejectionReasonId, OtherRejectionReason, ApprovalNotes, EnumeratorComments, SupervisorComments, EnumeratorId, TypeId, MembersCount, FailedCount, RegistrationTimeSpan, Consent, ConsentWithdrawn, ConsentWithdrawnOn, IdentificationPhoto, WelfareScore, RefId, ScopeHouseholdId, DuplicateReasonId, CASE WHEN IsApplicantHHMemberId IS NOT NULL THEN 1 END, CASE WHEN ApplicantRelationship IS NOT NULL THEN 1 END, CASE WHEN HasAlternatePhoneId IS NOT NULL THEN 1 END, CASE WHEN AlternatePhoneOwnershipId IS NOT NULL THEN 1 END, CASE WHEN ResideInCommunityId IS NOT NULL THEN 1 END, CASE WHEN CommunityResidenceDurationId IS NOT NULL THEN 1 END, ProgrammeRecipientType, ScopeId, CASE WHEN PmtCategoryId IS NOT NULL THEN 1 END, CreatedOn, CreatedById, ModifiedOn, ModifiedById, ApprovedOn, ApprovedById, AppBuild, AppVersion, DeviceId, SupervisedOn, SupervisorId, CRFVersion, Phase, GpsAltitude
FROM SomaliaUSR.dbo.Households
SET IDENTITY_INSERT USRMISLIVE.DBO.Households OFF; 
go


UPDATE T1 SET T1.IdentityTypeId = T4.Id FROM Households T1
INNER JOIN SomaliaUSR.DBO.Households T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.IdentityTypeId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('National ID') THEN 'National ID' 
WHEN T3.Code IN ('Passport') THEN 'Passport' 
WHEN T3.Code IN ('Birth certificate') THEN 'BirthCertificate' 
WHEN T3.Code IN ('DL') THEN 'DL' 
WHEN T3.Code IN ('None') THEN 'NONE' 
WHEN T3.Code IN ('Other') THEN 'NONE' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='IDType'





UPDATE T1 SET T1.IsApplicantHeadId = T4.Id FROM Households T1
INNER JOIN SomaliaUSR.DBO.Households T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.IsApplicantHeadId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'


UPDATE T1 SET T1.PhoneOwnershipId = T4.Id FROM Households T1
INNER JOIN SomaliaUSR.DBO.Households T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.PhoneOwnershipId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('1') THEN 'ApplicantOwned' 
WHEN T3.Code IN ('2') THEN 'MemberOwned'
WHEN T3.Code IN ('3') THEN 'OutsidePersonOwned'  
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='PhoneOwnership'


UPDATE T1 SET T1.SurveyConsentedId = T4.Id FROM Households T1
INNER JOIN SomaliaUSR.DBO.Households T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.SurveyConsentedId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'


UPDATE T1 SET T1.IsApplicantHHMemberId = T4.Id FROM Households T1
INNER JOIN SomaliaUSR.DBO.Households T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.IsApplicantHHMemberId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'



UPDATE T1 SET T1.ApplicantRelationshipId = T4.Id FROM Households T1
INNER JOIN SomaliaUSR.DBO.Households T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.ApplicantRelationship = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('CAREGIVER') THEN 'CAREGIVER' 
WHEN T3.Code IN ('Other') THEN 'Other' 
WHEN T3.Code NOT IN ('CAREGIVER','Other') THEN 'Other' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='APPLICANTRELATIONSHIP'


UPDATE T1 SET T1.HasAlternatePhoneId = T4.Id FROM Households T1
INNER JOIN SomaliaUSR.DBO.Households T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.HasAlternatePhoneId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'


UPDATE T1 SET T1.AlternatePhoneOwnershipId = T4.Id FROM Households T1
INNER JOIN SomaliaUSR.DBO.Households T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.AlternatePhoneOwnershipId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('1') THEN 'ApplicantOwned' 
WHEN T3.Code IN ('2') THEN 'MemberOwned' 
WHEN T3.Code IN ('3') THEN 'OutsidePersonOwned' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='PhoneOwnership'



UPDATE T1 SET T1.ResideInCommunityId = T4.Id FROM Households T1
INNER JOIN SomaliaUSR.DBO.Households T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.ResideInCommunityId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'


UPDATE T1 SET T1.CommunityResidenceDurationId = T4.Id FROM Households T1
INNER JOIN SomaliaUSR.DBO.Households T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.CommunityResidenceDurationId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('One to three months') THEN 'OneToThreeMonths' 
WHEN T3.Code IN ('Three to six months') THEN 'ThreeToSixMonths' 
WHEN T3.Code IN ('Six months to 12 months') THEN 'SixMonthsTo12Months' 
WHEN T3.Code IN ('Over 12 months') THEN 'Over12months' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='CommunityResidenceDuration'

UPDATE T1 SET T1.PmtCategoryId = T4.Id FROM Households T1
INNER JOIN SomaliaUSR.DBO.Households T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.PmtCategoryId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Urban') THEN 'Urban' 
WHEN T3.Code IN ('Rural') THEN 'Rural' 
WHEN T3.Code IN ('Idp') THEN 'Idp' 
WHEN T3.Code IN ('Nomad') THEN 'Nomad' 
WHEN T3.Code IN ('National') THEN 'National' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='PMTRegionModel'




INSERT INTO USRMISLIVE.DBO.HouseholdCharacteristics(HouseholdId,HouseTypeId,HouseTypeOther,HouseOwnershipId,HouseOwnershipOther,IsNomadHouseholdId,IsIdpHouseholdId,IsLivingInIdpCampId,IsNonIdpLivingAroundCampId,IsHouseholdReturneeId,OriginStateId,OriginDistrictId,IdpCampId,ReturneeFromId,ReturneeStateId,ReturneeDistrictId,ReturneeCountryId,OtherReturneeCountry,IsRefugeeId,RefugeeCountryId,OtherRefugeeCountry,ChangeLivingArrangementId,WaterSourceId,WaterSourceOther,WaterSourceTimeId,ElectricitySourceId,ElectricitySourceOther,EnergySourceId,EnergySourceOther,HasToiletFacilityOther,ToiletId,ToiletOther,IsToiletFacilitySharedOtherId,ToiletFacilitySharedBy,NumberOfRooms,RoofMaterialId,RoofOther,FloorMaterialId,FloorOther,HasLandAccessId,TotalPlotsArea,UnitOfMeasureId,LandOwnershipId,LandOwnershipOther,HasNonAgriculturalLandId,NonAgriculturalLandTotalPlotsArea,NonAgriculturalLandUnitOfMeasureId,HasRealEstateId,HouseHoldRaiseLivestockId,MainIncomeSourceId,OtherIncomeSources,HeadOnLivestockMonthsAway,AnyMemberFishId)
SELECT  HouseholdId, CASE WHEN HouseTypeId IS NOT NULL THEN 1 END, CASE WHEN HouseTypeOther IS NOT NULL THEN 1 END,CASE WHEN HouseOwnershipId IS NOT NULL THEN 1 END, CASE WHEN HouseOwnershipOther IS NOT NULL THEN 1 END, CASE WHEN IsNomadHouseholdId IS NOT NULL THEN 1 END,CASE WHEN  IsIdpHouseholdId IS NOT NULL THEN 1 END, CASE WHEN IsLivingInIdpCampId IS NOT NULL THEN 1 END, CASE WHEN IsNonIdpLivingAroundCampId IS NOT NULL THEN 1 END ,CASE WHEN IsHouseholdReturneeId IS NOT NULL THEN 1 END, OriginStateId , OriginDistrictId , CASE WHEN IdpCampId IS NOT NULL THEN 1 END, CASE WHEN ReturneeFromId IS NOT NULL THEN 1 END,  ReturneeStateId, ReturneeDistrictId, CASE WHEN ReturneeCountryId IS NOT NULL THEN 1 END, OtherReturneeCountry,CASE WHEN  IsRefugeeId IS NOT NULL THEN 1 END, CASE WHEN RefugeeCountryId IS NOT NULL THEN 1 END, OtherRefugeeCountry,CASE WHEN ChangeLivingArrangementId IS NOT NULL THEN 1 END, CASE WHEN WaterSourceId IS NOT NULL THEN 1 END, WaterSourceOther, CASE WHEN WaterSourceTimeId IS NOT NULL THEN 1 END, CASE WHEN ElectricitySourceId IS NOT NULL THEN 1 END, ElectricitySourceOther,CASE WHEN EnergySourceId IS NOT NULL THEN 1 END, EnergySourceOther, HasToiletFacilityOther,CASE WHEN ToiletId IS NOT NULL THEN 1 END, ToiletOther, CASE WHEN IsToiletFacilitySharedOtherId IS NOT NULL THEN 1 END, ToiletFacilitySharedBy, NumberOfRooms, CASE WHEN RoofMaterialId IS NOT NULL THEN 1 END, RoofOther, CASE WHEN FloorMaterialId IS NOT NULL THEN 1 END, FloorOther,CASE WHEN HasLandAccessId IS NOT NULL THEN 1 END, TotalPlotsArea, CASE WHEN UnitOfMeasureId IS NOT NULL THEN 1 END,CASE WHEN LandOwnershipId IS NOT NULL THEN 1 END, LandOwnershipOther,CASE WHEN HasNonAgriculturalLandId IS NOT NULL THEN 1 END, NonAgriculturalLandTotalPlotsArea,CASE WHEN NonAgriculturalLandUnitOfMeasureId IS NOT NULL THEN 1 END, CASE WHEN HasRealEstateId IS NOT NULL THEN 1 END, CASE WHEN HouseHoldRaiseLivestockId IS NOT NULL THEN 1 END, CASE WHEN MainIncomeSourceId IS NOT NULL THEN 1 END, OtherIncomeSources, HeadOnLivestockMonthsAway, CASE WHEN AnyMemberFishId IS NOT NULL THEN 1 END
FROM SomaliaUSR.dbo.HouseholdCharacteristics

UPDATE T1 SET T1.HouseTypeId = T4.Id,T1.HouseTypeOther= CASE WHEN T4.Code='Other' THEN T3.[Description] END FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.HouseTypeId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Separated house') THEN 'Villa' 
WHEN T3.Code IN ('Apartment') THEN 'Apartment' 
WHEN T3.Code IN ('Shared apartment','Shared house') THEN 'Room' 
WHEN T3.Code IN ('Tent') THEN 'Tent' 
WHEN T3.Code IN ('Homeless') THEN 'Homeless'
WHEN T3.Code NOT IN('Separated house','Apartment','Shared apartment','Shared house','Tent','Homeless') THEN 'Other' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='HouseTypes'


UPDATE T1 SET T1.HouseOwnershipId = T4.Id FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.HouseOwnershipId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Own') THEN 'Own' 
WHEN T3.Code IN ('Rent') THEN 'Rent' 
WHEN T3.Code IN ('Part of work','Provided by relative/friend') THEN 'StayAuthorized' 
WHEN T3.Code IN ('Temporary shelter','Squatting','Other') THEN 'StayUnAuthorized' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='HouseOwnership'


UPDATE T1 SET T1.IsNomadHouseholdId = T4.Id FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.IsNomadHouseholdId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'



UPDATE T1 SET T1.IsIdpHouseholdId = T4.Id FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.IsIdpHouseholdId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'



UPDATE T1 SET T1.IsLivingInIdpCampId = T4.Id FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.IsLivingInIdpCampId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'


UPDATE T1 SET T1.IsNonIdpLivingAroundCampId = T4.Id FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.IsNonIdpLivingAroundCampId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'


UPDATE T1 SET T1.IsHouseholdReturneeId = T4.Id FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.IsHouseholdReturneeId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'



UPDATE T1 SET T1.IdpCampId = T4.Id FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.IdpCampId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON T3.Code = T4.Code AND T4.ParentCode='PMTRegionMapping'


UPDATE T1 SET T1.ReturneeFromId = T4.Id FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.ReturneeFromId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON T3.Code = T4.Code AND T4.ParentCode='ReturneeFrom'


UPDATE T1 SET T1.ReturneeCountryId = T4.Id FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.ReturneeCountryId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON T3.Code = T4.Code AND T4.ParentCode='ReturneeCountry'


UPDATE T1 SET T1.IsRefugeeId = T4.Id FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.IsRefugeeId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'


UPDATE T1 SET T1.RefugeeCountryId = T4.Id FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.RefugeeCountryId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON T3.Code = T4.Code AND T4.ParentCode='RefugeeCountry'



UPDATE T1 SET T1.ChangeLivingArrangementId = T4.Id FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.ChangeLivingArrangementId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'


UPDATE T1 SET T1.WaterSourceId = T4.Id FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.WaterSourceId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Piped water into the home') THEN 'PipedWaterHome' 
WHEN T3.Code IN ('Piped water into compound') THEN 'PipedWaterCompound' 
WHEN T3.Code IN ('Public tap') THEN 'Public tap' 
WHEN T3.Code IN ('Tubewell / borehole') THEN 'Tubewell / borehole' 
WHEN T3.Code IN ('Protected dug well') THEN 'Protected dug well' 
WHEN T3.Code IN ('Spring') THEN 'UnprotectedDugWell' 
WHEN T3.Code IN ('Water catchment') THEN 'Water catchment' 
WHEN T3.Code IN ('Rainwater collection') THEN 'Rainwater collection' 
WHEN T3.Code IN ('Donkey carts / carts with small tank or drum') THEN 'CartWithSmallTank' 
WHEN T3.Code IN ('Tanker-truck') THEN 'Tanker-truck'
WHEN T3.Code IN ('Surface water') THEN 'Surface water'
WHEN T3.Code IN ('Protected spring') THEN 'Protected spring'
WHEN T3.Code IN ('Bottled water') THEN 'Bottled water'
WHEN T3.Code IN ('River') THEN 'NaturalWaterSource'
WHEN T3.Code IN ('Other') THEN 'Other'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='WaterSource'




UPDATE T1 SET T1.WaterSourceTimeId = T4.Id FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.WaterSourceTimeId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Less than 30 mins') THEN 'Less than 30 mins' 
WHEN T3.Code IN ('30 mins to 1 hour') THEN '30 mins to 1 hour' 
WHEN T3.Code IN ('1.5 hours to 2 hours') THEN '1.5 hours to 2 hours' 
WHEN T3.Code IN ('more than 2 hours') THEN 'more than 2 hours' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='WaterSourceTime'


UPDATE T1 SET T1.ElectricitySourceId = T4.Id,
T1.ElectricitySourceOther
= CASE 
    WHEN T4.Code = 'Other' THEN T3.[Description] 
    ELSE T1.ElectricitySourceOther
END FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.ElectricitySourceId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Connection to a mini-grid or grid') THEN 'GridConnectionFromPrivateCompany' 
WHEN T3.Code IN ('Diesel/petrol generator') THEN 'Generator' 
WHEN T3.Code IN ('Solar Home System','Solar Lantern/Lighting System') THEN 'SolaHomeSystem' 
WHEN T3.Code IN ('Rechargeable Battery') THEN 'RechargeableBattery' 
WHEN T3.Code IN ('Other') THEN 'Other' 
WHEN T3.Code IN ('Dry-cell battery flashlight','Open wick lamp','Candle','Hurricane lamp with glass cover','Pressurized mantle lamp','Firewood','Biogas/natural gas') THEN 'Other'
WHEN T3.Code IN ('None/no lighting') THEN 'NoElectricity' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='Electricity source'



UPDATE T1 SET T1.EnergySourceId = T4.Id,
T1.EnergySourceOther
= CASE 
    WHEN T4.Code = 'Other' THEN T3.[Description] 
    ELSE T1.EnergySourceOther
END FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.EnergySourceId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Wood') THEN 'Wood' 
WHEN T3.Code IN ('Gas','Biogas') THEN 'Gas' 
WHEN T3.Code IN ('Electricity') THEN 'Electricity' 
WHEN T3.Code IN ('Solar') THEN 'Solar' 
WHEN T3.Code IN ('Other') THEN 'Other' 
WHEN T3.Code IN ('Animal Waste/Dung') THEN 'AnimalDung'
WHEN T3.Code IN ('Charcoal') THEN 'Charcoal' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='CES'


UPDATE T1 SET T1.ToiletId = T4.Id,
T1.ToiletOther
= CASE 
    WHEN T4.Code = 'Other' THEN T3.[Description] 
    ELSE T1.ToiletOther
END FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.ToiletId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Flush/pour toilet') THEN 'Flush/pour toilet' 
WHEN T3.Code IN ('Non-flush/pour toilet latrine (VIP or slab)') THEN 'Non-flush/pour toilet latrine (VIP or slab)' 
WHEN T3.Code IN ('Pit latrine') THEN 'PitLatrine' 
WHEN T3.Code IN ('Shared toilet') THEN 'NeighbourToilet' 
WHEN T3.Code IN ('Other') THEN 'Other' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='Toilet Type'





UPDATE T1 SET T1.IsToiletFacilitySharedOtherId = T4.Id
 FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.IsToiletFacilitySharedOtherId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'



UPDATE T1 SET T1.RoofMaterialId = T4.Id,
T1.RoofOther
= CASE 
    WHEN T4.Code = 'Other' THEN T3.[Description] 
    ELSE T1.RoofOther
END FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.RoofMaterialId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Metal Sheets') THEN 'MetalSheets' 
WHEN T3.Code IN ('Tiles') THEN 'Tiles' 
WHEN T3.Code IN ('Harar (Somali traditional)','Raar') THEN 'Grass' 
WHEN T3.Code IN ('Wood') THEN 'Wood' 
WHEN T3.Code IN ('Plastic sheet or cloth') THEN 'Plastic' 
WHEN T3.Code IN ('Concrete (usually in abandoned building with no walls or roof)') THEN 'Concrete' 
WHEN T3.Code IN ('Other') THEN 'Other' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='RoofMaterial'



UPDATE T1 SET T1.FloorMaterialId = T4.Id,
T1.FloorOther
= CASE 
    WHEN T4.Code = 'Other' THEN T3.[Description] 
    ELSE T1.FloorOther
END FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.FloorMaterialId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Cement/Concrete') THEN 'Cement/Concrete' 
WHEN T3.Code IN ('Tiles (ceramic)') THEN 'Tiles (ceramic)' 
WHEN T3.Code IN ('Harar (Somali traditional)','Raar') THEN 'Grass' 
WHEN T3.Code IN ('Mud/Sand') THEN 'Mud/Sand' 
WHEN T3.Code IN ('Wood') THEN 'Wood' 
WHEN T3.Code IN ('Other') THEN 'Other' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='FloorMaterial'


UPDATE T1 SET T1.HasLandAccessId = T4.Id FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.HasLandAccessId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'



UPDATE T1 SET T1.UnitOfMeasureId = T4.Id FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.UnitOfMeasureId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Kirat') THEN 'Kirat' 
WHEN T3.Code IN ('Feddan') THEN 'Feddan' 
WHEN T3.Code IN ('Jibaal') THEN 'Jibaal'
WHEN T3.Code IN ('Darab/Acre') THEN 'Darab/Acre'  
WHEN T3.Code IN ('Tacab') THEN 'Tacab'  
WHEN T3.Code IN ('Square meters') THEN 'Square meters' 
WHEN T3.Code IN ('Hectare') THEN 'Hectare' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='UnitOfMeasure'



UPDATE T1 SET T1.LandOwnershipId = T4.Id,
T1.LandOwnershipOther
= CASE 
    WHEN T4.Code = 'Other' THEN T3.[Description] 
    ELSE T1.LandOwnershipOther  
END
 FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.LandOwnershipId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Owned') THEN 'Owned' 
WHEN T3.Code IN ('Rented') THEN 'Rented' 
WHEN T3.Code IN ('Provided for free') THEN 'Provided for free'
WHEN T3.Code IN ('Community land') THEN 'Community land'  
WHEN T3.Code IN ('Government-owned land') THEN 'Government-owned land'  
WHEN T3.Code IN ('Other') THEN 'Other' 
WHEN T3.Code IN ('Provided by UN/NGOs') THEN 'Provided by UN/NGOs' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='Land tenure status'


UPDATE T1 SET T1.HasNonAgriculturalLandId = T4.Id
 FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.HasNonAgriculturalLandId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'


UPDATE T1 SET T1.NonAgriculturalLandUnitOfMeasureId = T4.Id FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.NonAgriculturalLandUnitOfMeasureId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Kirat') THEN 'Kirat' 
WHEN T3.Code IN ('Feddan') THEN 'Feddan' 
WHEN T3.Code IN ('Jibaal') THEN 'Jibaal'
WHEN T3.Code IN ('Darab/Acre') THEN 'Darab/Acre'  
WHEN T3.Code IN ('Tacab') THEN 'Tacab'  
WHEN T3.Code IN ('Square meters') THEN 'Square meters' 
WHEN T3.Code IN ('Hectare') THEN 'Hectare' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='UnitOfMeasure'


UPDATE T1 SET T1.HasRealEstateId = T4.Id FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.HasRealEstateId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'



UPDATE T1 SET T1.HouseHoldRaiseLivestockId = T4.Id FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.HouseHoldRaiseLivestockId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'


UPDATE T1 SET T1.AnyMemberFishId = T4.Id FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.AnyMemberFishId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'


UPDATE T1 SET T1.MainIncomeSourceId = T4.Id FROM HouseholdCharacteristics T1
INNER JOIN SomaliaUSR.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.MainIncomeSourceId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Wage/salary labor') THEN 'Wage/salary labor' 
WHEN T3.Code IN ('Remittances') THEN 'Remittances' 
WHEN T3.Code IN ('Remittances from within the country') THEN 'Remittances from within the country' 
WHEN T3.Code IN ('Savings other investments') THEN 'MoneyInKindSupport' 
WHEN T3.Code IN ('Revenues from sales of assets') THEN 'SavingOtherInvestments' 
WHEN T3.Code IN ('Small family business') THEN 'Small family business' 
WHEN T3.Code IN ('Agriculture, fishing, hunting and animal husbandry') THEN 'Small family business' 
WHEN T3.Code IN ('Trade') THEN 'AgricultureFishing' 
WHEN T3.Code IN ('Public safety net/social assistance') THEN 'Trade' 
WHEN T3.Code IN ('Formal pension') THEN 'PublicSafety' 
WHEN T3.Code IN ('Humanitarian aid') THEN 'FormalPension' 
WHEN T3.Code IN ('Charity (Zakat, Sadaqa)') THEN 'HumanitarianAid' 
WHEN T3.Code IN ('Other') THEN 'Charity' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='Sources of income'



--HouseholdMembers
SET IDENTITY_INSERT USRMISLIVE.DBO.HouseholdMembers ON;
INSERT INTO USRMISLIVE.DBO.HouseholdMembers(Id,HouseholdId,SerialNumber,IdentityNumber,IdentityTypeId,OtherIdentityType,OtherIdentityNumber,FirstName,MiddleName,LastName,OtherNames,MotherFirstName,MotherMiddleName,MotherLastName,MotherOtherNames,SexId,DateOfBirth,KnowsDOBId,AgeInYears,AgeInMonths,MonthOfBirthId,RelationshipId,RelationshipOther,IsMotherResidentId,MotherSerialNumber,MotherId,IsFatherResidentId,FatherSerialNumber,FatherId,MaritalStatusId,StatusId,IsPregnantId,IsLactatingId,MemberCanReadId,MemberCanWriteId,IsAttendingSchoolId,CurrentSchoolLevelId,HasAttendedSchoolId,HighestSchoolLevelId,IsMalnutritionedId,HasReceivedTreatmentId,HasReceivedVaccineId,HasReceivedPreNatalCareId,HasDisabilityId,HasChronicIllnessId,HasHealthInsuranceId,HasWorkedInMonthId,MonthMainActivityId,SectorId,SectorOther,IsJobSearchingId,IdentificationPhoto,CRFVersion,Phase,RefId)
SELECT Id,HouseholdId,SerialNumber,IdentityNumber,1 AS IdentityTypeId,OtherIdentityType,OtherIdentityNumber,FirstName,MiddleName,LastName,OtherNames,MotherFirstName,MotherMiddleName,MotherLastName,MotherOtherNames,1 AS SexId,DateOfBirth,1 AS KnowsDOBId,AgeInYears,AgeInMonths,1 AS MonthOfBirthId,1 AS RelationshipId,RelationshipOther,1 AS IsMotherResidentId,MotherSerialNumber,MotherId,1 AS IsFatherResidentId,FatherSerialNumber,FatherId,1 AS MaritalStatusId,StatusId,1 AS IsPregnantId,1 AS IsLactatingId,1 AS MemberCanReadId,1 AS MemberCanWriteId,1 AS IsAttendingSchoolId,1 AS CurrentSchoolLevelId,1 AS HasAttendedSchoolId,1 AS HighestSchoolLevelId,1 AS IsMalnutritionedId,1 AS HasReceivedTreatmentId,1 AS HasReceivedVaccineId,1 AS HasReceivedPreNatalCareId,1 AS HasDisabilityId,1 AS HasChronicIllnessId,1 AS HasHealthInsuranceId,1 AS HasWorkedInMonthId,1 AS MonthMainActivityId,1 AS SectorId,SectorOther,1 AS IsJobSearchingId,IdentificationPhoto,CRFVersion,Phase,RefId
FROM SomaliaUSR.dbo.HouseholdMembers
SET IDENTITY_INSERT USRMISLIVE.DBO.HouseholdMembers OFF;



UPDATE T1 SET T1.IdentityTypeId = T4.Id,
T1.OtherIdentityType
= CASE 
    WHEN T4.Code = 'Other' THEN T3.[Description] 
     WHEN T4.Code = 'ICC' THEN T3.[Description] 
    ELSE T1.OtherIdentityType
END
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.IdentityTypeId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('National ID') THEN 'National ID' 
WHEN T3.Code IN ('Passport') THEN 'Passport' 
WHEN T3.Code IN ('DL') THEN 'DL' 
WHEN T3.Code IN ('Birth certificate') THEN 'BirthCertificate' 
WHEN T3.Code IN ('None') THEN 'NONE' 
WHEN T3.Code IN ('ICC') THEN 'NONE' 
WHEN T3.Code IN ('Other') THEN 'NONE' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='IDType'



UPDATE T1 SET T1.SexId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.SexId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Male') THEN 'Male' 
WHEN T3.Code IN ('Female') THEN 'Female'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='Sex'



UPDATE T1 SET T1.KnowsDOBId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.KnowsDOBId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'


UPDATE T1 SET T1.MonthOfBirthId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.MonthOfBirthId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Jan') THEN '1' 
WHEN T3.Code IN ('Feb') THEN '2'
WHEN T3.Code IN ('Mar') THEN '3'
WHEN T3.Code IN ('Apr') THEN '4'
WHEN T3.Code IN ('May') THEN '5'
WHEN T3.Code IN ('June') THEN '6'
WHEN T3.Code IN ('Jul') THEN '7'
WHEN T3.Code IN ('Aug') THEN '8'
WHEN T3.Code IN ('Sept') THEN '9'
WHEN T3.Code IN ('Oct') THEN '10'
WHEN T3.Code IN ('Nov') THEN '11'
WHEN T3.Code IN ('Dec') THEN '12'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='Months'




UPDATE T1 SET T1.RelationshipId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.RelationshipId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Self') THEN 'Self' 
WHEN T3.Code IN ('Son or daughter') THEN 'Son or daughter'
WHEN T3.Code IN ('Grandson or granddaughter') THEN 'Grandson or granddaughter'
WHEN T3.Code IN ('Niece or nephew') THEN 'Niece or nephew'
WHEN T3.Code IN ('Father or mother') THEN 'Father or mother'
WHEN T3.Code IN ('Brother or sister') THEN 'Brother or sister'
WHEN T3.Code IN ('Son or daughter in law') THEN 'Son or daughter in law'
WHEN T3.Code IN ('Brother or sister in law') THEN 'Brother or sister in law'
WHEN T3.Code IN ('Grandfather or grandmother') THEN 'Grandfather or grandmother'
WHEN T3.Code IN ('Father or mother in law') THEN 'Father or mother in law'
WHEN T3.Code IN ('Wife or husband') THEN 'Wife or husband'
WHEN T3.Code IN ('Other') THEN 'Other'
WHEN T3.Code IN ('Servant', 'Servant''s relative') THEN 'Servant'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='Relationship'



UPDATE T1 SET T1.KnowsDOBId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.KnowsDOBId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'



UPDATE T1 SET T1.IsMotherResidentId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.IsMotherResidentId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'


UPDATE T1 SET T1.IsFatherResidentId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.IsFatherResidentId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'


UPDATE T1 SET T1.MaritalStatusId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.MaritalStatusId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Married') THEN 'Married' 
WHEN T3.Code IN ('Single') THEN 'Single'
WHEN T3.Code IN ('Divorced') THEN 'Divorced'
WHEN T3.Code IN ('Separated') THEN 'Separated'
WHEN T3.Code IN ('Widowed') THEN 'Widowed'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='Mas'


UPDATE T1 SET T1.IsPregnantId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.IsPregnantId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'



UPDATE T1 SET T1.IsLactatingId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.IsLactatingId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'


UPDATE T1 SET T1.MemberCanReadId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.MemberCanReadId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'

UPDATE T1 SET T1.MemberCanWriteId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.MemberCanWriteId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'


UPDATE T1 SET T1.IsAttendingSchoolId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.IsAttendingSchoolId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'



UPDATE T1 SET T1.CurrentSchoolLevelId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.CurrentSchoolLevelId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'


UPDATE T1 SET T1.CurrentSchoolLevelId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.CurrentSchoolLevelId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Pre-school') THEN 'PreSchool' 
WHEN T3.Code IN ('Lower primary (class 1 - 5)') THEN 'LowerPrimary'
WHEN T3.Code IN ('Secondary (class 9 - 12)') THEN 'Secondary'
WHEN T3.Code IN ('Other post secondary (university first degree, masters, Phd)') THEN 'OtherPostSecondary'
WHEN T3.Code IN ('Upper primary (class 6 - 8)') THEN 'UpperPrimary'
WHEN T3.Code IN ('Post secondary technical education)') THEN 'PostSecondaryTechnical'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='SL'


UPDATE T1 SET T1.HasAttendedSchoolId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.HasAttendedSchoolId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'



UPDATE T1 SET T1.HighestSchoolLevelId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.HighestSchoolLevelId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Pre-school') THEN 'PreSchool' 
WHEN T3.Code IN ('Lower primary (class 1 - 5)') THEN 'LowerPrimary'
WHEN T3.Code IN ('Other post secondary (university first degree, masters, Phd)') THEN 'OtherPostSecondary'
WHEN T3.Code IN ('Secondary (class 9 - 12)') THEN 'Secondary'
WHEN T3.Code IN ('Upper primary (class 6 - 8)') THEN 'UpperPrimary'
WHEN T3.Code IN ('Post secondary technical education') THEN 'PostSecondaryTechnical'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='SL'



UPDATE T1 SET T1.IsMalnutritionedId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.IsMalnutritionedId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'



UPDATE T1 SET T1.HasReceivedTreatmentId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.HasReceivedTreatmentId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'


UPDATE T1 SET T1.HasReceivedVaccineId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.HasReceivedVaccineId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'


UPDATE T1 SET T1.HasReceivedPreNatalCareId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.HasReceivedPreNatalCareId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'



UPDATE T1 SET T1.HasDisabilityId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.HasDisabilityId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'



UPDATE T1 SET T1.HasChronicIllnessId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.HasChronicIllnessId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'


UPDATE T1 SET T1.HasHealthInsuranceId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.HasHealthInsuranceId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'




UPDATE T1 SET T1.HasWorkedInMonthId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.HasWorkedInMonthId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'



UPDATE T1 SET T1.MonthMainActivityId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.MonthMainActivityId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Non-farm Own-account work','Farming','Herding','Hunting or fishing') THEN 'OwnBusiness' 
WHEN T3.Code IN ('Help in any kind of non-farm business owned by household','Help on family farm') THEN 'FamilyMemberBusiness'
WHEN T3.Code IN ('WageLabor','In-KindLabour') THEN 'Employee' 
WHEN T3.Code IN ('Unpaid apprenticeship or training') THEN 'ApprenticeshipTraining' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='Employment Activities'


UPDATE T1 SET T1.SectorId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.SectorId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Non-farm Own-account work','Farming','Herding','Hunting or fishing') THEN 'OwnBusiness' 
WHEN T3.Code IN ('Help in any kind of non-farm business owned by household','Help on family farm') THEN 'FamilyMemberBusiness'
WHEN T3.Code IN ('WageLabor','In-KindLabour') THEN 'Employee' 
WHEN T3.Code IN ('Unpaid apprenticeship or training') THEN 'ApprenticeshipTraining' 
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='Employment Activities'




 UPDATE T1 SET T1.SectorId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.SectorId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Agriculture') THEN 'Agriculture' 
WHEN T3.Code IN ('Mining') THEN 'Mining'
WHEN T3.Code IN ('Manufacturing') THEN 'Manufacturing' 
WHEN T3.Code IN (' Electricity, gas, steam and air') THEN ' Electricity, gas, steam and air' 
WHEN T3.Code IN (' Water supply') THEN 'Water supply' 
WHEN T3.Code IN ('Construction') THEN 'Construction' 
WHEN T3.Code IN ('Wholesale') THEN 'Wholesale' 
WHEN T3.Code IN ('Transportation') THEN 'Transportation' 
WHEN T3.Code IN ('Accommodation') THEN 'Accommodation' 
WHEN T3.Code IN ('Information') THEN 'Information' 
WHEN T3.Code IN ('Financial') THEN 'Financial' 
WHEN T3.Code IN ('Real estate') THEN 'RealEstate'
WHEN T3.Code IN (' Administrative and support service activities') THEN 'AdministrativeSupport'
WHEN T3.Code IN ('Public administration and defense / security') THEN 'PublicAdministration'
WHEN T3.Code IN ('Education') THEN 'Education'
WHEN T3.Code IN (' Human health and social work') THEN 'HumanHealth'
WHEN T3.Code IN ('Arts, entertainment and recreation') THEN 'ArtsEntertainment'
WHEN T3.Code IN ('Activities for extraterritorial organizations.') THEN 'ExtraTerritorialOrganizations'
WHEN T3.Code IN ('Household work as employers and for own use') THEN 'WorkAsEmployers'
WHEN T3.Code IN ('Professional, scientific, technical activities') THEN 'ProffessionalScientificTechnical'
WHEN T3.Code IN ('Other') THEN 'Other'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='Sector'




UPDATE T1 SET T1.IsJobSearchingId = T4.Id
FROM HouseholdMembers T1
INNER JOIN SomaliaUSR.DBO.HouseholdMembers T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.IsJobSearchingId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'



-- Services
SET IDENTITY_INSERT USRMISLIVE.DBO.HouseholdServices ON;
INSERT INTO USRMISLIVE.DBO.HouseholdServices(Id,HouseholdId,PrimarySchoolNearbyId,QuranicSchoolNearById,HealthFacilityTravelTimeId,HealthFacilityDistance,ClinicFrequencyId)
SELECT Id, HouseholdId,1 AS PrimarySchoolNearbyId ,1 AS QuranicSchoolNearById,1 AS HealthFacilityTravelTimeId,1 AS HealthFacilityDistance,1 AS ClinicFrequencyId
FROM SomaliaUSR.DBO.HouseholdServices
SET IDENTITY_INSERT USRMISLIVE.DBO.HouseholdServices OFF;

UPDATE T1 SET T1.HealthFacilityDistance = T2.HealthFacilityDistance
FROM HouseholdServices T1
INNER JOIN SomaliaUSR.DBO.HouseholdServices T2 ON T1.Id = T2.Id AND T1.HouseholdId = T2.HouseholdId

UPDATE T1 SET T1.PrimarySchoolNearbyId = T4.Id
FROM HouseholdServices T1
INNER JOIN SomaliaUSR.DBO.HouseholdServices T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.PrimarySchoolNearbyId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'




UPDATE T1 SET T1.QuranicSchoolNearById = T4.Id
FROM HouseholdServices T1
INNER JOIN SomaliaUSR.DBO.HouseholdServices T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.QuranicSchoolNearById = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Yes') THEN 'Yes' 
WHEN T3.Code IN ('No') THEN 'No'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='BA'



UPDATE T1 SET T1.HealthFacilityTravelTimeId = T4.Id
FROM HouseholdServices T1
INNER JOIN SomaliaUSR.DBO.HouseholdServices T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.HealthFacilityTravelTimeId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('LessThan30Minutes') THEN 'LessThan30Minutes' 
WHEN T3.Code IN ('30Minutes1Hour') THEN '30Minutes1Hour'
WHEN T3.Code IN ('MoreThan1Hour') THEN 'MoreThan1Hour'
WHEN T3.Code IN ('MoreThan4hours') THEN 'MoreThan4hours'
WHEN T3.Code IN ('4Hours') THEN '4Hours'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='Health Facility Travel Time'




UPDATE T1 SET T1.ClinicFrequencyId = T4.Id
FROM HouseholdServices T1
INNER JOIN SomaliaUSR.DBO.HouseholdServices T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.ClinicFrequencyId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('Monthly') THEN 'Monthly' 
WHEN T3.Code IN ('Once in 2-4 months') THEN 'Once in 2-4 months'
WHEN T3.Code IN ('Twice a year') THEN 'Twice a year'
WHEN T3.Code IN ('Once a year') THEN 'Once a year'
WHEN T3.Code IN ('Less than once a year') THEN 'Less than once a year'
WHEN T3.Code IN ('Never') THEN 'Never'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='Village Clinic Visit Frequency'



UPDATE T1 SET T1.HealthFacilityTravelTimeId = T4.Id
FROM HouseholdServices T1
INNER JOIN SomaliaUSR.DBO.HouseholdServices T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.HealthFacilityTravelTimeId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('LessThan30Minutes') THEN 'LessThan30Minutes' 
WHEN T3.Code IN ('30Minutes1Hour') THEN '30Minutes1Hour'
WHEN T3.Code IN ('MoreThan1Hour') THEN 'MoreThan1Hour'
WHEN T3.Code IN ('MoreThan4hours') THEN 'MoreThan4hours'
WHEN T3.Code IN ('4Hours') THEN '4Hours'
ELSE t3.Code  END  = T4.Code AND T4.ParentCode='Health Facility Travel Time'



--Incomes
SET IDENTITY_INSERT USRMISLIVE.DBO.HouseholdIncomes ON;
INSERT INTO USRMISLIVE.DBO.HouseholdIncomes(Id,HouseholdId,IncomeTypeId)
SELECT Id,HouseholdId,IncomeTypeId
FROM SomaliaUSR.dbo.HouseholdIncomes
SET IDENTITY_INSERT USRMISLIVE.DBO.HouseholdIncomes OFF;



--Assets
SET IDENTITY_INSERT USRMISLIVE.DBO.HouseholdAssets ON;
INSERT INTO USRMISLIVE.DBO.HouseholdAssets(Id,HouseholdId,AssetId,AssetTypeId,AssetNumber)
SELECT Id,HouseholdId,AssetId,AssetTypeId,AssetNumber
FROM SomaliaUSR.dbo.HouseholdAssets
SET IDENTITY_INSERT USRMISLIVE.DBO.HouseholdAssets OFF;


--USR DATABASE
SET IDENTITY_INSERT USRMISLIVE.DBO.UsrHouseholds ON;
INSERT INTO USRMISLIVE.DBO.UsrHouseholds(Id,HouseholdId,WelfareScore,CommunityValidationListId)
SELECT Id,HouseholdId,WelfareScore,CommunityValidationListId
FROM SomaliaUSR.dbo.UsrHouseholds
SET IDENTITY_INSERT USRMISLIVE.DBO.UsrHouseholds OFF;


--CRF 13 WELFARE SCORE
UPDATE T1 SET T1.CRF13WelfareScore = T2.CRF13WelfareScore
FROM Households T1
INNER JOIN SomaliaUSR.DBO.Households T2 ON T1.Id = T2.Id


--Member Agricultural Activities
INSERT INTO USRMISLIVE.DBO.MemberAgricultureActivities(HouseholdMemberId,AgricultureActivityId)
SELECT HouseholdMemberId,AgricultureActivityId
FROM SomaliaUSR.dbo.MemberAgricultureActivities


--Registration Centres
SET IDENTITY_INSERT USRMISLIVE.DBO.RegistrationPeriodCentres ON;
INSERT INTO USRMISLIVE.DBO.RegistrationPeriodCentres(Id,PeriodId,CentreId,Target)
SELECT Id,PeriodId,CentreId,Target
FROM SomaliaUSR.dbo.RegistrationPeriodCentres WHERE PeriodId =1
SET IDENTITY_INSERT USRMISLIVE.DBO.RegistrationPeriodCentres OFF;


UPDATE T1 SET T1.DesignationId = T4.Id FROM Communities T1
INNER JOIN SomaliaUSR.DBO.Communities T2 ON T1.Id = T2.Id
LEFT JOIN SomaliaUSR.DBO.SystemCodeDetailVIEW T3 ON T2.DesignationId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE 
WHEN T3.Code IN ('National') THEN 'National' 
WHEN T3.Code IN ('Rural') THEN 'Rural'
WHEN T3.Code IN ('Idp') THEN 'Idp'
WHEN T3.Code IN ('Nomad') THEN 'Nomad'
WHEN T3.Code IN ('Urban') THEN 'Urban'
ELSE T3.Code  END  = T4.Code AND T4.ParentCode='PMTRegionModel'



SET IDENTITY_INSERT USRMISLIVE.DBO.HWSScores ON;
INSERT INTO HWSScores(Id,HouseholdId,HWSConstantId,Score,CreatedOn,ConstantResult)
SELECT Id,HouseholdId,115,Score,CreatedOn,ConstantResult from SomaliaUSR.dbo.HouseholdWelfareScores
SET IDENTITY_INSERT USRMISLIVE.DBO.HWSScores OFF;



SET IDENTITY_INSERT USRMISLIVE.DBO.PartnerProgrammes ON;
INSERT INTO USRMISLIVE.DBO.PartnerProgrammes(Id,Code,Name,BeneficiaryTypeId,BenefitTypeId,ExitReasonId,CreatedOn,CreatedById,ModifiedOn,ModifiedById,PaymentFrequencyId,PartnerId,Description)
SELECT Id,Code,Name,1147 AS BeneficiaryTypeId,2176 AS BenefitTypeId,3264 AS ExitReasonId,CreatedOn,CreatedById,ModifiedOn,ModifiedById,PaymentFrequencyId,PartnerId,Description
FROM SomaliaUSR.dbo.PartnerProgrammes 
SET IDENTITY_INSERT USRMISLIVE.DBO.PartnerProgrammes OFF;


SET IDENTITY_INSERT USRMISLIVE.DBO.DataRequests ON;
INSERT INTO USRMISLIVE.dbo.DataRequests(Id,PartnerId,DataFormatId,Remarks,StatusId,StatusChangedById,DateStatusChanged,StatusChangeRemarks,Processed,DateProcessed,FileName,FilePassword,DataTypeId,TargetHouseholds,HouseholdsQueryResults,CreatedOn,CreatedById,DataRequestCode,CRFFormatTypeId,DataUrgencyId,ExludePreviousHouseholdsId,WelfareScore,WelfareScore2,WelfareScoreExpressionId)
SELECT Id,PartnerId,DataFormatId,Remarks,StatusId,StatusChangedById,DateStatusChanged,StatusChangeRemarks,Processed,DateProcessed,FileName,FilePassword,DataTypeId,TargetHouseholds,HouseholdsQueryResults,CreatedOn,CreatedById,DataRequestCode,3266 AS CRFFormatTypeId,3267 AS DataUrgencyId,ExludePreviousHouseholdsId,WelfareScore,WelfareScore2,3272 AS WelfareScoreExpressionId
 FROM SomaliaUSR.dbo.DataRequests 
 SET IDENTITY_INSERT USRMISLIVE.DBO.DataRequests OFF;


 SET IDENTITY_INSERT USRMISLIVE.DBO.DataRequestHouseholds ON;
INSERT INTO USRMISLIVE.DBO.DataRequestHouseholds(Id,HouseholdId,DataRequestId)
SELECT Id,HouseholdId,DataRequestId FROM SomaliaUSR.dbo.DataRequestHouseholds 
SET IDENTITY_INSERT USRMISLIVE.DBO.DataRequestHouseholds OFF;


SET IDENTITY_INSERT USRMISLIVE.DBO.DataRequestDetails ON;
INSERT INTO USRMISLIVE.DBO.DataRequestDetails(Id,DataRequestId,DataField,DataOperator,DataValueOne,DataValueTwo)
SELECT Id,DataRequestId,DataField,DataOperator,DataValueOne,DataValueTwo
 FROM SomaliaUSR.dbo.DataRequestDetails 
SET IDENTITY_INSERT USRMISLIVE.DBO.DataRequestDetails OFF;


SET IDENTITY_INSERT USRMISLIVE.DBO.DataRequestFields ON;
INSERT INTO USRMISLIVE.DBO.DataRequestFields(Id,DataRequestId,FieldName,IsAllowed)
SELECT Id,DataRequestId,FieldName,IsAllowed
 FROM SomaliaUSR.dbo.DataRequestFields 
SET IDENTITY_INSERT USRMISLIVE.DBO.DataRequestFields OFF;



DECLARE @TableRowCounts TABLE ([TableName] VARCHAR(128), [RowCount] INT) ;
 
INSERT INTO @TableRowCounts ([TableName], [RowCount])
EXEC sp_MSforeachtable 'SELECT ''?'' [TableName], COUNT(*) [RowCount] FROM ?' ;
 
SELECT [TableName], [RowCount]
FROM @TableRowCounts
ORDER BY [TableName]
GO
