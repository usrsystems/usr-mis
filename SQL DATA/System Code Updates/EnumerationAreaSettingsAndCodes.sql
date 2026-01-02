INSERT INTO SystemCodeDetails (SystemCodeId, Code, Description)
SELECT
    (SELECT Id FROM SystemCodes WHERE Code = 'RCS'),
    'Awaiting Planning',
    'Awaiting Planning';

INSERT INTO SystemSettings ("key", "Value") VALUES ('REGISTRATION.PLAN.MINIMUM.MONTHS', '12');
INSERT INTO SystemSettings ("key", "Value") VALUES ('MINIMUM.RECOMMENDED.DAILY.ENUMERATOR.FORMS', '5');

INSERT INTO SystemCodes (Code, Description) VALUES ('AssignedStatus', 'Assigned Status');
INSERT INTO SystemCodeDetails (SystemCodeId, Code, Description) SELECT
    (SELECT Id FROM SystemCodes WHERE Code = 'AssignedStatus'),
    'Assigned',
    'Assigned';
INSERT INTO SystemCodeDetails (SystemCodeId, Code, Description) SELECT
    (SELECT Id FROM SystemCodes WHERE Code = 'AssignedStatus'),
    'Unassigned',
    'Unassigned';

INSERT INTO SystemCodes (Code, Description) VALUES ('DataCollectionFirmUserGroups', 'Data Collection Firm User Groups');
INSERT INTO SystemCodeDetails (SystemCodeId, Code, Description) SELECT
    (SELECT Id FROM SystemCodes WHERE Code = 'DataCollectionFirmUserGroups'),
    'DataCollectionFirmUser',
    'Data Collection Firm User';
INSERT INTO SystemCodeDetails (SystemCodeId, Code, Description) SELECT
    (SELECT Id FROM SystemCodes WHERE Code = 'DataCollectionFirmUserGroups'),
    'DoC',
    'Data Collection Firm District Coordinator';

INSERT INTO SystemCodes (Code, Description) VALUES ('QAFirmUserGroups', 'Quality Assurance Firm User Groups');
INSERT INTO SystemCodeDetails (SystemCodeId, Code, Description) SELECT
    (SELECT Id FROM SystemCodes WHERE Code = 'QAFirmUserGroups'),
    'QAFirmUser',
    'Quality Assurance Firm User';
INSERT INTO SystemCodeDetails (SystemCodeId, Code, Description) SELECT
    (SELECT Id FROM SystemCodes WHERE Code = 'QAFirmUserGroups'),
    'DoC',
    'Quality Assurance Firm District Coordinator';

INSERT INTO SystemCodes (Code, Description) VALUES ('EnumerationTeamMemberType', 'Enumeration Team Member Type');
INSERT INTO SystemCodeDetails (SystemCodeId, Code, Description) SELECT
    (SELECT Id FROM SystemCodes WHERE Code = 'EnumerationTeamMemberType'),
    'Enumerator',
    'Enumerator';
INSERT INTO SystemCodeDetails (SystemCodeId, Code, Description) SELECT
    (SELECT Id FROM SystemCodes WHERE Code = 'EnumerationTeamMemberType'),
    'Supervisor',
    'Supervisor';
INSERT INTO SystemCodeDetails (SystemCodeId, Code, Description) SELECT
    (SELECT Id FROM SystemCodes WHERE Code = 'EnumerationTeamMemberType'),
    'OutreachOfficer',
    'Outreach Officer';