/*select * from USRHouseholdsTemplate where Generated=1

select * from USRHouseholdsTemplate where Generated is not null

select * from USRHouseholdMembersTemplate where HouseholdId is not null


update USRHouseholdsTemplate set Generated=0
update USRHouseholdMembersTemplate set Generated=0,HouseholdId=null


delete from enumerator_test_data;
delete from enumerator_test_data_detail;

update USRHouseholdsTemplate set IdentityNumber=CONVERT(numeric(16,0), CAST(IdentityNumber AS FLOAT))

select top 100 MonthMainActivity,* from USRHouseholdMembersTemplate where MonthMainActivity='including wage'
*/
declare @keyword varchar(50)='fishing'

update USRHouseholdMembersTemplate 
set MonthMainActivity ='Wage labor, including wage work in agriculture (farming, herding, hunting, fishing, etc.)',
YearMainActivity ='Wage labor, including wage work in agriculture (farming, herding, hunting, fishing, etc.)'
where MonthMainActivity= @keyword or YearMainActivity= @keyword 