update
(
    select lst.listid, lst.createdate, lnk.lnk_createdate from lists lst,
    (
    select listid, min(createdate) as lnk_createdate, ownerid from bookslistslink
    group by listid, ownerid
    ) lnk
    where lnk.listid = lst.listid and lnk.ownerid = lst.ownerid
    and createdate > lnk_createdate
)
set createdate = lnk_createdate
