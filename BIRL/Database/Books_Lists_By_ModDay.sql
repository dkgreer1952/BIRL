-- All books that have had their list(s) modified, and what list(s) were added/changed
-- in descending order of moddate
select
b."BOOKID",b."TITLE",b."AUTHORNAME",b.numlists,
b."MODDATE" as book_moddate, lists.listid, lists.listname, lnk.rank,
trunc(sysdate - lnk.moddate) as list_age,
lnk.moddate as list_moddate,
b."OWNERID"
from birl_titlesandauthors b, bookslistslink lnk, lists
where (b.bookid = lnk.bookid and b.OwnerId = lnk.ownerid) and (lists.listid = lnk.listid and lists.ownerid = lnk.ownerid)
order by trunc(b.moddate) desc, b.BOOKID, listname;
