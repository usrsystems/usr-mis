ALTER TABLE Households
ADD CRF13WelfareScore DECIMAL(18,7);
GO

INSERT INTO SystemCodes(Code,Description)
VALUES('PMTNATIONALMODEL','National PMT Model')

SET IDENTITY_INSERT [dbo].[SystemCodeDetails] ON 
INSERT INTO SystemCodeDetails(Id,SystemCodeId,Code,Description,OrderNo)
SELECT 2227,87,'National','National',5
SET IDENTITY_INSERT [dbo].[SystemCodeDetails] OFF 


SET IDENTITY_INSERT [dbo].[SystemCodeDetails] ON 
INSERT INTO SystemCodeDetails(Id,SystemCodeId,Code,Description,OrderNo)
SELECT Id,119,Code,Description,OrderNo FROM NATIONALPMTCONSTANTS
SET IDENTITY_INSERT [dbo].[SystemCodeDetails] OFF 
