prompt PL/SQL Developer Export User Objects for user BIRL@PDBDEV2
prompt Created by keith on Monday, July 3, 2023
set define off
spool KathysViews.log

prompt
prompt Creating view ACQUIRED_BY_YEAR
prompt ==============================
prompt
create or replace force view acquired_by_year as
select extract (year from b.acquired) as year, b.ownerid, count(b.acquired) as numbooks from
    books b
    where b.acquired is not null
    group by extract (year from b.acquired), ownerid
    order by year;

prompt
prompt Creating view TITLESAUTHORSANDLISTS
prompt ===================================
prompt
create or replace force view titlesauthorsandlists as
select BOOKID,TITLE,AUTHORNAME,genre,edition,
hardcover, paperback, kindle, nook,
READ,ACQUIRED,
FIRSTPUBLISHED, PUBLISHED, ISBN,
comments,description,
createdate, moddate, NumLists, Age, OwnerId,
ABR,ABRL,ALABC,B4UDIE,BAN,BBC,BBTA,BCC,BCNYT,BGB,BMM,BN,BNC,BOB,BOTC,BPLOH,BTCTW,CP,ELP,EML,EMLO,FRA,GCA,GFSF,GTO,
HC,HMR,HPB,JOR,LH,LJMI,LOA,LOF,MBP,MKCRL,MLB,MLBNIE,MLNB,MLNR,MLP,MLR,
NBA,NM,NP,NPR,NRBN,NYT,OBCL,OCLCTN,OLCB,OMRCN,OMRHF,OMRPWN,ONETH,OTHER,OTSBC,PP,RDBRS,RPH,RRFCR,
TG,TGAR,TGOBN,"TIME",TNLRP,TNO,UTLC,WOB
from
(
Select t.BOOKID, t.TITLE, t.authorname, t.genre, t.edition, t.hardcover, t.paperback, t.kindle, t.nook, t.acquired,
t.read, t.firstpublished, t.published, t.isbn, t.comments, dbms_lob.substr(t.description,500) as description, t.createdate, t.moddate, t.NumLists, t.Age, t.OwnerId,
(select listname from lists where listid=BOOKSLISTSLINK.LISTID and ownerid='kathy') as listid,
decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist
   From BIRL_TITLESANDAUTHORS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
 And t.OwnerId = BOOKSLISTSLINK.Ownerid(+)
 and t.OwnerId = 'kathy'
 )
 pivot(max(onlist) for listid  in('ABR' as ABR, 'ABRL' as ABRL, 'ALABC' as ALABC, 'B4UDIE' as B4UDIE, 'BAN' as BAN, 'BBC' AS BBC, 'BBTA' as BBTA, 'BCC' as BCC,
 'BCNYT' as BCNYT, 'BGB' as BGB, 'BMM' AS BMM, 'BN' as BN, 'BNC' as BNC, 'BOB' as BOB, 'BOTC' as BOTC, 'BPLOH' as BPLOH, 'BTCTW' as BTCTW,
 'CP' as CP, 'ELP' as ELP, 'EML' as EML, 'EMLO' as EMLO, 'FRA' as FRA, 'GCA' as GCA, 'GFSF' as GFSF, 'GTO' as GTO, 'HC' as HC,
 'HMR' as HMR, 'HPB' as HPB, 'JOR' as JOR, 'LH' as LH, 'LJMI' as LJMI, 'LOA' as LOA, 'LOF' as LOF, 'MBP' as MBP, 'MKCRL' as MKCRL,
 'MLB' AS MLB, 'MLBNiE' as MLBNiE, 'MLNB' as MLNB, 'MLNR' as MLNR, 'MLP' as MLP, 'MLR' as MLR, 'NBA' as NBA, 'NM' as NM, 'NP' as NP,
 'NPR' as NPR, 'NRBN' as NRBN, 'NYT' as NYT, 'OBCL' as OBCL, 'OCLCTN' as OCLCTN, 'OLCB' as OLCB, 'OMRCN' as OMRCN, 'OMRHF' as OMRHF,
 'OMRPWN' as OMRPWN, 'ONETH' as ONETH, 'OTHER' as OTHER, 'OTSBC' as OTSBC, 'PP' as PP, 'RDBRS' as RDBRS, 'RPH' as RPH, 'RRFCR' as RRFCR, 'TG' as TG, 'TGAR' as TGAR,
 'TGOBN' as TGOBN, 'TIME' as TIME, 'TNLRP' as TNLRP, 'TNO' as TNO, 'UTLC' as UTLC, 'WOB' as WOB))
 order by authorname, title;
grant select on TITLESAUTHORSANDLISTS to KATHY;


prompt
prompt Creating view BN_HAVENOT
prompt ========================
prompt
create or replace force view bn_havenot as
select "BOOKID","TITLE","AUTHORNAME","ACQUIRED","PUBLISHED","ABRL","ALABC","B4UDIE","BAN","BBC","BBTA","BCC","BCNYT","BGB","BMM","BN","BNC","BOB","BOTC","BPLOH","BTCTW","CP","ELP","EML","EMLO","FRA","GCA","GFSF","GTO","HC","HMR","HPB","JOR","LH","LJMI","LOA","LOF","MBP","MKCRL","MLB","MLBNIE","MLNB","MLNR","MLP","MLR","NBA","NM","NP","NPR","NRBN","NYT","OBCL","OCLCTN","OLCB","OMRCN","OMRHF","OMRPWN","ONETH","OTHER","OTSBC","PP","RPH","TG","TGAR","TGOBN","TIME","TNLRP","TNO","WOB" from TITLESAUTHORSANDLISTS t
where t.BN='X' and t.ACQUIRED is null
order by t.authorname, t.title;
grant select on BN_HAVENOT to KATHY;


prompt
prompt Creating view BOOKS_ON_LISTS
prompt ============================
prompt
create or replace force view books_on_lists as
select "BOOKID","TITLE","GENRE","AUTHORNAME","EDITION","HARDCOVER","PAPERBACK","KINDLE","NOOK","ACQUIRED","READ","FIRSTPUBLISHED","PUBLISHED","ISBN","COMMENTS","DESCRIPTION","THUMBNAIL_URL","PREVIEW_URL","CREATEDATE","MODDATE","OWNERID","NUMLISTS","AGE" from birl_titlesandauthors b
where b.OwnerId='kathy' and b.NumLists > 0
order by b.authorname, b.title;
grant select on BOOKS_ON_LISTS to KATHY;


prompt
prompt Creating view BOOKS_ON_LIST_NOT_HAVE
prompt ====================================
prompt
create or replace force view books_on_list_not_have as
Select b.bookid, b.title, b.authorname
  From BIRL_BOOKS b
 Where b.OwnerId='kathy' and b.NumLists > 0 and b.acquired is null
 Order By b.authorname, b.title;
grant select on BOOKS_ON_LIST_NOT_HAVE to KATHY;


prompt
prompt Creating view BOOKS_ON_NO_LIST
prompt ==============================
prompt
create or replace force view books_on_no_list as
select "BOOKID","TITLE","GENRE","AUTHORNAME","EDITION","HARDCOVER","PAPERBACK","KINDLE","NOOK","ACQUIRED","READ","FIRSTPUBLISHED","PUBLISHED","ISBN","COMMENTS","DESCRIPTION","THUMBNAIL_URL","PREVIEW_URL","CREATEDATE","MODDATE","OWNERID","NUMLISTS","AGE" from birl_titlesandauthors
where ownerid = 'KATHY' and NumLists=0
order by authorname, title;
grant select on BOOKS_ON_NO_LIST to KATHY;


prompt
prompt Creating view BOOKS_WITHOUT_AUTHORS
prompt ===================================
prompt
create or replace force view books_without_authors as
Select BOOKS.BOOKID,
       BOOKS.TITLE,
       BOOKS.EDITION,
       BOOKS.FIRSTPUBLISHED,
       BOOKS.HARDCOVER,
       BOOKS.PAPERBACK,
       BOOKS.KINDLE,
       BOOKS.NOOK,
       BOOKS.ACQUIRED,
       BOOKS."READ",
       BOOKS.ISBN
  From BOOKS, BOOKSAUTHORSLINK
 Where BOOKS.Ownerid = 'kathy'
   And BOOKSAUTHORSLINK.OWNERID(+) = BOOKS.Ownerid
   And BOOKSAUTHORSLINK.BOOKID(+) = BOOKS.BOOKID
   And BOOKSAUTHORSLINK.BOOKID is null
 Order By BOOKS.TITLE;
grant select on BOOKS_WITHOUT_AUTHORS to KATHY;


prompt
prompt Creating view BOOKS_WITHOUT_GENRE
prompt =================================
prompt
create or replace force view books_without_genre as
Select BIRL_BOOKS."BOOKID",BIRL_BOOKS."TITLE",BIRL_BOOKS."AUTHORNAME",BIRL_BOOKS."EDITION",BIRL_BOOKS."FIRSTPUBLISHED",BIRL_BOOKS."HARDCOVER",BIRL_BOOKS."PAPERBACK",BIRL_BOOKS."KINDLE",BIRL_BOOKS."NOOK",BIRL_BOOKS."ACQUIRED",BIRL_BOOKS."READ",BIRL_BOOKS."ISBN",BIRL_BOOKS."MODDATE"
  From BIRL_BOOKS, BOOKSGENRELINK
 Where BIRL_BOOKS.BOOKID = BOOKSGENRELINK.BOOKID(+)
 And BIRL_BOOKS.OwnerId='kathy'
   And BOOKSGENRELINK.GENREID Is Null
   order by title, authorname;
grant select on BOOKS_WITHOUT_GENRE to KATHY;


prompt
prompt Creating view DUPLICATE_AUTHORS
prompt ===============================
prompt
CREATE OR REPLACE FORCE VIEW DUPLICATE_AUTHORS AS
select "AUTHORID","AUTHORNAME","MODDATE" from authors a
WHERE a.authorname IN (SELECT authorname FROM authors
                GROUP BY authorname,ownerid HAVING count(authorname) > 1)
And a.ownerid='kathy'
  order by authorname;
grant select on DUPLICATE_AUTHORS to KATHY;


prompt
prompt Creating view DUPLICATE_ISBN
prompt ============================
prompt
create or replace force view duplicate_isbn as
select bookid, title, authorname, isbn, OwnerId
from birl_books
    where isbn in
    (
        select isbn from books
        group by isbn, OwnerId having count(isbn) > 1
    )
order by isbn,authorname, title;
grant select on DUPLICATE_ISBN to KATHY;


prompt
prompt Creating view DUPLICATE_ISBN_REPORT
prompt ===================================
prompt
create or replace force view duplicate_isbn_report as
select bookid, title, authorname, isbn, OwnerId
from birl_books
    where isbn in
    (
        select isbn from books
        group by isbn, OwnerId having count(isbn) > 1
    )
order by isbn,authorname, title;
grant select on DUPLICATE_ISBN_REPORT to KATHY;


prompt
prompt Creating view DUPLICATE_TITLES
prompt ==============================
prompt
CREATE OR REPLACE FORCE VIEW DUPLICATE_TITLES AS
select BOOKID,TITLE, AUTHORNAME, EDITION, FIRSTPUBLISHED,ACQUIRED, ISBN, OwnerId
from birl_books
where bookid in
(
  select bookid from BOOKS
  WHERE title IN (SELECT title FROM books
                  GROUP BY title, OwnerId HAVING count(title) > 1)
)
order by title, authorname;
grant select on DUPLICATE_TITLES to KATHY;


prompt
prompt Creating view GROUPSFILTERS
prompt ===========================
prompt
create or replace force view groupsfilters as
select g.group_name, f.sort_order, f.description, f.query, g.ownerid from filters f, filter_groups g
where f.ownerid=g.ownerid
and f.groupid=g.groupid
order by g.ownerid, g.sort_order, f.sort_order, f.description;

prompt
prompt Creating view KINDLE_BOOKS
prompt ==========================
prompt
create or replace force view kindle_books as
select "BOOKID","TITLE","AUTHORNAME","EDITION","FIRSTPUBLISHED","HARDCOVER","PAPERBACK","KINDLE","NOOK","ACQUIRED","READ","ISBN","MODDATE","OWNERID"
    from birl_books
    where ownerid='kathy' and kindle is not null
    order by authorname, title;
grant select on KINDLE_BOOKS to KATHY;


prompt
prompt Creating view KKG_BIRL_TITLESANDAUTHORS
prompt =======================================
prompt
create or replace force view kkg_birl_titlesandauthors as
Select t.BOOKID, t.TITLE, t.authorname,
       t.read, t.edition, t.hardcover, t.paperback, t.kindle, t.nook,
       t.acquired, t.firstpublished, t.published, t.isbn,
       t.moddate, t.OwnerId,
       (
        select(count(BOOKSLISTSLINK.LISTID))
        from bookslistslink
         Where BOOKSLISTSLINK.BOOKID = t.BOOKID
         And BOOKSLISTSLINK.Ownerid = t.OwnerId
       ) as numlists,
       trunc(sysdate - t.moddate) as AGE
  From BIRL_BOOKS t
  order by upper(authorname), title;
grant select on KKG_BIRL_TITLESANDAUTHORS to KATHY;


prompt
prompt Creating view LISTSANDNUMBOOKS
prompt ==============================
prompt
create or replace force view listsandnumbooks as
select l.listid, l.listname, l.description, slists.NumBooks
from lists l,
(
select l2.listid, l2.ownerid, count(bl.bookid) as NumBooks from lists l2, bookslistslink bl
where bl.listid(+)=l2.listid and bl.ownerid(+)=l2.ownerid
group by l2.listid, l2.ownerid
) slists
where l.ownerid='kathy'
and slists.listid=l.listid and slists.ownerid=l.ownerid
order by l.listname;
grant select on LISTSANDNUMBOOKS to KATHY;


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
grant select on MEDIA_COUNTS to KATHY;


prompt
prompt Creating view MULTIPLE_AUTHORS
prompt ==============================
prompt
CREATE OR REPLACE FORCE VIEW MULTIPLE_AUTHORS AS
select b.bookid, b.title, b.authorname from birl_books b
where b.bookid in
(
SELECT bookid FROM booksauthorslink
              where ownerid='kathy'
                GROUP BY bookid, ownerid HAVING count(bookid) > 1
)
and b.OwnerId='kathy'
  order by b.title;
grant select on MULTIPLE_AUTHORS to KATHY;


prompt
prompt Creating view MULTIPLE_GENRES
prompt =============================
prompt
CREATE OR REPLACE FORCE VIEW MULTIPLE_GENRES AS
select b.bookid, b.title, b.authorname, b.genre from birl_titlesandauthors b
  where b.bookid in
  (
  select a.bookid from booksgenrelink a
  WHERE a.bookid IN (SELECT bookid FROM booksgenrelink
                   where ownerid='kathy'
                  GROUP BY bookid HAVING count(bookid) > 1)
  )
  and b.OwnerId='kathy'
    order by b.title;
grant select on MULTIPLE_GENRES to KATHY;


prompt
prompt Creating view NO_FICTION
prompt ========================
prompt
create or replace force view no_fiction as
select "BOOKID","TITLE","GENRE","AUTHORNAME","READ","EDITION","HARDCOVER","PAPERBACK","KINDLE","NOOK","ACQUIRED","FIRSTPUBLISHED","PUBLISHED","ISBN","COMMENTS","DESCRIPTION","THUMBNAIL_URL","PREVIEW_URL","MODDATE","NUMLISTS","AGE" from birl_titlesandauthors
    where bookid in
    (
      select distinct(g.bookid) from booksgenrelink g where g.ownerid='kathy'
      minus
      select distinct(g2.bookid) from booksgenrelink g2
      where g2.genreid in
      (
          select l.listid from lists l where l.ownerid='kathy'
          and l.listname in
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
      and g2.ownerid='kathy'
    )
    and ownerid='kathy'
order by genre, authorname;
grant select on NO_FICTION to KATHY;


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
grant select on ORIG_DUPLICATE_TITLES to KATHY;


prompt
prompt Creating view PUBLISHED_HAVE
prompt ============================
prompt
create or replace force view published_have as
Select t.TITLE,
       AUTHORS.AUTHORNAME,
       t.FIRSTPUBLISHED,
       t.ACQUIRED,
       Decode(t.ACQUIRED, Null, 'No', 'Yes') As Have
  From BOOKS t
 Inner Join BOOKSAUTHORSLINK
    On t.BOOKID = BOOKSAUTHORSLINK.BOOKID
 Inner Join AUTHORS
    On AUTHORS.AUTHORID = BOOKSAUTHORSLINK.AUTHORID
 Order By authors.authorname, t.TITLE;
grant select on PUBLISHED_HAVE to KATHY;


prompt
prompt Creating view TITLESAUTHORSANDLISTS_ACQUIRED
prompt ============================================
prompt
create or replace force view titlesauthorsandlists_acquired as
select BOOKID,TITLE,AUTHORNAME,genre,edition,
hardcover, paperback, kindle, nook,
READ,ACQUIRED,
FIRSTPUBLISHED, PUBLISHED, ISBN,
description, comments,
createdate, moddate, NumLists, Age, OwnerId,
ABR,ABRL,ALABC,B4UDIE,BAN,BBC,BBTA,BCC,BCNYT,BGB,BMM,BN,BNC,BOB,BOTC,BPLOH,BTCTW,COA,CP,ELP,EML,EMLO,FRA,GCA,GFSF,GTO,
HC,HMR,HPB,JOR,LH,LJMI,LOA,LOF,MBP,MKCRL,MLB,MLBNIE,MLNB,MLNR,MLP,MLR,
NBA,NM,NP,NPR,NRBN,NYT,OBCL,OCLCCFH,OCLCTN,PP,TLBD,TNLRP,TNO,UTLC,WOB
from
(
/*use the following for filtering*/
Select t.BOOKID, t.TITLE, t.authorname, t.genre, t.edition, t.hardcover, t.paperback, t.kindle, t.nook, t.acquired,
t.read, t.firstpublished, t.published, t.isbn, t.comments,  dbms_lob.substr(t.description,500) as description, t.createdate, t.moddate, t.NumLists, t.Age, t.OwnerId,
(select listname from lists where listid=BOOKSLISTSLINK.LISTID and ownerid='kathy') as listid,
decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist
   From BIRL_TITLESANDAUTHORS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
 And t.OwnerId = BOOKSLISTSLINK.Ownerid(+)
 and t.OwnerId = 'kathy'
 and acquired is not null
)
 pivot(max(onlist) for listid  in('ABR' as ABR, 'ABRL' as ABRL, 'ALABC' as ALABC, 'B4UDIE' as B4UDIE, 'BAN' as BAN, 'BBC' AS BBC, 'BBTA' as BBTA, 'BCC' as BCC,
 'BCNYT' as BCNYT, 'BGB' as BGB, 'BMM' as BMM, 'BN' as BN, 'BNC' as BNC, 'BOB' as BOB, 'BOTC' as BOTC, 'BPLOH' as BPLOH, 'BTCTW' as BTCTW,
 'COA' as COA, 'CP' as CP, 'ELP' as ELP, 'EML' as EML, 'EMLO' as EMLO, 'FRA' as FRA, 'GCA' as GCA, 'GFSF' as GFSF, 'GTO' as GTO, 'HC' as HC,
 'HMR' as HMR, 'HPB' as HPB, 'JOR' as JOR, 'LH' as LH, 'LJMI' as LJMI, 'LOA' as LOA, 'LOF' as LOF, 'MBP' as MBP, 'MKCRL' as MKCRL,
 'MLB' AS MLB, 'MLBNiE' as MLBNiE, 'MLNB' as MLNB, 'MLNR' as MLNR, 'MLP' as MLP, 'MLR' as MLR, 'NBA' as NBA, 'NM' as NM, 'NP' as NP,
 'NPR' as NPR, 'NRBN' as NRBN, 'NYT' as NYT, 'OBCL' as OBCL, 'OCLCCFH' as OCLCCFH, 'OCLCTN' as OCLCTN, 'OLCB' as OLCB, 'OMRCN' as OMRCN, 'OMRHF' as OMRHF,
 'OMRPWN' as OMRPWN, 'ONETH' as ONETH, 'OTHER' as OTHER, 'OTSBC' as OTSBC, 'PP' as PP, 'RDBRS' as RDBRS, 'RPH' as RPH, 'RRFCR' as RRFCR, 'TG' as TG, 'TGAR' as TGAR,
 'TGBOAT' AS TGBOAT,'TGOBN' as TGOBN, 'TIME' as TIME, 'TLBD' as TLBD, 'TNLRP' as TNLRP, 'TNO' as TNO, 'UTLC' as UTLC, 'WOB' as WOB))
 order by authorname, title;
grant select on TITLESAUTHORSANDLISTS_ACQUIRED to KATHY;


prompt
prompt Creating view TITLESAUTHORSANDLISTS_BBC
prompt =======================================
prompt
create or replace force view titlesauthorsandlists_bbc as
select
"BOOKID","TITLE","AUTHORNAME","GENRE","EDITION", "FIRSTPUBLISHED", "PUBLISHED",
"HARDCOVER", "PAPERBACK","KINDLE","NOOK",
"ACQUIRED","READ", "COMMENTS","DESCRIPTION",
 "CREATEDATE","MODDATE","NUMLISTS","AGE","OWNERID",
BBC
 from
(
Select t.BOOKID, t.TITLE, t.authorname, t.genre, t.edition, t.hardcover, t.paperback, t.kindle, t.nook, t.acquired,
t.read, t.firstpublished, t.published, t.isbn, t.comments,  dbms_lob.substr(t.description,500) as description, t.createdate, t.moddate, t.NumLists, t.Age, t.OwnerId,
(select listname from lists where listid=BOOKSLISTSLINK.LISTID and ownerid='kathy') as listid,
decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist
   From BIRL_TITLESANDAUTHORS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
 And t.OwnerId = BOOKSLISTSLINK.Ownerid(+)
 and t.OwnerId = 'kathy'
)
 pivot(max(onlist) for listid  in
 (
'BBC' as BBC
 ))
where BBC is not null;

prompt
prompt Creating view TITLESAUTHORSANDLISTS_BN
prompt ======================================
prompt
create or replace force view titlesauthorsandlists_bn as
select
"BOOKID","TITLE","AUTHORNAME","GENRE","EDITION", "FIRSTPUBLISHED", "PUBLISHED",
"HARDCOVER", "PAPERBACK","KINDLE","NOOK",
"ACQUIRED","READ", "COMMENTS","DESCRIPTION",
 "CREATEDATE","MODDATE","NUMLISTS","AGE","OWNERID",
BN,BNC
 from
(
Select t.BOOKID, t.TITLE, t.authorname, t.genre, t.edition, t.hardcover, t.paperback, t.kindle, t.nook, t.acquired,
t.read, t.firstpublished, t.published, t.isbn, t.comments, dbms_lob.substr(t.description,500) as description, t.createdate, t.moddate, t.NumLists, t.Age, t.OwnerId,
(select listname from lists where listid=BOOKSLISTSLINK.LISTID and ownerid='kathy') as listid,
decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist
   From BIRL_TITLESANDAUTHORS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
 And t.OwnerId = BOOKSLISTSLINK.Ownerid(+)
 and t.OwnerId = 'kathy'
)
 pivot(max(onlist) for listid  in
 (
'BN' as BN, 'BNC' as BNC
 ))
where BN is not null or BNC is not null;
grant select on TITLESAUTHORSANDLISTS_BN to KATHY;


prompt
prompt Creating view TITLESAUTHORSANDLISTS_BTCTW
prompt =========================================
prompt
create or replace force view titlesauthorsandlists_btctw as
select
"BOOKID","TITLE","AUTHORNAME","GENRE","EDITION", "FIRSTPUBLISHED", "PUBLISHED",
"HARDCOVER", "PAPERBACK","KINDLE","NOOK",
"ACQUIRED","READ", "COMMENTS","DESCRIPTION",
 "CREATEDATE","MODDATE","NUMLISTS","AGE","OWNERID",
BTCTW
 from
(
Select t.BOOKID, t.TITLE, t.authorname, t.genre, t.edition, t.hardcover, t.paperback, t.kindle, t.nook, t.acquired,
t.read, t.firstpublished, t.published, t.isbn, t.comments,  dbms_lob.substr(t.description,500) as description, t.createdate, t.moddate, t.NumLists, t.Age, t.OwnerId,
(select listname from lists where listid=BOOKSLISTSLINK.LISTID and ownerid='kathy') as listid,
decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist
   From BIRL_TITLESANDAUTHORS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
 And t.OwnerId = BOOKSLISTSLINK.Ownerid(+)
 and t.OwnerId = 'kathy'
)
 pivot(max(onlist) for listid  in
 (
'BTCTW' as BTCTW
 ))
where BTCTW is not null;

prompt
prompt Creating view TITLESAUTHORSANDLISTS_EML
prompt =======================================
prompt
create or replace force view titlesauthorsandlists_eml as
select
"BOOKID","TITLE","AUTHORNAME","GENRE","EDITION", "FIRSTPUBLISHED", "PUBLISHED",
"HARDCOVER", "PAPERBACK","KINDLE","NOOK",
"ACQUIRED","READ", "COMMENTS","DESCRIPTION",
 "CREATEDATE","MODDATE","NUMLISTS","AGE","OWNERID",
ELP,EML,EMLO
 from
(
Select t.BOOKID, t.TITLE, t.authorname, t.genre, t.edition, t.hardcover, t.paperback, t.kindle, t.nook, t.acquired,
t.read, t.firstpublished, t.published, t.isbn, t.comments, dbms_lob.substr(t.description,500) as description, t.createdate, t.moddate, t.NumLists, t.Age, t.OwnerId,
(select listname from lists where listid=BOOKSLISTSLINK.LISTID and ownerid='kathy') as listid,
decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist
   From BIRL_TITLESANDAUTHORS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
 And t.OwnerId = BOOKSLISTSLINK.Ownerid(+)
 and t.OwnerId = 'kathy'
)
 pivot(max(onlist) for listid  in
 (
'ELP' as ELP, 'EML' as EML, 'EMLO' as EMLO
 ))
where ELP is not null or EML is not null or EMLO is not null;
grant select on TITLESAUTHORSANDLISTS_EML to KATHY;


prompt
prompt Creating view TITLESAUTHORSANDLISTS_FOR_MBP
prompt ===========================================
prompt
create or replace force view titlesauthorsandlists_for_mbp as
select BOOKID,TITLE,AUTHORNAME,genre,
READ,FIRSTPUBLISHED,description, comments,
createdate, moddate, NumLists, Age, OwnerId,
ABR,ABRL,ALABC,B4UDIE,BAN,BBC,BBTA,BCC,BCNYT,BGB,BMM,BN,BNC,BOB,BOTC,BPLOH,BTCTW,COA,CP,ELP,EML,EMLO,FRA,GCA,GFSF,GTO,
HC,HMR,HPB,JOR,LH,LJMI,LOA,LOF,MBP,MKCRL,MLB,MLBNIE,MLNB,MLNR,MLP,MLR,
NBA,NM,NP,NPR,NRBN,NYT,OBCL,TLBD,TNLRP,TNO,UTLC,WOB
from
(
/*use the following for filtering*/
Select t.BOOKID, t.TITLE, t.authorname, t.genre, t.edition, t.hardcover, t.paperback, t.kindle, t.nook, t.acquired,
t.read, t.firstpublished, t.published, t.isbn, t.comments,  dbms_lob.substr(t.description,500) as description, t.createdate, t.moddate, t.NumLists, t.Age, t.OwnerId,
(select listname from lists where listid=BOOKSLISTSLINK.LISTID and ownerid='kathy') as listid,
decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist
   From BIRL_TITLESANDAUTHORS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
 And t.OwnerId = BOOKSLISTSLINK.Ownerid(+)
 and t.OwnerId = 'kathy'
)
 pivot(max(onlist) for listid  in('ABR' as ABR, 'ABRL' as ABRL, 'ALABC' as ALABC, 'B4UDIE' as B4UDIE, 'BAN' as BAN, 'BBC' AS BBC, 'BBTA' as BBTA, 'BCC' as BCC,
 'BCNYT' as BCNYT, 'BGB' as BGB, 'BMM' as BMM, 'BN' as BN, 'BNC' as BNC, 'BOB' as BOB, 'BOTC' as BOTC, 'BPLOH' as BPLOH, 'BTCTW' as BTCTW,
 'COA' as COA, 'CP' as CP, 'ELP' as ELP, 'EML' as EML, 'EMLO' as EMLO, 'FRA' as FRA, 'GCA' as GCA, 'GFSF' as GFSF, 'GTO' as GTO, 'HC' as HC,
 'HMR' as HMR, 'HPB' as HPB, 'JOR' as JOR, 'LH' as LH, 'LJMI' as LJMI, 'LOA' as LOA, 'LOF' as LOF, 'MBP' as MBP, 'MKCRL' as MKCRL,
 'MLB' AS MLB, 'MLBNiE' as MLBNiE, 'MLNB' as MLNB, 'MLNR' as MLNR, 'MLP' as MLP, 'MLR' as MLR, 'NBA' as NBA, 'NM' as NM, 'NP' as NP,
 'NPR' as NPR, 'NRBN' as NRBN, 'NYT' as NYT, 'OBCL' as OBCL, 'OCLCTN' as OCLCTN, 'OLCB' as OLCB, 'OMRCN' as OMRCN, 'OMRHF' as OMRHF,
 'OMRPWN' as OMRPWN, 'ONETH' as ONETH, 'OTHER' as OTHER, 'OTSBC' as OTSBC, 'PP' as PP, 'RDBRS' as RDBRS, 'RPH' as RPH, 'RRFCR' as RRFCR, 'TG' as TG, 'TGAR' as TGAR,
 'TGBOAT' AS TGBOAT,'TGOBN' as TGOBN, 'TIME' as TIME, 'TLBD' as TLBD, 'TNLRP' as TNLRP, 'TNO' as TNO, 'UTLC' as UTLC, 'WOB' as WOB))
 order by authorname, title;

prompt
prompt Creating view TITLESAUTHORSANDLISTS_MANBOOKER
prompt =============================================
prompt
create or replace force view titlesauthorsandlists_manbooker as
select
"BOOKID","TITLE","AUTHORNAME","GENRE","EDITION", "FIRSTPUBLISHED", "PUBLISHED",
"HARDCOVER", "PAPERBACK","KINDLE","NOOK",
"ACQUIRED","READ", "COMMENTS","DESCRIPTION",
 "CREATEDATE","MODDATE","NUMLISTS","AGE","OWNERID",
MBP
 from
(
Select t.BOOKID, t.TITLE, t.authorname, t.genre, t.edition, t.hardcover, t.paperback, t.kindle, t.nook, t.acquired,
t.read, t.firstpublished, t.published, t.isbn, t.comments, dbms_lob.substr(t.description,500) as description, t.createdate, t.moddate, t.NumLists, t.Age, t.OwnerId,
(select listname from lists where listid=BOOKSLISTSLINK.LISTID and ownerid='kathy') as listid,
decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist
   From BIRL_TITLESANDAUTHORS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
 And t.OwnerId = BOOKSLISTSLINK.Ownerid(+)
 and t.OwnerId = 'kathy'
)
 pivot(max(onlist) for listid  in
 (
'MBP' as MBP
 ))
where MBP is not null;

prompt
prompt Creating view TITLESAUTHORSANDLISTS_NBA
prompt =======================================
prompt
create or replace force view titlesauthorsandlists_nba as
select
"BOOKID","TITLE","AUTHORNAME","GENRE","EDITION", "FIRSTPUBLISHED", "PUBLISHED",
"HARDCOVER", "PAPERBACK","KINDLE","NOOK",
"ACQUIRED","READ", "COMMENTS","DESCRIPTION",
 "CREATEDATE","MODDATE","NUMLISTS","AGE","OWNERID",
NBA
 from
(
Select t.BOOKID, t.TITLE, t.authorname, t.genre, t.edition, t.hardcover, t.paperback, t.kindle, t.nook, t.acquired,
t.read, t.firstpublished, t.published, t.isbn, t.comments,  dbms_lob.substr(t.description,500) as description, t.createdate, t.moddate, t.NumLists, t.Age, t.OwnerId,
(select listname from lists where listid=BOOKSLISTSLINK.LISTID and ownerid='kathy') as listid,
decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist
   From BIRL_TITLESANDAUTHORS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
 And t.OwnerId = BOOKSLISTSLINK.Ownerid(+)
 and t.OwnerId = 'kathy'
)
 pivot(max(onlist) for listid  in
 (
'NBA' as NBA
 ))
where NBA is not null;

prompt
prompt Creating view UNUSED_LISTS
prompt ==========================
prompt
create or replace force view unused_lists as
select l.listid, l.listname, l.description from BIRL.lists l
      where l.listid not in
      (
            select distinct(bl.listid) from BIRL.bookslistslink bl where bl.ownerid='kathy'
      )
      and l.ownerid='kathy'
  order by l.listname;
grant select on UNUSED_LISTS to KATHY;



prompt Done
spool off
set define on
