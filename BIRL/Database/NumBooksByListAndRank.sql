select id, name, owner, rank, books from
(
select a.listid id, a.listname name, a.ownerid owner, b.listid, b.rank, nvl(b.numbooks, 0) books from lists a, 
    (select LISTID, RANK, count(*) NumBooks, OWNERID from BOOKSLISTSLINK L1
    group by L1.LISTID, L1.Rank, L1.Ownerid) b
where b.ownerid(+) = a.ownerid and b.listid(+) = a.listid
)
--where owner = 'keith'
--where books = 0
ORDER BY NAME, CASE
    WHEN Rank IS NULL THEN 1
    ELSE 0
END DESC, Rank
