update
(
    select lst.genreid, lst.createdate, lnk.lnk_createdate from genres lst,
    (
    select genreid, min(createdate) as lnk_createdate, ownerid from booksgenrelink
    group by genreid, ownerid
    ) lnk
    where lnk.genreid = lst.genreid and lnk.ownerid = lst.ownerid
    and createdate > lnk_createdate
)
set createdate = lnk_createdate
