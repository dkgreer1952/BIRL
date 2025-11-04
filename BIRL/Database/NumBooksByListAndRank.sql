select lists.listname, L2.*  from
(
    select LISTID, RANK, count(*) as NumBooks, OWNERID from BOOKSLISTSLINK L1
    group by L1.LISTID, L1.Rank, L1.Ownerid
) L2, lists
where L2.OWNERID='kathy'
--and NumBooks > 1
--and LISTNAME='BMM'
and lists.listid = L2.LISTID and lists.ownerid = L2.OWNERID
ORDER BY LISTNAME, CASE
    WHEN L2.Rank IS NULL THEN 1
    ELSE 0
END DESC, L2.Rank
