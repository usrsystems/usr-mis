 
 
 
 CREATE OR REPLACE VIEW public.crf_household_exception_view
 AS 
 SELECT t3.description as exception,t1.exception_value,t2.*
 FROM data_validation_exceptions   t1
 INNER JOIN  crf_households   t2 ON t2.id=t1.crf_household_id 
 INNER JOIN  data_validation_rules  t3 ON t3.id=t1.data_validation_rule_id  
 ;
 /*********************************************************************************************/
 
 CREATE OR REPLACE VIEW public.crf_household_member_exception_view
 AS 
 SELECT t3.description as exception,t1.exception_value,t2.*
 FROM data_validation_exceptions   t1
 INNER JOIN  crf_household_members   t2 ON t2.id=t1.crf_household_member_id 
 INNER JOIN  data_validation_rules  t3 ON t3.id=t1.data_validation_rule_id  
 ;


/*********************************************************************************************/


 