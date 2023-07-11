--Disable triggers first!

update 
(
    select b.bookid, b.title, b.createdate, lnk.lnk_mincreate, b.ownerid from books b,
    (
        select bookid, min(createdate) as lnk_mincreate, ownerid  from booksauthorslink
        group by ownerid, bookid
    ) lnk
    where b.ownerid = lnk.ownerid and b.bookid = lnk.bookid
    and b.createdate > lnk.lnk_mincreate
    and b.ownerid = '&ownerid'
)
set createdate = lnk_mincreate;

update 
(
    select b.bookid, b.title, b.createdate, lnk.lnk_mincreate, b.ownerid from books b,
    (
        select bookid, min(createdate) as lnk_mincreate, ownerid  from bookslistslink
        group by ownerid, bookid
    ) lnk
    where b.ownerid = lnk.ownerid and b.bookid = lnk.bookid
    and b.createdate > lnk.lnk_mincreate
    and b.ownerid = '&ownerid'
)
set createdate = lnk_mincreate;

update 
(
    select b.bookid, b.title, b.createdate, lnk.lnk_mincreate, b.ownerid from books b,
    (
        select bookid, min(createdate) as lnk_mincreate, ownerid  from booksgenrelink
        group by ownerid, bookid
    ) lnk
    where b.ownerid = lnk.ownerid and b.bookid = lnk.bookid
    and b.createdate > lnk.lnk_mincreate
    and b.ownerid = '&ownerid'
)
set createdate = lnk_mincreate;

commit;