INSERT INTO SystemCodeDetails (SystemCodeId, Code, Description) SELECT
    (SELECT Id FROM SystemCodes WHERE Code = 'ThirdPartySampleStatus'),
    'Duplicate',
    'Duplicate';

INSERT INTO SystemCodeDetails (SystemCodeId, Code, Description) SELECT
    (SELECT Id FROM SystemCodes WHERE Code = 'ThirdPartySampleStatus'),
    'Closed',
    'Closed';

INSERT INTO SystemCodeDetails (SystemCodeId, Code, Description) SELECT
    (SELECT Id FROM SystemCodes WHERE Code = 'EnumerationAreaStatus'),
    'Reopened',
    'Reopened';

INSERT INTO SystemCodes (Code, Description) VALUES ('EnumerationAreaSecurityStatus', 'Enumeration Area Security Status');
INSERT INTO SystemCodeDetails (SystemCodeId, Code, Description) SELECT
    (SELECT Id FROM SystemCodes WHERE Code = 'EnumerationAreaSecurityStatus'),
    'Cleared',
    'Cleared';
INSERT INTO SystemCodeDetails (SystemCodeId, Code, Description) SELECT
    (SELECT Id FROM SystemCodes WHERE Code = 'EnumerationAreaSecurityStatus'),
    'CheckBeforeVisiting',
    'Check Before Visiting';
INSERT INTO SystemCodeDetails (SystemCodeId, Code, Description) SELECT
    (SELECT Id FROM SystemCodes WHERE Code = 'EnumerationAreaSecurityStatus'),
    'DoNotVisit',
    'Do Not Visit';
