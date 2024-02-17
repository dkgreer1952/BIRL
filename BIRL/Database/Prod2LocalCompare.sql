Select p.*, b.BOOKID
  From BIRL_TITLESANDAUTHORS@PROD.HOME.KGREER.NET p,
       BIRL_TITLESANDAUTHORS                      b
 Where b.BOOKID(+) = p.BOOKID
   And b.OWNERID(+) = p.OWNERID
   and  (b.bookid is null or p.moddate > b.moddate)
