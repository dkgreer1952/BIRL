select b.bookid, b.title, b.createdate, lst.listname, lnk.createdate as lnk_createdate
from birl_titlesandauthors b, bookslistslink lnk, lists lst
where lnk.ownerid = b.OwnerId and lnk.bookid = b.bookid
and lst.ownerid = b.OwnerId and lst.listid = lnk.listid
and lnk.createdate < b.createdate
and b.ownerid='&ownerid'
order by b.bookid, lnk_createdate
