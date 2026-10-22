update books@PROD.HOME.KGREER.NET p
set p.book_cover = (select b.book_cover from books b where p.bookid = b.bookid and p.ownerid = b.ownerid)
where p.ownerid='kathy'

