prompt PL/SQL Developer Export User Objects for user BIRL@PDBPROD
prompt Created by keith on Sunday, December 6, 2020
set define off
spool Custom_Views.log

prompt
prompt Creating view TITLESAUTHORSANDLISTS
prompt ===================================
prompt
create or replace force view titlesauthorsandlists as
select "BOOKID","TITLE","AUTHOR","PUBLISHED","1001","BBC","BMM","MLB","MLR","RPH","HMR","MBP","LJMI","EML","BGB","BN","PP","HPB","LOF","HAVE","READ" from
(
Select t.BOOKID, t.TITLE, t.author, BOOKSLISTSLINK.LISTID, decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist,
       t.have, decode(t.read, null, null, 'X') as read, t.published
  From BIRL_BOOKS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
)
 pivot(max(onlist) for listid  in('1001+' AS "1001", 'BBC' AS BBC, 'BMM' AS BMM,'MLB' AS MLB, 'MLR' as MLR, 'RPH' as RPH, 'HMR' as HMR, 'MBP' as MBP,
 'LJMI' as LJMI, 'EML' as EML, 'BGB' as BGB, 'B' || chr(38)|| 'N' AS "BN", 'PP' as PP, 'HPB' as HPB, 'LOF' as LOF))
 order by title;

prompt
prompt Creating view BN_HAVENOT
prompt ========================
prompt
create or replace force view bn_havenot as
select "BOOKID","TITLE","AUTHOR","PUBLISHED","MLB","BBC","EML","BN","PP","HPB","HAVE","READ" from TITLESAUTHORSANDLISTS t
where t.bn is not null and t.have is null
order by t.author, t.title;

prompt
prompt Creating view BOOKS_ON_LISTS
prompt ============================
prompt
create or replace force view books_on_lists as
Select          b.BOOKID,
                b.TITLE,
                listagg(cast(author as varchar2(255)), '; ') within group (order by author) as author,
                b.firstpublished
  From BOOKS b, AUTHORS, BOOKSAUTHORSLINK
 where b.bookid in
(
select distinct(t.bookid) from BOOKSLISTSLINK t
where t.listid in ('MLB', 'MLBNiE', 'PP', 'B4UDIE', 'BMM')
)
and BOOKSAUTHORSLINK.BOOKID = b.BOOKID
And AUTHORS.AUTHORID = BOOKSAUTHORSLINK.AUTHORID
   group by b.bookid, b.title, b.firstpublished
   order by upper(author), b.title;

prompt
prompt Creating view BOOKS_ON_LIST_NOT_HAVE
prompt ====================================
prompt
create or replace force view books_on_list_not_have as
Select BOOKS.TITLE, AUTHORS.AUTHOR
  From BOOKS, AUTHORS, BOOKSLISTSLINK, BOOKSAUTHORSLINK
 Where BOOKS.BOOKID = BOOKSAUTHORSLINK.BOOKID
   And BOOKSAUTHORSLINK.AUTHORID = AUTHORS.AUTHORID
   And BOOKSAUTHORSLINK.BOOKID = BOOKSLISTSLINK.BOOKID
   And BOOKS.HARDCOVER Is Null
   And BOOKS.PAPERBACK Is Null
   And BOOKS.KINDLE Is Null
   And BOOKS.NOOK Is Null
   And BOOKS.ACQUIRED Is Null
 Order By AUTHORS.AUTHOR, BOOKS.TITLE;

prompt
prompt Creating view BOOKS_ON_NO_LIST
prompt ==============================
prompt
create or replace force view books_on_no_list as
select "BOOKID","TITLE","GENRE","AUTHOR","HAVE","READ","EDITION","HARDCOVER","PAPERBACK","KINDLE","NOOK","ACQUIRED","FIRSTPUBLISHED","PUBLISHED","ISBN","COMMENTS","DESCRIPTION","THUMBNAIL_URL","PREVIEW_URL","MODDATE","NUMLISTS","AGE" from birl_titlesandauthors
  where bookid in
  (
      select b.bookid from BOOKS b
      minus
      select l.bookid from bookslistslink l
  )
  order by author;

prompt
prompt Creating view BOOKS_WITHOUT_AUTHORS
prompt ===================================
prompt
create or replace force view books_without_authors as
Select BOOKS.BOOKID,
       BOOKS.TITLE,
       AUTHORS.AUTHOR,
       BOOKS.EDITION,
       BOOKS.FIRSTPUBLISHED,
       BOOKS.HARDCOVER,
       BOOKS.PAPERBACK,
       BOOKS.KINDLE,
       BOOKS.NOOK,
       BOOKS.ACQUIRED,
       BOOKS."READ",
       BOOKS.ISBN
  From BOOKS, AUTHORS, BOOKSAUTHORSLINK
 Where BOOKS.BOOKID = BOOKSAUTHORSLINK.BOOKID(+)
   And BOOKSAUTHORSLINK.AUTHORID = AUTHORS.AUTHORID(+)
   and author is null
 Order By BOOKS.TITLE, AUTHORS.AUTHOR;

prompt
prompt Creating view BOOKS_WITHOUT_GENRE
prompt =================================
prompt
create or replace force view books_without_genre as
Select BIRL_BOOKS."BOOKID",BIRL_BOOKS."TITLE",BIRL_BOOKS."AUTHOR",BIRL_BOOKS."EDITION",BIRL_BOOKS."FIRSTPUBLISHED",BIRL_BOOKS."HARDCOVER",BIRL_BOOKS."PAPERBACK",BIRL_BOOKS."KINDLE",BIRL_BOOKS."NOOK",BIRL_BOOKS."ACQUIRED",BIRL_BOOKS."READ",BIRL_BOOKS."ISBN",BIRL_BOOKS."HAVE",BIRL_BOOKS."COMMENTS",BIRL_BOOKS."MODDATE"
  From BIRL_BOOKS, BOOKSGENRELINK
 Where BIRL_BOOKS.BOOKID = BOOKSGENRELINK.BOOKID(+)
   And BOOKSGENRELINK.GENREID Is Null
   order by title, author;

prompt
prompt Creating view DUPLICATE_AUTHORS
prompt ===============================
prompt
CREATE OR REPLACE FORCE VIEW DUPLICATE_AUTHORS AS
select "AUTHORID","AUTHOR","MODDATE" from authors a
WHERE a.author IN (SELECT author FROM authors
                GROUP BY author HAVING count(author) > 1)
  order by author;

prompt
prompt Creating view DUPLICATE_TITLES
prompt ==============================
prompt
CREATE OR REPLACE FORCE VIEW DUPLICATE_TITLES AS
select "BOOKID","TITLE","EDITION","FIRSTPUBLISHED","HARDCOVER","PAPERBACK","KINDLE","NOOK","ACQUIRED","READ","COMMENTS","ISBN","MODDATE" from BIRL.BOOKS b
WHERE b.title IN (SELECT title FROM BIRL.books
                GROUP BY title HAVING count(title) > 1)
order by title;

prompt
prompt Creating view KINDLE_BOOKS
prompt ==========================
prompt
create or replace force view kindle_books as
select "BOOKID","TITLE","AUTHOR","EDITION","FIRSTPUBLISHED","HARDCOVER","PAPERBACK","KINDLE","NOOK","ACQUIRED","READ","ISBN","HAVE","MODDATE"
    from birl_books
    where kindle is not null;

prompt
prompt Creating view MEDIA_COUNTS
prompt ==========================
prompt
create or replace force view media_counts as
select
  count(b.hardcover) as  NUM_HARDCOVER,
  count(b.paperback) as NUM_PAPERBACK,
  count(b.kindle) as NUM_KINDLE,
  count(b.nook) as NUM_NOOK
   from books b;

prompt
prompt Creating view MULTIPLE_AUTHORS
prompt ==============================
prompt
CREATE OR REPLACE FORCE VIEW MULTIPLE_AUTHORS AS
select b.bookid, b.title, b.author from birl_books b
where b.bookid in
(
SELECT bookid FROM booksauthorslink
                GROUP BY bookid HAVING count(bookid) > 1
)
  order by b.title;

prompt
prompt Creating view MULTIPLE_GENRES
prompt =============================
prompt
CREATE OR REPLACE FORCE VIEW MULTIPLE_GENRES AS
select b.bookid, b.title, b.genre from birl_books b
  where b.bookid in
  (
  select a.bookid from booksgenrelink a
  WHERE a.bookid IN (SELECT bookid FROM booksgenrelink
                  GROUP BY bookid HAVING count(bookid) > 1)
  )
    order by b.title;

prompt
prompt Creating view NO_FICTION
prompt ========================
prompt
create or replace force view no_fiction as
select "BOOKID","TITLE","GENRE","AUTHOR","HAVE","READ","EDITION","HARDCOVER","PAPERBACK","KINDLE","NOOK","ACQUIRED","FIRSTPUBLISHED","PUBLISHED","ISBN","COMMENTS","DESCRIPTION","THUMBNAIL_URL","PREVIEW_URL","MODDATE","NUMLISTS","AGE" from birl_titlesandauthors
    where bookid in
    (
      select distinct(g.bookid) from booksgenrelink g
      minus
      select distinct(g2.bookid) from booksgenrelink g2
      where g2.genreid in
      (
      'Fiction',
      'Historical Fiction',
      'Science Fiction',
      'Literary Fiction',
      'Children''s Fiction',
      'Mythology',
      'Fantasy'
      )
    )
order by genre, author;

prompt
prompt Creating view ORIG_DUPLICATE_TITLES
prompt ===================================
prompt
create or replace force view orig_duplicate_titles as
select "BOOKID","TITLE","EDITION","FIRSTPUBLISHED","HARDCOVER","PAPERBACK","KINDLE","NOOK","ACQUIRED","READ","COMMENTS","ISBN","MODDATE" from books b
where rowid in (select rowid from (select rowid, row_number() over (partition by title order by title) dup
 from books)
  where dup > 1)
  order by title;

prompt
prompt Creating view PUBLISHED_HAVE
prompt ============================
prompt
create or replace force view published_have as
Select t.TITLE,
       AUTHORS.AUTHOR,
       t.FIRSTPUBLISHED,
       t.ACQUIRED,
       Decode(t.ACQUIRED, Null, 'No', 'Yes') As Have
  From BOOKS t
 Inner Join BOOKSAUTHORSLINK
    On t.BOOKID = BOOKSAUTHORSLINK.BOOKID
 Inner Join AUTHORS
    On AUTHORS.AUTHORID = BOOKSAUTHORSLINK.AUTHORID
 Order By authors.author, t.TITLE;

prompt
prompt Creating view TITLESANDAUTHORS
prompt ==============================
prompt
create or replace force view titlesandauthors as
Select BOOKS.BOOKID,
       BOOKS.TITLE,
       AUTHORS.AUTHOR,
       BOOKS.EDITION,
       BOOKS.FIRSTPUBLISHED,
       BOOKS.HARDCOVER,
       BOOKS.PAPERBACK,
       BOOKS.KINDLE,
       BOOKS.NOOK,
       BOOKS.ACQUIRED,
       BOOKS."READ",
       BOOKS.ISBN,
       dbms_lob.substr(comments, 4000, 1) comments
  From BOOKS, AUTHORS, BOOKSAUTHORSLINK
 Where BOOKS.BOOKID = BOOKSAUTHORSLINK.BOOKID(+)
   And BOOKSAUTHORSLINK.AUTHORID = AUTHORS.AUTHORID(+)
 Order By BOOKS.TITLE, AUTHORS.AUTHOR;

prompt
prompt Creating view TITLESANDAUTHORS2
prompt ===============================
prompt
create or replace force view titlesandauthors2 as
select bks.title, bks.firstpublished, ats.author, bks.read, Decode(bks.ACQUIRED, Null, '', 'Yes') As Have
from books bks, authors ats, booksauthorslink bal
where bks.bookid = bal.bookid and ats.authorid = bal.authorid
order by ats.author, bks.firstpublished, bks.title;

prompt
prompt Creating view TITLESAUTHORSANDLISTS_ACQUIRED
prompt ============================================
prompt
create or replace force view titlesauthorsandlists_acquired as
select "BOOKID","TITLE","AUTHOR","FIRSTPUBLISHED","ACQUIRED", "1001","MBP","EML","PP","HR","HAVE","READ" from
(
Select t.BOOKID, t.TITLE, t.author, BOOKSLISTSLINK.LISTID, decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist,
       t.have, decode(t.read, null, null, 'X') as read, t.firstpublished, t.acquired
  From BIRL_BOOKS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
)
 pivot(max(onlist) for listid  in('1001+' AS "1001", 'MLB' AS MLB, 'MLR' as MLR, 'RPH' as RPH, 'HMR' as HMR, 'MBP' as MBP, 'EML' as EML, 'PP' as PP, 'HR' as HR))
-- order by 1000, author
;

prompt
prompt Creating view TITLESAUTHORSANDLISTS_EML
prompt =======================================
prompt
create or replace force view titlesauthorsandlists_eml as
select "BOOKID","TITLE","AUTHOR","FIRSTPUBLISHED","MLB","MLR","MLNB","MLNR","RPH"
       ,"MBP","EML","EMLO","PP","CP","BOTC","NRBN","HAVE","READ", "COMMENTS", "MODDATE", "OWNERID" from
(
Select t.BOOKID, t.TITLE, t.author, BOOKSLISTSLINK.LISTID, decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist,
       t.have, decode(t.read, null, null, 'X') as read, t.firstpublished, t. comments, t.moddate, t.ownerid
  From BIRL_BOOKS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
       and t.OWNERID = BOOKSLISTSLINK.OWNERID(+)
)
 pivot(max(onlist) for listid  in('MLB' AS MLB, 'MLR' as MLR, 'MLNB' as MLNB, 'MLNR' as MLNR
         , 'RPH' as RPH, 'MBP' as MBP, 'EML' as EML, 'EMLO' as EMLO,'PP' as PP, 'CP' as CP, 'BOTC' as BOTC,'NRBN' as NRBN, 'OWNERID' as OWNER))
 order by title;

prompt
prompt Creating view TITLESAUTHORSANDLISTS_TEST
prompt ========================================
prompt
create or replace force view titlesauthorsandlists_test as
select "BOOKID","TITLE","AUTHOR","GENRE","EDITION","FIRSTPUBLISHED","PUBLISHED","HARDCOVER","PAPERBACK","KINDLE","NOOK","ACQUIRED","READ","ISBN","HAVE","COMMENTS","DESCRIPTION","MODDATE","NUMLISTS","B4UDIE","MLB","MLR","MLNB","MLNR","MLBNIE","RPH","HMR","MBP","LJMI","BBC","EML","ELP","BGB","BN","PP","BMM","HPB","LOF","BAN","HC","LOA","NBA","CP","MLP","NP","TG","TGAR","TIME","ONETH" from
(
Select t.BOOKID, t.TITLE, t.genre, t.author, BOOKSLISTSLINK.LISTID, decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist,
       t.have, t.read, t.edition, t.hardcover, t.paperback, t.kindle, t.nook, t.acquired, t.firstpublished, t.published, t.isbn, t.comments, t.description, t.moddate,
       count(BOOKSLISTSLINK.LISTID) over (partition by t.BOOKID order by t.BOOKID range unbounded preceding) NUMLISTS
  From BIRL_BOOKS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
)
 pivot(max(onlist) for listid  in('B4UDIE' AS B4UDIE, 'MLB' AS MLB, 'MLR' as MLR, 'RPH' as RPH, 'HMR' as HMR, 'MBP' as MBP,
 'LJMI' as LJMI, 'BBC' as BBC, 'EML' as EML, 'ELP' as ELP, 'BGB' as BGB, 'BN' AS BN, 'PP' as PP, 'BMM' as BMM,
 'HPB' as HPB, 'LOF' as LOF, 'BAN' as BAN, 'HC' as HC, 'LOA' as LOA,'MLNB' as MLNB,'NBA' as NBA, 'CP' as CP, 'MLBNiE' as MLBNIE,
 'MLNR' as MLNR, 'MLP' as MLP, 'NP' as NP, 'TG' as TG, 'TGAR' as TGAR, 'TIME' as TIME, 'ONETH' as ONETH))
 order by author, title;

prompt
prompt Creating view TITLESAUTHORSLISTS_MANBOOKER
prompt ==========================================
prompt
create or replace force view titlesauthorslists_manbooker as
select "BOOKID","TITLE","AUTHOR","FIRSTPUBLISHED","MBP","EML","PP","HARDCOVER","PAPERBACK","HAVE","READ" from
(
Select t.BOOKID, t.TITLE, t.author, BOOKSLISTSLINK.LISTID, decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist,
      t.have, decode(t.read, null, null, 'X') as read, t.firstpublished, t.hardcover, t.paperback
  From BIRL_BOOKS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
)
 pivot(max(onlist) for listid  in('MBP' as MBP, 'EML' as EML, 'PP' as PP))
-- order by 1000, author
;

prompt
prompt Creating view TITLESAUTHORSLISTS_NBA
prompt ====================================
prompt
create or replace force view titlesauthorslists_nba as
select "BOOKID","TITLE","AUTHOR","FIRSTPUBLISHED","EML","MLB","MLR","NBA","PP","HARDCOVER","PAPERBACK","HAVE","READ" from
(
Select t.BOOKID, t.TITLE, t.author, BOOKSLISTSLINK.LISTID, decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist,
      t.have, decode(t.read, null, null, 'X') as read, t.firstpublished, t.hardcover, t.paperback
  From BIRL_BOOKS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
)
 pivot(max(onlist) for listid  in( 'EML' as EML, 'MLB' as MLB, 'MLR' as MLR, 'NBA' as NBA, 'PP' as PP ))
-- order by 1000, author
;

prompt
prompt Creating view TITLES_AUTHORS_LISTS_BBC
prompt ======================================
prompt
create or replace force view titles_authors_lists_bbc as
select "BOOKID","TITLE","AUTHOR","PUBLISHED","BBC","TBR","BMM","MLB","RPH","HMR","MBP","EML","PP","LOF","HAVE","READ" from
(
Select t.BOOKID, t.TITLE, t.author, BOOKSLISTSLINK.LISTID, decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist,
       t.have, decode(t.read, null, null, 'X') as read, t.published
  From BIRL_BOOKS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
)
 pivot(max(onlist) for listid  in('BBC' AS BBC, 'TBR' AS TBR, 'BMM' AS BMM,'MLB' AS MLB, 'RPH' as RPH, 'HMR' as HMR, 'MBP' as MBP,
 'EML' as EML, 'PP' as PP, 'LOF' as LOF))
 order by title;

prompt
prompt Creating view TITLES_AUTHORS_LISTS_BTCTW
prompt ========================================
prompt
create or replace force view titles_authors_lists_btctw as
select "BOOKID","TITLE","AUTHOR","PUBLISHED","BBC","BTCTW","TBR","BMM","MLB","MBP","EML","PP","LOF","HAVE","READ" from
(
Select t.BOOKID, t.TITLE, t.author, BOOKSLISTSLINK.LISTID, decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist,
       t.have, decode(t.read, null, null, 'X') as read, t.published
  From BIRL_BOOKS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
)
 pivot(max(onlist) for listid  in('BBC' AS BBC, 'BTCTW' AS BTCTW, 'TBR' AS TBR, 'BMM' AS BMM,'MLB' AS MLB, 'MBP' as MBP,
 'EML' as EML, 'PP' as PP, 'LOF' as LOF))
 order by title;

prompt
prompt Creating view UNUSED_LISTS
prompt ==========================
prompt
create or replace force view unused_lists as
select l.name, l.description from BIRL.lists l
      where l.name not in
      (
            select distinct(bl.listid) from BIRL.bookslistslink bl
      )
  order by l.name;


prompt Done
spool off
set define on
