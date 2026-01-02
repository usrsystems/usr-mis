DECLARE @TargetTypeId INT,@ComparisonTypeId INT,@StatusId INT
DECLARE @CreatedById VARCHAR(50) ='8027e130-c299-443a-8fd6-5da19f9b60ad'

SELECT @TargetTypeId = Id  FROM SystemCodeDetailView WHERE ParentCode = 'VariabilityTargetType' AND Code='VariabilityHouseholds'

SELECT @ComparisonTypeId = Id  FROM SystemCodeDetailView WHERE ParentCode = 'VariabilityComparisonType' AND Code='EqualToApproach'

SELECT @StatusId = Id   FROM SystemCodeDetailView WHERE ParentCode = 'VariablesVariabilityStatus' AND Code='Active'

INSERT INTO VariabilityVariables (Code,Name,TargetTypeId,ComparisonTypeId,CreatedById,CreatedOn,StatusId)
SELECT Code,Description,@TargetTypeId AS TargetTypeId, @ComparisonTypeId AS ComparisonTypeId,@CreatedById AS CreatedById,GETDATE() as CreatedOn,@StatusId AS StatusId  from SystemCodeDetailView 
where  ParentCode ='PMT' AND Id NOT IN (3300,3301,3302)