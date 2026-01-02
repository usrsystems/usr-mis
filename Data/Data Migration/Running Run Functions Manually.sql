delete from data_validation_exceptions;

select * from check_crf_households(
'8027e130-c299-443a-8fd6-5da19f9b60ad', 1, 
 '2024-01-01'	
);

select * from check_crf_household_members(
'8027e130-c299-443a-8fd6-5da19f9b60ad', 2, 
 '2024-01-01'	
);
