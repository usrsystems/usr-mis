/*Clean*/
	
COPY(Select * from Household_Data_View) TO 'C:\\Temp\\PMT_Household_Data.csv' WITH CSV HEADER;


COPY(Select * from Household_Members_Data_View) TO 'C:\\Temp\\PMT_Members_Data.csv' WITH CSV HEADER;







/*Exceptions*/
COPY(Select * from Crf_Household_Exception_View) TO 'C:\\Temp\\Crf_Household_Exception_View.csv' WITH CSV HEADER;


COPY(Select * from Crf_Household_Member_Exception_View) TO 'C:\\Temp\\Crf_Members_Exception_View.csv' WITH CSV HEADER;


COPY(Select * from crf_households t1
	left join data_validation_exceptions t2 on t2.crf_household_id=t1.id where t2.crf_household_id is null) TO 'C:\\Temp\\clean_households.csv' WITH CSV HEADER;

COPY(Select * from Crf_Household_Exception_View) TO 'C:\\Temp\\Crf_Household_Exception_View.csv' WITH CSV HEADER;


COPY(Select * from crf_households t1
	left join data_validation_exceptions t2 on t2.crf_household_id=t1.id where t2.crf_household_id is null) TO 'C:\\Temp\\clean_households.csv' WITH CSV HEADER;



COPY(Select * from crf_household_members t1
	left join data_validation_exceptions t2 on t2.crf_household_member_id=t1.id where t2.crf_household_member_id is null) TO 'C:\\Temp\\clean_members.csv' WITH CSV HEADER;





