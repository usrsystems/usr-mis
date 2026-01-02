---UpdateTypes

--update system_code_details set order_no=14 where order_no=13 and system_code_id=11;

--UpdateTypes
update system_code_details set description='Owned by Applicant' where description='Owned by a member of your household';
update system_code_details set description='Owned by another member of the household' where description='Shared with someone outside of your household';

update system_code_details set description='Darab/Acre' where system_code_id=76 and order_no=1;
update system_code_details set description='Tacab' where system_code_id=76 and order_no=2;
update system_code_details set description='Jibaal' where system_code_id=76 and order_no=3;
update system_code_details set description='Feddan' where system_code_id=76 and order_no=4;
update system_code_details set description='Kirat' where system_code_id=76 and order_no=5;
update system_code_details set code=description where system_code_id=76;

update system_code_details set description='Other' where description='Other (specify)';

update system_code_details set description='Less than 30 mins', code='Less than 30 mins' where description='less than 30 mins';
update system_code_details set description='Less than 30 mins', code='Less than 30 mins' where description='less than 30 mins';

update system_code_details 
set description='Wage, salary, commission labor, including wage work in agriculture (farming, herding, hunting, fishing, etc.)' 
where system_code_id=26 and order_no=1;


update system_code_details set description='Pre-school' where system_code_id=9 and order_no=1;
update system_code_details set description='Lower primary (class 1 - 5)' where system_code_id=9 and order_no=2;
update system_code_details set description='Upper primary (class 6 - 8)' where system_code_id=9 and order_no=3;
update system_code_details set description='Secondary (class 9 - 12)' where system_code_id=9 and order_no=4;
update system_code_details set description='Post secondary technical education' where system_code_id=9 and order_no=5;
update system_code_details set description='Other post secondary (university first degree, masters, Phd)' where system_code_id=9 and order_no=6;
update system_code_details set code=description where system_code_id=9;
update household_members set current_school_level_id=27 where current_school_level_id>27;
update household_members set highest_school_level_id=27 where highest_school_level_id>27;

--Sources of income 
update system_code_details set description='Wage/salary labor' where system_code_id=16 and order_no=1;
update system_code_details set description='Remittances(international transfers)' where system_code_id=16 and order_no=2;
update system_code_details set description='Remnittances from within the country' where system_code_id=16 and order_no=3;
update system_code_details set description='Money or in-kind support from individuals in the family / community (other than remittances)' where system_code_id=16 and order_no=4;
update system_code_details set description='Savings other investments' where system_code_id=16 and order_no=5;
update system_code_details set description='Revenues from sales of assets' where system_code_id=16 and order_no=6;
update system_code_details set description='Small family business' where system_code_id=16 and order_no=7;
update system_code_details set description='Agriculture, fishing, hunting and animal husbandry' where system_code_id=16 and order_no=8;
update system_code_details set description='Trade' where system_code_id=16 and order_no=9;
update system_code_details set description='Public safety net/social assistance' where system_code_id=16 and order_no=10;
update system_code_details set description='Formal pension' where system_code_id=16 and order_no=11;
update system_code_details set description='Humanitarian aid' where system_code_id=16 and order_no=12;
update system_code_details set description='Charity (Zakat, Sadaqa)' where system_code_id=16 and order_no=13;
--Sources of income 


delete from system_code_details where system_code_id=9 and order_no>6;

-- Floor
update system_code_details set description='Cement/Concrete' where system_code_id=83 and order_no=1;
update system_code_details set description='Tiles (ceramic)' where system_code_id=83 and order_no=2;
update system_code_details set description='Mud/Sand' where system_code_id=83 and order_no=3;
update system_code_details set description='Wood' where system_code_id=83 and order_no=4;
update system_code_details set description='Other' where system_code_id=83 and order_no=5;
update system_code_details set code=description where system_code_id=83;

--Toilet Type
update system_code_details set description='Flush/pour toilet' where system_code_id=15 and order_no=1;
update system_code_details set description='Non-flush/pour toilet latrine (VIP or slab)' where system_code_id=15 and order_no=2;
update system_code_details set description='Pit latrine' where system_code_id=15 and order_no=3;
update system_code_details set description='Shared toilet' where system_code_id=15 and order_no=4;
update system_code_details set description='Other' where system_code_id=15 and order_no=5;
update system_code_details set code=description where system_code_id=15;


update system_code_details set description='Buus/bas (hut larger than Buul often made with wood and plastic)', 
code='Buus/bas (hut larger than Buul often made with wood and plastic)' where system_code_id=11 and order_no=5;

INSERT INTO public.system_codes(code, description)
select t1.code,t1.description 
from(
select 'UpdateTypes' code,'Update Types' description 
UNION
select 'UpdateStatus' code,'Update Status' description 
UNION
select 'DR' code,'Duplicate Reason' description 
UNION
select 'GrievanceCommunicationModes' code,'Grievance Communication Modes' description 
UNION
select 'CT' code,'Chart Type' description 
UNION
select 'GB' code,'Group By' description 
UNION
select 'CommunityResidenceDuration' code,'Community Residence Duration' description 
UNION
select 'MemberStatus' code,'Member Status' description 
UNION
select 'ReturneeFrom' code,'Returnee From' description 
UNION
select 'ReturneeCountry' code,'Returnee Country' description 
UNION
select 'RefugeeCountry' code,'Refugee Origin Country' description 
UNION
select 'WaterSourceTime' code,'Time to main water source' description 
UNION
select 'IDPCamps' code,'IDP Camps' description 
UNION
select 'AgricultureActivities' code,'Agriculture Activities' description 


	) t1 left join system_codes t2 on t2.code=t1.code
where t2.code is null;

INSERT INTO public.system_code_details(system_code_id, code, description, order_no)
select t1.system_code_id,t1.code,t1.description,t1.order_no 
from(
select t1.id as system_code_id,'PermanentAddress' code,'Change of Permanent Address' description,1 order_no
	from system_codes t1 where t1.code='UpdateTypes'
	UNION
	select t1.id as system_code_id,'PhoneNumber' code,'Change of Phone Number' description,2 order_no
	from system_codes t1 where t1.code='UpdateTypes'
	UNION
	select t1.id as system_code_id,'WithdrawConsent' code,'Withdraw Consent' description,3 order_no
	from system_codes t1 where t1.code='UpdateTypes'
	
	UNION
	select t1.id as system_code_id,'Pending' code,'Pending' description,1 order_no
	from system_codes t1 where t1.code='UpdateStatus'
	UNION
	select t1.id as system_code_id,'AR' code,'Awaiting Review' description,2 order_no
	from system_codes t1 where t1.code='UpdateStatus'
	UNION
	select t1.id as system_code_id,'Approved' code,'Approved' description,3 order_no
	from system_codes t1 where t1.code='UpdateStatus'
	UNION
	select t1.id as system_code_id,'Rejected' code,'Rejected' description,4 order_no
	from system_codes t1 where t1.code='UpdateStatus'
	UNION
	select t1.id as system_code_id,'CW' code,'Consent Withdrawn' description,20 order_no
	from system_codes t1 where t1.code='HRS'
	UNION
	select t1.id as system_code_id,'GrievanceForm' code,'Grievance Form' description,1 order_no
	from system_codes t1 where t1.code='GrievanceCommunicationModes'
	UNION
	select t1.id as system_code_id,'Phone' code,'Phone' description,2 order_no
	from system_codes t1 where t1.code='GrievanceCommunicationModes'
	UNION
	select t1.id as system_code_id,'Phone' code,'Phone' description,1 order_no
	from system_codes t1 where t1.code='DR'
	UNION
	select t1.id as system_code_id,'ID' code,'National ID / other ID' description,1 order_no
	from system_codes t1 where t1.code='DR'
	UNION
	select t1.id as system_code_id,'Names' code,'Names Match' description,1 order_no
	from system_codes t1 where t1.code='DR'
	UNION
	select t1.id as system_code_id,'bar' code,'Bar' description,1 order_no
	from system_codes t1 where t1.code='CT'
	UNION
	select t1.id as system_code_id,'column' code,'Column' description,2 order_no
	from system_codes t1 where t1.code='CT'
	UNION
	select t1.id as system_code_id,'line' code,'Line' description,3 order_no
	from system_codes t1 where t1.code='CT'
	UNION
	select t1.id as system_code_id,'area' code,'Area' description,4 order_no
	from system_codes t1 where t1.code='CT'
	UNION
	select t1.id as system_code_id,'pie' code,'Pie' description,4 order_no
	from system_codes t1 where t1.code='CT'
	UNION
	select t1.id as system_code_id,'State' code,'States' description,1 order_no
	from system_codes t1 where t1.code='GB'
	UNION
	select t1.id as system_code_id,'Region' code,'Regions' description,2 order_no
	from system_codes t1 where t1.code='GB'
	UNION
	select t1.id as system_code_id,'District' code,'Districts' description,3 order_no
	from system_codes t1 where t1.code='GB'
	UNION
	select t1.id as system_code_id,'Village' code,'Villages' description,4 order_no
	from system_codes t1 where t1.code='GB'
	UNION
	select t1.id as system_code_id,'One to three months' code,'One to three months' description,1 order_no
	from system_codes t1 where t1.code='CommunityResidenceDuration'
	UNION
	select t1.id as system_code_id,'Three to six months' code,'Three to six months' description,2 order_no
	from system_codes t1 where t1.code='CommunityResidenceDuration'
	UNION
	select t1.id as system_code_id,'Six months to 12 months' code,'Six months to 12 months' description,3 order_no
	from system_codes t1 where t1.code='CommunityResidenceDuration'
	UNION
	select t1.id as system_code_id,'Over 12 months' code,'Over 12 months' description,4 order_no
	from system_codes t1 where t1.code='CommunityResidenceDuration'
	UNION
	select t1.id as system_code_id,'MemberUpdate' code,'Household member details update' description,4 order_no
	from system_codes t1 where t1.code='UpdateTypes'
	UNION
	select t1.id as system_code_id,'DeceasedMember' code,'Deceased Member' description,5 order_no
	from system_codes t1 where t1.code='UpdateTypes'
	UNION
	select t1.id as system_code_id,'DL' code,'Driver''s License' description,4 order_no
	from system_codes t1 where t1.code='IDType'
	UNION
	select t1.id as system_code_id,'Birth certificate' code,'Birth certificate' description,5 order_no
	from system_codes t1 where t1.code='IDType'
	UNION
	select t1.id as system_code_id,'Other' code,'Other' description,6 order_no
	from system_codes t1 where t1.code='IDType'
	UNION
	select t1.id as system_code_id,'None' code,'None' description,7 order_no
	from system_codes t1 where t1.code='IDType'
	UNION
	select t1.id as system_code_id,'1' code,'Active' description,1 order_no
	from system_codes t1 where t1.code='MemberStatus'
	UNION
	select t1.id as system_code_id,'2' code,'Deceased' description,2 order_no
	from system_codes t1 where t1.code='MemberStatus'
	UNION
	select t1.id as system_code_id,'InsideSomalia' code,'Inside Somalia' description,1 order_no
	from system_codes t1 where t1.code='ReturneeFrom'
	UNION
	select t1.id as system_code_id,'OutsideSomalia' code,'Outside Somalia' description,2 order_no
	from system_codes t1 where t1.code='ReturneeFrom'
	UNION
	select t1.id as system_code_id,'Kenya' code,'Kenya' description,1 order_no
	from system_codes t1 where t1.code='ReturneeCountry'
	UNION
	select t1.id as system_code_id,'Yemen' code,'Yemen' description,2 order_no
	from system_codes t1 where t1.code='ReturneeCountry'
	UNION
	select t1.id as system_code_id,'Djibouti' code,'Djibouti' description,3 order_no
	from system_codes t1 where t1.code='ReturneeCountry'
	UNION
	select t1.id as system_code_id,'Libya' code,'Libya' description,4 order_no
	from system_codes t1 where t1.code='ReturneeCountry'
	UNION
	select t1.id as system_code_id,'Sudan' code,'Sudan' description,5 order_no
	from system_codes t1 where t1.code='ReturneeCountry'
	UNION
	select t1.id as system_code_id,'Eritrea' code,'Eritrea' description,6 order_no
	from system_codes t1 where t1.code='ReturneeCountry'
	UNION
	select t1.id as system_code_id,'Other' code,'Other' description,7 order_no
	from system_codes t1 where t1.code='ReturneeCountry'
	UNION
	select t1.id as system_code_id,'Yemen' code,'Yemen' description,1 order_no
	from system_codes t1 where t1.code='RefugeeCountry'
	UNION
	select t1.id as system_code_id,'Syria' code,'Syria' description,2 order_no
	from system_codes t1 where t1.code='RefugeeCountry'	
	UNION
	select t1.id as system_code_id,'Ethiopia' code,'Ethiopia' description,3 order_no
	from system_codes t1 where t1.code='RefugeeCountry'	
	UNION
	select t1.id as system_code_id,'Other' code,'Other' description,4 order_no
	from system_codes t1 where t1.code='RefugeeCountry'	
	UNION
	select t1.id as system_code_id,'Homeless' code,'Homeless' description,13 order_no
	from system_codes t1 where t1.code='HouseTypes'
	
	UNION
	select t1.id as system_code_id,'less than 30 mins' code,'less than 30 mins' description,1 order_no
	from system_codes t1 where t1.code='WaterSourceTime'
	UNION
	select t1.id as system_code_id,'30 mins to 1 hour' code,'30 mins to 1 hour' description,2 order_no
	from system_codes t1 where t1.code='WaterSourceTime'
	UNION
	select t1.id as system_code_id,'1.5 hours to 2 hours' code,'1.5 hours to 2 hours' description,3 order_no
	from system_codes t1 where t1.code='WaterSourceTime'
	UNION
	select t1.id as system_code_id,'more than 2 hours' code,'more than 2 hours' description,4 order_no
	from system_codes t1 where t1.code='WaterSourceTime'
	UNION
	select t1.id as system_code_id,'3' code,'Owned by a person outside the household' description,3 order_no
	from system_codes t1 where t1.code='PhoneOwnership'
	
	UNION
	select t1.id as system_code_id,'Crops' code,'Forestry' description,1 order_no
	from system_codes t1 where t1.code='AgricultureActivities'
	UNION
	select t1.id as system_code_id,'Crops' code,'Crops' description,2 order_no
	from system_codes t1 where t1.code='AgricultureActivities'
	UNION
	select t1.id as system_code_id,'Fishing/Hunting' code,'Fishing/Hunting' description,3 order_no
	from system_codes t1 where t1.code='AgricultureActivities'
	UNION
	select t1.id as system_code_id,'Livestock' code,'Livestock (including Poultry)' description,4 order_no
	from system_codes t1 where t1.code='AgricultureActivities'
	
	UNION
	select t1.id as system_code_id,'Square meters' code,'Square meters' description,6 order_no
	from system_codes t1 where t1.code='UnitOfMeasure'
	UNION
	select t1.id as system_code_id,'Hectare' code,'Hectare' description,7 order_no
	from system_codes t1 where t1.code='UnitOfMeasure'
	
	UNION
	select t1.id as system_code_id,'Other' code,'Other' description,14 order_no
	from system_codes t1 where t1.code='Sources of income'
	
	
	) t1 left join system_code_details t2 on t2.code=t1.code and t2.system_code_id=t1.system_code_id
where t2.code is null order by t1.system_code_id,t1.order_no;

