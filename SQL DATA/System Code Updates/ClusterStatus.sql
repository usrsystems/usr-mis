INSERT INTO [SystemCodes] (Code, Description) VALUES
('ClusterStatus', 'Cluster Status');

INSERT INTO [SystemCodeDetails] (SystemCodeId, Code, Description)
SELECT
    (SELECT Id FROM [SystemCodes] WHERE Code = 'ClusterStatus'),
    'Active',
    'Active'
;

INSERT INTO [SystemCodeDetails] (SystemCodeId, Code, Description)
SELECT
    (SELECT Id FROM [SystemCodes] WHERE Code = 'ClusterStatus'),
    'Inactive',
    'Inactive'
;
