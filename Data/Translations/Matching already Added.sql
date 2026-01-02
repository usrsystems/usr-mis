;WITH X AS(
SELECT  DISTINCT ON (t1."Value") t1."ResourceId",t1."Value" 
FROM "LocalizationResourceTranslations" t1

WHERE 
t1."Language"='en' AND
t1."ResourceId" not in (
SELECT "ResourceId" FROM  "LocalizationResourceTranslations" t1 WHERE t1."Language"='ar'
)
AND t1."Value" IN (
SELECT t1."Value"

--,t2."Value",t2."Language",t1."Language" 

FROM  "LocalizationResourceTranslations" t1
INNER JOIN "LocalizationResourceTranslations" t2 on t2."ResourceId"=t1."ResourceId"
 where t2."Language"='ar' AND t1."Language"='en'
)

) SELECT  DISTINCT ON (X."ResourceId") X.*,t2."Value" ar INTO translations_temp_1 FROM X 

INNER JOIN "LocalizationResourceTranslations" t1 ON t1."Value"=X."Value"
INNER JOIN "LocalizationResourceTranslations" t2 on t2."ResourceId"=t1."ResourceId"
 where t2."Language"='ar' AND t1."Language"='en';
 
 
 
 
 
 
 
 
 INSERT INTO public."LocalizationResourceTranslations"("Language", "ResourceId", "Value", "ModificationDate")

SELECT 'ar', t1."ResourceId",t1."ar",CURRENT_DATE 
FROM translations_temp_1 t1;

DROP TABLE translations_temp_1; 
