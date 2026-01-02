/*
UPDATE labels AS t1
SET resource_id=t2."Id"
FROM "LocalizationResourceTranslations" t2 
WHERE T2."Value"=t1."value" 
*/

/* INSERT INTO public."LocalizationResourceTranslations"("Language", "ResourceId", "Value", "ModificationDate")
select DISTINCT ON (value)  'ar' AS "Language","ResourceId",somali,CURRENT_DATE FROM labels t1
INNER JOIN "LocalizationResourceTranslations" t2 ON t1.value=t2."Value"
ORDER BY value
*/
/*
INSERT INTO public."LocalizationResourceTranslations"("Language", "ResourceId", "Value", "ModificationDate")
select  DISTINCT ON (VALUE) 'ar' AS "Language","ResourceId",somali,CURRENT_DATE FROM labels t1
INNER JOIN "LocalizationResourceTranslations" t2 ON t1.value=t2."Value"
WHERE "ResourceId" NOT IN (

select DISTINCT ON (value)  "ResourceId" FROM labels t1
INNER JOIN "LocalizationResourceTranslations" t2 ON t1.value=t2."Value"
ORDER BY value
)
and "ResourceId" NOT IN(
SELECT "ResourceId" FROM "LocalizationResourceTranslations" WHERE "Language"='ar'
)
ORDER BY value
*/
SELECT 

'ar' AS "Language",t2."ResourceId",t1."Value",CURRENT_DATE 
, t2."Value",t1."Value"
FROM "LocalizationResourceTranslations" t1
INNER JOIN "LocalizationResourceTranslationsMissing" t2 on t2."Value"=t1."Value" --AND t2."Language"='en'
WHERE t1."Language"='ar' 

AND
t2."ResourceId" NOT IN(
SELECT "ResourceId" FROM "LocalizationResourceTranslations" WHERE "Language"='ar'
)

SELECT * FROM "LocalizationResourceTranslationsMissing"

INSERT INTO public."LocalizationResourceTranslations"("Language", "ResourceId", "Value", "ModificationDate")
select DISTINCT ON (value)  'ar' AS "Language","ResourceId",somali,CURRENT_DATE FROM labels t1
INNER JOIN "LocalizationResourceTranslationsMissing" t2 ON t1.value=t2."Value"
WHERE
"ResourceId" NOT IN(
SELECT "ResourceId" FROM "LocalizationResourceTranslations" WHERE "Language"='ar'
)
ORDER BY value

 SELECT * FROM labels ORDER BY id
 UPDATE "LocalizationResourceTranslations" SET "Value"='' WHERE "Value"='Is there a primary school (non-Qur’anic) located within a 30 minute walk?'
 
 SELECT * FROM "LocalizationResourceTranslations" WHERE "Value" LIKE '%Is there a primary school%'
 
 
 
 INSERT INTO public."LocalizationResourceTranslations"("Language", "ResourceId", "Value", "ModificationDate")
 SELECT DISTINCT ON ("Value")  "Language", "ResourceId", "Value", "ModificationDate" 
 FROM  "LocalizationResourceTranslationsMissing"
 WHERE
"ResourceId" NOT IN(
SELECT "ResourceId" FROM "LocalizationResourceTranslations" WHERE "Language"='en'
)
 ORDER BY "Value"
 
 
 
  INSERT INTO public."LocalizationResourceTranslations"("Language", "ResourceId", "Value", "ModificationDate")
 SELECT DISTINCT ON (somali)  'ar', resource_id, somali, '2021-06-23 07:37:06.799248' 
 FROM  "LocalizationSomali"
 WHERE
resource_id NOT IN(
SELECT "ResourceId" FROM "LocalizationResourceTranslations" WHERE "Language"='ar'
)
 ORDER BY "somali"
 
 
 
 
 
 
 
 
 
 
 
 