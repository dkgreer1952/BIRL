prompt PL/SQL Developer Export User Objects for user KEITH@PDBPROD
prompt Created by keith on Sunday, March 27, 2022
set define off
spool Keith.log

prompt
prompt Creating view AUTHORS_NUMBOOKS
prompt ==============================
prompt
create or replace force view authors_numbooks as
select
      a.authorid,
      a.authorname,
      count(b.bookid) as NumBooks,
      count(b.acquired) as Have,
      count(b.read) as Read,
      a.OwnerId
             from BIRL.AUTHORS a, BIRL.BOOKSAUTHORSLINK l, BIRL.books b
             where l.AUTHORID(+) = a.authorid
             and l.ownerid(+) = a.ownerid
             and b.bookid(+) = l.BOOKID
             and b.ownerid(+) = l.ownerid
      group by a.authorid, a.authorname, a.ownerid
      order by NumBooks desc, Upper(a.authorname);

prompt
prompt Creating view AUTHORS_WITHOUT_BOOKS
prompt ===================================
prompt
create or replace force view authors_without_books as
Select a.AUTHORID, a.AUTHORNAME, a.MODDATE, a.OWNERID
  From BIRL.AUTHORS a, BIRL.BOOKSAUTHORSLINK l
 Where a.AUTHORID = l.AUTHORID(+)
 and a.Ownerid = l.Ownerid(+)
   And l.BOOKID Is Null
 Order By a.AUTHORNAME;

prompt
prompt Creating view BOOKS_LISTS_REPORT
prompt ================================
prompt
create or replace force view books_lists_report as
Select          distinct(b.BOOKID),
                b.TITLE,
                listagg(cast(authorname as varchar2(255)), '; ') within group (order by authorname) over (PARTITION BY b.bookid,b.ownerid) as authorname,
                b.firstpublished,
                count(bl.listid) as numlists,
                DECODE(b.acquired, null, null, 'X') as HAVE,
                DECODE(b.read, null, null, 'X') as "READ",
                b.Ownerid
  From BIRL.BOOKS b, BIRL.AUTHORS a, BIRL.BOOKSAUTHORSLINK ba, BIRL.BOOKSLISTSLINK bl
 Where ba.BOOKID(+) = b.BOOKID
   and ba.OWNERID(+) = b.ownerid
   and bl.bookid(+) = b.bookid
   and bl.ownerid(+) = b.ownerid
   and a.AUTHORID(+) = ba.AUTHORID
   and a.ownerid(+) = ba.OWNERID
   group by b.bookid, authorname, b.title, b.firstpublished, b.acquired, b.read, b.Ownerid
   order by numlists desc, upper(authorname), b.title;

prompt
prompt Creating trigger CHANGE_DATE_FORMAT
prompt ===================================
prompt
CREATE OR REPLACE TRIGGER CHANGE_DATE_FORMAT
AFTER LOGON ON DATABASE
call DBMS_SESSION.SET_NLS('NLS_DATE_FORMAT','"MM/DD/YYYY"')
/


prompt Done
spool off
set define on
