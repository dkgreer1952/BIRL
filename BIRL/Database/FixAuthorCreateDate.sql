update
(
    select lst.authorid, lst.createdate, lnk.lnk_createdate from authors lst,
    (
    select authorid, min(createdate) as lnk_createdate, ownerid from booksauthorslink
    group by authorid, ownerid
    ) lnk
    where lnk.authorid = lst.authorid and lnk.ownerid = lst.ownerid
    and createdate > lnk_createdate
)
set createdate = lnk_createdate
