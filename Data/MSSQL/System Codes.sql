USE COB
GO
DECLARE @SystemCodeId bigint

insert into SystemCodes
	(Code, [Description])
select T1.Code, T1.[Description]
from
	(
	 SELECT 'VOTES' Code, 'VOTES' [Description]
	 UNION
	 SELECT 'Administrative' Code, 'Administrative' [Description]
	  UNION
	 SELECT 'SOF' Code, 'Source of funding' [Description]
	  UNION
	 SELECT 'Programe' Code, 'Programe' [Description]
	  UNION
	 SELECT 'Economic' Code, 'Economic Item' [Description]
	 UNION
	 SELECT 'Geographical' Code, 'Geographical Location' [Description]
) T1 LEFT JOIN SystemCodes T2 ON T1.CODE = T2.Code
WHERE T2.Code IS NULL