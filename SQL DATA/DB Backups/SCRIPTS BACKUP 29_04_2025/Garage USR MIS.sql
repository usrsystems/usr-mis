SELECT TOP 1000 T1.HouseholdId,1 EnergySourceId,  t1.EnergySourceOther, 1 as HouseTypeId, 1 HouseOwnershipId FROM HouseholdCharacteristics T1
/*LEFT JOIN SystemCodeDetailVIEW T2 ON T1.EnergySourceId = T2.Id
LEFT JOIN USRPRELIVE.dbo.SystemCodeDetailVIEW T3 ON 
CASE WHEN T2.Code IN ('Gas','Biogas') THEN 'Gas' 
WHEN T2.Code IN ('Animal Waste/Dung') THEN 'AnimalDung' 
else t2.Code  END  = T3.Code AND T3.ParentCode='CES'
where t2.code = 'Other'*/

/*
for all characteristics that are not null move with default value
update teh values with case statements
*/

use USRPRELIVE
go

UPDATE T1 SET T1.EnergySourceId = T4.Id FROM HouseholdCharacteristics T1 
INNER JOIN USR11NOV2024.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN USR11NOV2024.DBO.SystemCodeDetailVIEW T3 ON T2.EnergySourceId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE WHEN T3.Code IN ('Gas','Biogas') THEN 'Gas' 
WHEN T3.Code IN ('Animal Waste/Dung') THEN 'AnimalDung' 
else t3.Code  END  = T4.Code AND T4.ParentCode='CES'



UPDATE T1 SET T1.LightingSourceId = T4.Id, T1.LightingSourceOther =  CASE WHEN T3.Code= 'PARAFFIN' THEN T3.Description END FROM HouseholdCharacteristics T1 
INNER JOIN USR11NOV2024.DBO.HouseholdCharacteristics T2 ON T1.HouseholdId = T2.HouseholdId
LEFT JOIN USR11NOV2024.DBO.SystemCodeDetailVIEW T3 ON T2.LightingSourceId = T3.Id
LEFT JOIN SystemCodeDetailView T4 ON 
CASE WHEN T3.Code IN ('Gas','Biogas') THEN 'Gas' 
WHEN T3.Code IN ('Animal Waste/Dung') THEN 'AnimalDung' 
WHEN T3.Code IN ('PARAFFIN') THEN 'Other' 
else t3.Code  END  = T4.Code AND T4.ParentCode='CES'



SELECT * FROM USRPRELIVE.dbo.HouseholdCharacteristics t1 where 
HouseholdId= 1 or HouseTypeId= 1 or HouseTypeOther= 1 or HouseOwnershipId= 1 or HouseOwnershipOther= 1 or IsNomadHouseholdId= 1 
or IsIdpHouseholdId= 1 or IsLivingInIdpCampId= 1 or IsNonIdpLivingAroundCampId= 1 or IsHouseholdReturneeId= 1 
or OriginStateId= 1 or OriginDistrictId= 1 or IdpCampId= 1 or ReturneeFromId= 1 or ReturneeStateId= 1 
or ReturneeDistrictId= 1 or ReturneeCountryId= 1 or OtherReturneeCountry= 1 or IsRefugeeId= 1
or RefugeeCountryId= 1 or OtherRefugeeCountry= 1 or ChangeLivingArrangementId= 1 or WaterSourceId= 1 
or WaterSourceOther= 1 or WaterSourceTimeId= 1 or ElectricitySourceId= 1 or ElectricitySourceOther= 1 
or EnergySourceId= 1 or EnergySourceOther= 1 or HasToiletFacilityOther= 1 or ToiletId= 1 or ToiletOther= 1 
or IsToiletFacilitySharedOtherId= 1 or ToiletFacilitySharedBy= 1 or NumberOfRooms= 1 or RoofMaterialId= 1 or 
RoofOther= 1 or FloorMaterialId= 1 or FloorOther= 1 or HasLandAccessId= 1 or TotalPlotsArea= 1 or UnitOfMeasureId= 1 
or LandOwnershipId= 1 or LandOwnershipOther= 1 or HasNonAgriculturalLandId= 1 or NonAgriculturalLandTotalPlotsArea= 1 
or NonAgriculturalLandUnitOfMeasureId= 1 or HasRealEstateId= 1 or HouseHoldRaiseLivestockId= 1 or MainIncomeSourceId= 1 
or OtherIncomeSources= 1 or HeadOnLivestockMonthsAway= 1 or AnyMemberFishId= 1 or DrySeasonWaterSourceId= 1 
or DrySeasonWaterSourceOther= 1 or DrySeasonWaterSourceTimeId= 1 or LightingSourceId= 1 or LightingSourceOther= 1 
or WallTypeId= 1 or WallTypeOther= 1 or YearsDisplacedId= 1 or DrySeasonSameAsRainySeasonWaterSourceId=1



sp_returnfields HouseholdCharacteristics


SELECT * FROM SystemCodeDetailView where  ParentCode like 'CES'
