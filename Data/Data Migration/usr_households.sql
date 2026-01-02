delete from usr_households;
ALTER SEQUENCE usr_households_seq RESTART WITH 1;

INSERT INTO public.usr_households(household_id, welfare_score)
SELECT t1.id,t1.welfare_score FROM households t1;
