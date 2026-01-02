SELECT * FROM SystemCodeDetailView where ParentCode='MemberStatus'

UPDATE T1
SET T1.StatusId = T2.Id
FROM HouseholdMembers T1
CROSS JOIN (
    SELECT Id FROM SystemCodeDetailView
    WHERE Code = 'Active' AND ParentCode = 'MemberStatus'
) T2
WHERE T1.StatusId IS NULL;

UPDATE SystemCodeDetails SET CODE='Active' where id = 571
UPDATE SystemCodeDetails SET CODE='Deceased' where id = 572