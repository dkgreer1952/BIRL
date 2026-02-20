select g2.*, l2.listname, l2.description, q2.qty from
(
    select g.listid, count(g.bookid) as NumBooks, g.rank, g.ownerid from
    (
        select L2.LISTID, g2.bookid, g2.rank, g2.qty, L2.Ownerid from
        (  
            select * from
              (
                  select coalesce(l.listid, q.listid) as listId,
                  L.bookid, 
                  coalesce(L.rank, q.rank) as rank,  
                  q.qty,
                  coalesce(l.ownerid, q.ownerid) as Ownerid
                  from bookslistslink L
                  full outer join lists_qty q
                  on 
                  (
                  L.OWNERID = q.ownerid
                  and L.listid = q.listid
                  and L.rank = q.RANK
                  )
               )
        ) g2, lists L2
        where L2.LISTID = g2.listid(+) and L2.Ownerid = g2.ownerid(+)
     ) g
    group by g.listid, g.ownerid, g.rank
) g2, lists l2, lists_qty q2
where l2.listid = g2.listid and l2.ownerid = g2.ownerid
and q2.listid(+) = g2.listid and q2.ownerid(+) = g2.ownerid  and q2.rank(+) = g2.rank
and l2.ownerid='keith'
order by g2.ownerid, listname
