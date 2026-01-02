select hc.name ,count(*) from hws_scores hs
inner join hws_constants hc on hc.id=hs.hws_constant_id 
where score is null 
group by hc.name order by count(*) desc;