--Households
SELECT IDENT_CURRENT('Households') + 50000 AS FutureId;--821164
DBCC CHECKIDENT ('Households', RESEED, 821164);
--Households Members
DBCC CHECKIDENT ('HouseholdMembers', RESEED, 2695550);
--Households Assets
DBCC CHECKIDENT ('HouseholdAssets', RESEED, 10620294);
--Households HouseholdServices
DBCC CHECKIDENT ('HouseholdServices', RESEED, 1468124);
--Households HouseholdIncomes
DBCC CHECKIDENT ('HouseholdIncomes', RESEED, 982977);