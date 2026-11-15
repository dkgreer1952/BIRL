select BOOKID, TITLE, AUTHORNAME, GENRE, EDITION, HARDCOVER, PAPERBACK, KINDLE, NOOK,
ACQUIRED, READ, FIRSTPUBLISHED, PUBLISHED, ISBN, NUMLISTS, CREATEDATE, MODDATE, OWNERID
from BIRL_TITLESANDAUTHORS
where 
(bookid in (select b.bookid from books b
where b.ownerid = BIRL_TITLESANDAUTHORS.OwnerId
and dbms_lob.instr(LOWER(b.description), LOWER(:search_0)) > 0)
)
and OwnerId = :OwnerId
order by moddate desc
