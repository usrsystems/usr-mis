UPDATE "LocalizationResourceTranslations" AS t1
SET "ResourceId"=t2."Id"
FROM "LocalizationResources" t2 
WHERE T2."ResourceKey"=t1."Value" AND t1."ResourceId" IS NULL 




SELECT t2."Id",T2."ResourceKey",t1."Value"
FROM "LocalizationResourceTranslations" t1 
INNER JOIN "LocalizationResources" T2 ON T2."ResourceKey"=t1."Value"
WHERE t1."ResourceId" IS NULL ORDER BY t2."Id"



SELECT * FROM "LocalizationResources" WHERE "Id"=552;
SELECT * FROM "LocalizationResourceTranslations"  WHERE "ResourceIdtemp" IS NOT null

SELECT COUNT(*), t1."Value" FROM "LocalizationResourceTranslations" t1 
WHERE t1."Value" ='Can read any language'
GROUP BY t1."Value"
HAVING  COUNT(*)>1




SELECT t1."ResourceId",t1."Id",t1."Language",t1."Value",t2."ResourceKey",t2."Author" 
FROM "LocalizationResourceTranslations" t1 
INNER JOIN "LocalizationResources" t2 ON t2."Id"=t1."ResourceId"
WHERE "Value"='Haye, Kaydi!';

SELECT t1."Id",t1."Language",t1."Value",t2."ResourceKey",t2."Author" 
FROM "LocalizationResourceTranslations" t1 
INNER JOIN "LocalizationResources" t2 ON t2."Id"=t1."ResourceId"
WHERE "ResourceId"='27';

SELECT * FROM labels WHERE VALUE='Centre Code'

SELECT * FROM "LocalizationResourceTranslations" WHERE "Id"=27;

SELECT * FROM "LocalizationResourceTranslations" t1 
INNER JOIN labels t2 ON t2.id=t1."Id"
where t1."Language"='' AND t1."Id"=27

SELECT t2."ResourceKey",* FROM "LocalizationResourceTranslations" t1 
INNER JOIN "LocalizationResources" t2 ON t2.id=t1."ResourceId"
where t1."Language"='ar' AND "ValueTemp" IS NULL


SELECT t2."ResourceKey",* 
FROM "LocalizationResourceTranslations" t1 
INNER JOIN "LocalizationResources" t2 ON t2."Id"=t1."ResourceId"
WHERE  t1."Language"='ar' AND "ValueTemp" IS NULL


DELETE from "LocalizationResourceTranslations" WHERE "Id" IN (

SELECT t1."Id"
FROM "LocalizationResourceTranslations" t1 
INNER JOIN "LocalizationResources" t2 ON t2."Id"=t1."ResourceId"
WHERE  t1."Language"='ar' AND "ValueTemp" IS NULL

)




UPDATE "LocalizationResourceTranslations" AS t1
SET "Value"=t2.somali,"Language"='ar'
FROM labels t2
WHERE t2.id=t1."ResourceId" AND t1."Language"='';