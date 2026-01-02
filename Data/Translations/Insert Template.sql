INSERT INTO public."LocalizationResources"("Author","IsHidden","FromCode","IsModified","ModificationDate","ResourceKey") 

select 'Admin',false,true,false,'2021-06-23 07:37:06.799248',en from labels_translations


---English

INSERT INTO public."LocalizationResourceTranslations"(
	"Language", "ResourceId", "Value", "ModificationDate")
	select 'en',t2."Id",en,to_timestamp('2021-10-19 00:00:00', 'YYYY-MM-DD hh24:mi:ss') from labels_translations t1
	inner join "LocalizationResources" t2 on t2."ResourceKey"=t1.en
	where t2."Id" not in (
SELECT "ResourceId" FROM  "LocalizationResourceTranslations" t1 WHERE t1."Language"='en'
)



--Somalia

INSERT INTO public."LocalizationResourceTranslations"(
	"Language", "ResourceId", "Value", "ModificationDate")
	select distinct 'ar',t2."Id",so,to_timestamp('2021-10-19 00:00:00', 'YYYY-MM-DD hh24:mi:ss')
	from labels_translations t1
	inner join "LocalizationResources" t2 on t2."ResourceKey"=t1.en
	where t2."Id" not in (
SELECT "ResourceId" FROM  "LocalizationResourceTranslations" t1 WHERE t1."Language"='ar'
)



INSERT INTO public."LocalizationResourceTranslations"(
	"Language", "ResourceId", "Value", "ModificationDate")
	select 'ar',"ResourceId",somalia,'2021-10-19 00:00:00' from labels_translations
	


	INSERT INTO public."LocalizationResourceTranslations"(
	"Language", "ResourceId", "Value", "ModificationDate")
	VALUES( 'en',1814,'Login','2021-10-19 00:00:00') ;
	
INSERT INTO public."LocalizationResourceTranslations"(
"Language", "ResourceId", "Value", "ModificationDate")
VALUES ('ar',1814,'Soo-gelis','2021-10-19 00:00:00') ;