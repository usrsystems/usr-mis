INSERT INTO USRMISLIVE.dbo.Devices(SerialNumber,Name,TypeId,Number,IsActive,Blacklisted,CreatedOn,CreatedById,BrandName,ModelName,OperatingSystemType)
select SERIAL_NUMBER,Device_Name,1,Device_No,1,0,GETDATE(),'8027e130-c299-443a-8fd6-5da19f9b60ad',Brand_Name,Device_Model,Device_OS_Type from CSSPDEVICES





INSERT INTO USRMISLIVE.dbo.Devices(SerialNumber,Name,TypeId,Number,IsActive,Blacklisted,CreatedOn,CreatedById,BrandName,ModelName,OperatingSystemType)
select SERIAL_NUMBER,Device_Name,1,Device_No,1,0,GETDATE(),'8027e130-c299-443a-8fd6-5da19f9b60ad',Brand_Name,Device_Model,Device_OS_Type from USRMISV3.dbo.BADHERE



INSERT INTO Communities(Name,DesignationId,DistrictId,CreatedOn,CreatedById)
select Villages,462,49,GETDATE(),'8027e130-c299-443a-8fd6-5da19f9b60ad' from USRMISV3.dbo. BardhereCommunities 


INSERT INTO Communities(Name,DesignationId,DistrictId,CreatedOn,CreatedById)
select TOP 84 Villages,CASE WHEN Status='Urban' THEN 3327
ELSE 462 END ,37,GETDATE(),'8027e130-c299-443a-8fd6-5da19f9b60ad' from USRMISV3.dbo. JalalaqsiCommunities 