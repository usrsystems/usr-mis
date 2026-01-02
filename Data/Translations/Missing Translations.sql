SELECT  DISTINCT ON (t1."Value") t1."ResourceId",t1."Value",t2."ResourceKey"
FROM "LocalizationResourceTranslations" t1
INNER JOIN "LocalizationResources" t2 ON t2."Id"=t1."ResourceId"
WHERE 
t1."Language"='en' AND
t1."ResourceId" not in (
SELECT "ResourceId" FROM  "LocalizationResourceTranslations" t1 WHERE t1."Language"='ar'
)
