prompt PL/SQL Developer Export User Objects for user BIRL@PDBPROD
prompt Created by keith on Sunday, March 27, 2022
set define off
spool Custom_Views.log

prompt
prompt Creating view TITLESAUTHORSANDLISTS
prompt ===================================
prompt
create or replace force view titlesauthorsandlists as
select "BOOKID","TITLE","AUTHORNAME","HAVE","READ","ACQUIRED","PUBLISHED","ABRL","ALABC","B4UDIE","BAN","BBC","BBTA","BCC","BCNYT","BGB","BMM","BN","BNC","BOB","BOTC","BPLOH","BTCTW","CP","ELP","EML","ELMO","FRA","GCA","GFSF","GTO","HC","HMR","HPB","JOR","LH","LJMI","LOA","LOF","MBP","MKCRL","MLB","MLBNIE","MLNB","MLNR","MLP","MLR","NBA","NM","NP","NPR","NRBM","NYT","OBCL","OCLCTN","OLCB","OMRCN","OMRHF","OMRPWN","ONETH","OTHER","OTSBC","PP","RPH","RRFCR","TG","TGAR","TGOBN","TIME","TNLRP","TNO","WOB" from
(
Select t.BOOKID, t.TITLE, t.authorname,
(select listname from lists where listid=BOOKSLISTSLINK.LISTID and ownerid='kathy') as listid,
decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist,
       t.have, decode(t.read, null, null, 'X') as read, t.acquired, t.published
  From BIRL_BOOKS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
 and t.OwnerId = 'kathy'
)
 pivot(max(onlist) for listid  in('ABRL' as ABRL, 'ALABC' as ALABC, 'B4UDIE' as B4UDIE, 'BAN' as BAN, 'BBC' AS BBC, 'BBTA' as BBTA, 'BCC' as BCC,
 'BCNYT' as BCNYT, 'BGB' as BGB, 'BMM' AS BMM, 'BN' as BN, 'BNC' as BNC, 'BOB' as BOB, 'BOTC' as BOTC, 'BPLOH' as BPLOH, 'BTCTW' as BTCTW,
 'CP' as CP, 'ELP' as ELP, 'EML' as EML, 'EMLO' as ELMO, 'FRA' as FRA, 'GCA' as GCA, 'GFSF' as GFSF, 'GTO' as GTO, 'HC' as HC,
 'HMR' as HMR, 'HPB' as HPB, 'JOR' as JOR, 'LH' as LH, 'LJMI' as LJMI, 'LOA' as LOA, 'LOF' as LOF, 'MBP' as MBP, 'MKCRL' as MKCRL,
 'MLB' AS MLB, 'MLBNiE' as MLBNiE, 'MLNB' as MLNB, 'MLNR' as MLNR, 'MLP' as MLP, 'MLR' as MLR, 'NBA' as NBA, 'NM' as NM, 'NP' as NP,
 'NPR' as NPR, 'NRBN' as NRBM, 'NYT' as NYT, 'OBCL' as OBCL, 'OCLCTN' as OCLCTN, 'OLCB' as OLCB, 'OMRCN' as OMRCN, 'OMRHF' as OMRHF,
 'OMRPWN' as OMRPWN, 'ONETH' as ONETH, 'OTHER' as OTHER, 'OTSBC' as OTSBC, 'PP' as PP, 'RPH' as RPH, 'RRFCR' as RRFCR, 'TG' as TG, 'TGAR' as TGAR,
 'TGOBN' as TGOBN, 'TIME' as TIME, 'TNLRP' as TNLRP, 'TNO' as TNO, 'WOB' as WOB))
 order by title;
grant select on TITLESAUTHORSANDLISTS to KATHY;


prompt
prompt Creating view BN_HAVENOT
prompt ========================
prompt
create or replace force view bn_havenot as
select "BOOKID","TITLE","AUTHORNAME","HAVE","READ","ACQUIRED","PUBLISHED","ABRL","ALABC","B4UDIE","BAN","BBC","BBTA","BCC","BCNYT","BGB","BMM","BN","BNC","BOB","BOTC","BPLOH","BTCTW","CP","ELP","EML","ELMO","FRA","GCA","GFSF","GTO","HC","HMR","HPB","JOR","LH","LJMI","LOA","LOF","MBP","MKCRL","MLB","MLBNIE","MLNB","MLNR","MLP","MLR","NBA","NM","NP","NPR","NRBM","NYT","OBCL","OCLCTN","OLCB","OMRCN","OMRHF","OMRPWN","ONETH","OTHER","OTSBC","PP","RPH","TG","TGAR","TGOBN","TIME","TNLRP","TNO","WOB" from TITLESAUTHORSANDLISTS t
where t.BN='X' and t.ACQUIRED is null
order by t.authorname, t.title;
grant select on BN_HAVENOT to KATHY;


prompt
prompt Creating view BOOKS_ON_LISTS
prompt ============================
prompt
create or replace force view books_on_lists as
Select          b.BOOKID,
                b.TITLE,
                listagg(cast(authorname as varchar2(255)), '; ') within group (order by authorname) as author,
                b.firstpublished
  From BOOKS b, AUTHORS a, BOOKSAUTHORSLINK
  where b.ownerid = 'KATHY' and a.ownerid = 'KATHY'
  and b.bookid in
  (
  select distinct(t.bookid) from BOOKSLISTSLINK t
  where t.ownerid = 'KATHY'
  and t.listid in (select l.listid from lists l where l.listname in ('MLB', 'MLBNiE', 'PP', 'B4UDIE', 'BMM') and l.ownerid='kathy')
  )
  and BOOKSAUTHORSLINK.BOOKID = b.BOOKID
  and a.AUTHORID = BOOKSAUTHORSLINK.AUTHORID
     group by b.bookid, b.title, b.firstpublished
     order by upper(author), b.title;
grant select on BOOKS_ON_LISTS to KATHY;


prompt
prompt Creating view BOOKS_ON_LIST_NOT_HAVE
prompt ====================================
prompt
create or replace force view books_on_list_not_have as
Select BOOKS.TITLE, AUTHORS.AUTHORNAME
  From BOOKS, AUTHORS, BOOKSLISTSLINK, BOOKSAUTHORSLINK
 Where BOOKS.BOOKID = BOOKSAUTHORSLINK.BOOKID
   And BOOKSAUTHORSLINK.AUTHORID = AUTHORS.AUTHORID
   And BOOKSAUTHORSLINK.BOOKID = BOOKSLISTSLINK.BOOKID
   And BOOKS.HARDCOVER Is Null
   And BOOKS.PAPERBACK Is Null
   And BOOKS.KINDLE Is Null
   And BOOKS.NOOK Is Null
   And BOOKS.ACQUIRED Is Null
 Order By AUTHORS.AUTHORNAME, BOOKS.TITLE;
grant select on BOOKS_ON_LIST_NOT_HAVE to KATHY;


prompt
prompt Creating view BOOKS_ON_NO_LIST
prompt ==============================
prompt
create or replace force view books_on_no_list as
select "BOOKID","TITLE","GENRE","AUTHORNAME","HAVE","READ","EDITION","HARDCOVER","PAPERBACK","KINDLE","NOOK","ACQUIRED","FIRSTPUBLISHED","PUBLISHED","ISBN","COMMENTS","DESCRIPTION","THUMBNAIL_URL","PREVIEW_URL","MODDATE","NUMLISTS","AGE" from birl_titlesandauthors
  where bookid in
  (
      select b.bookid from BOOKS b where b.ownerid = 'KATHY'
      minus
      select distinct(l.bookid) from bookslistslink l where l.ownerid = 'KATHY'
  )
  and ownerid = 'KATHY';
grant select on BOOKS_ON_NO_LIST to KATHY;


prompt
prompt Creating view BOOKS_WITHOUT_AUTHORS
prompt ===================================
prompt
create or replace force view books_without_authors as
Select BOOKS.BOOKID,
       BOOKS.TITLE,
       AUTHORS.AUTHORNAME,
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
   and authorname is null
 Order By BOOKS.TITLE, AUTHORS.AUTHORNAME;
grant select on BOOKS_WITHOUT_AUTHORS to KATHY;


prompt
prompt Creating view BOOKS_WITHOUT_GENRE
prompt =================================
prompt
create or replace force view books_without_genre as
Select BIRL_BOOKS."BOOKID",BIRL_BOOKS."TITLE",BIRL_BOOKS."AUTHORNAME",BIRL_BOOKS."EDITION",BIRL_BOOKS."FIRSTPUBLISHED",BIRL_BOOKS."HARDCOVER",BIRL_BOOKS."PAPERBACK",BIRL_BOOKS."KINDLE",BIRL_BOOKS."NOOK",BIRL_BOOKS."ACQUIRED",BIRL_BOOKS."READ",BIRL_BOOKS."ISBN",BIRL_BOOKS."HAVE",BIRL_BOOKS."COMMENTS",BIRL_BOOKS."MODDATE"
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
prompt Creating view KINDLE_BOOKS
prompt ==========================
prompt
create or replace force view kindle_books as
select "BOOKID","TITLE","AUTHORNAME","EDITION","FIRSTPUBLISHED","HARDCOVER","PAPERBACK","KINDLE","NOOK","ACQUIRED","READ","ISBN","HAVE","MODDATE"
    from birl_books
    where kindle is not null;
grant select on KINDLE_BOOKS to KATHY;


prompt
prompt Creating view KKG_BIRL_TITLESANDAUTHORS
prompt =======================================
prompt
create or replace force view kkg_birl_titlesandauthors as
Select t.BOOKID, t.TITLE, t.genre, t.authorname,
       t.have, t.read, t.edition, t.hardcover, t.paperback, t.kindle, t.nook,
       t.acquired, t.firstpublished, t.published, t.isbn, t.comments, t.description,
       t.thumbnail_url, t.preview_url, t.moddate, t.OwnerId,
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
CREATE OR REPLACE FORCE VIEW LISTSANDNUMBOOKS AS
SELECT "l"."LISTID" "ListId", "l"."LISTNAME" "ListName", "l"."DESCRIPTION" "Description", "l"."LISTURL" "ListUrl", (
    SELECT COUNT(*)
    FROM "BIRL"."BOOKSLISTSLINK" "b"
    WHERE (("l"."LISTID" = "b"."LISTID") AND ("l"."OWNERID" = "b"."OWNERID"))) "NumBooks", "l"."OWNERID" "OwnerId"
FROM "BIRL"."LISTS" "l"
WHERE "l"."OWNERID" <> unistr('\0054\0045\004D\0050\004C\0041\0054\0045')
ORDER BY "l"."LISTNAME";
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
select b.bookid, b.title, b.genre from birl_books b
  where b.bookid in
  (
  select a.bookid from booksgenrelink a
  WHERE a.bookid IN (SELECT bookid FROM booksgenrelink
                  GROUP BY bookid HAVING count(bookid) > 1)
  )
    order by b.title;
grant select on MULTIPLE_GENRES to KATHY;


prompt
prompt Creating view NO_FICTION
prompt ========================
prompt
create or replace force view no_fiction as
select "BOOKID","TITLE","GENRE","AUTHORNAME","HAVE","READ","EDITION","HARDCOVER","PAPERBACK","KINDLE","NOOK","ACQUIRED","FIRSTPUBLISHED","PUBLISHED","ISBN","COMMENTS","DESCRIPTION","THUMBNAIL_URL","PREVIEW_URL","MODDATE","NUMLISTS","AGE" from birl_titlesandauthors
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
prompt Creating view TITLESANDAUTHORS
prompt ==============================
prompt
create or replace force view titlesandauthors as
Select BOOKS.BOOKID,
       BOOKS.TITLE,
       AUTHORS.AUTHORNAME,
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
 Order By BOOKS.TITLE, AUTHORS.AUTHORNAME;
grant select on TITLESANDAUTHORS to KATHY;


prompt
prompt Creating view TITLESANDAUTHORS2
prompt ===============================
prompt
create or replace force view titlesandauthors2 as
select bks.title, bks.firstpublished, ats.authorname, bks.read, Decode(bks.ACQUIRED, Null, '', 'Yes') As Have
from books bks, authors ats, booksauthorslink bal
where bks.bookid = bal.bookid and ats.authorid = bal.authorid
order by ats.authorname, bks.firstpublished, bks.title;
grant select on TITLESANDAUTHORS2 to KATHY;


prompt
prompt Creating view TITLESAUTHORSANDLISTS_ACQUIRED
prompt ============================================
prompt
create or replace force view titlesauthorsandlists_acquired as
select "BOOKID","TITLE","AUTHORNAME","PUBLISHED","ACQUIRED", "B4UDIE","MLB", "MLR", "RPH", "HMR", "MBP","EML","PP","HR","HAVE","READ" from
(
Select t.BOOKID, t.TITLE, t.authorname,
(select listname from lists where listid=BOOKSLISTSLINK.LISTID and ownerid='kathy') as listid,
decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist,
       t.have, decode(t.read, null, null, 'X') as read, t.acquired, t.published
  From BIRL_BOOKS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
 and t.OwnerId = 'kathy'
)
 pivot(max(onlist) for listid  in('B4UDIE' as B4UDIE, 'MLB' AS MLB, 'MLR' as MLR, 'RPH' as RPH, 'HMR' as HMR, 'MBP' as MBP, 'EML' as EML, 'PP' as PP, 'HR' as HR))
-- order by 1000, author
;
grant select on TITLESAUTHORSANDLISTS_ACQUIRED to KATHY;


prompt
prompt Creating view TITLESAUTHORSANDLISTS_BN
prompt ======================================
prompt
create or replace force view titlesauthorsandlists_bn as
select "BOOKID","TITLE","AUTHORNAME","PUBLISHED","BMM","BN","MLB","MLR","RPH","HMR","MBP","LJMI","EML","BGB","PP","HPB","LOF","HAVE","READ" from
(
Select t.BOOKID, t.TITLE, t.authorname,
(select listname from lists where listid=BOOKSLISTSLINK.LISTID and ownerid='kathy') as listid,
decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist,
       t.have, decode(t.read, null, null, 'X') as read, t.acquired, t.published
  From BIRL_BOOKS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
 and t.OwnerId = 'kathy'
)
 pivot(max(onlist) for listid  in('BMM' AS BMM,'BN' AS "BN",'MLB' AS MLB, 'MLR' as MLR, 'RPH' as RPH, 'HMR' as HMR, 'MBP' as MBP,
 'LJMI' as LJMI, 'EML' as EML, 'BGB' as BGB,  'PP' as PP, 'HPB' as HPB, 'LOF' as LOF))
 order by title;
grant select on TITLESAUTHORSANDLISTS_BN to KATHY;


prompt
prompt Creating view TITLESAUTHORSANDLISTS_EML
prompt =======================================
prompt
create or replace force view titlesauthorsandlists_eml as
select t.BOOKID,
         t.TITLE,
         t.AUTHORNAME,
         t.HAVE,
         t.READ,
         t.ACQUIRED,
         t.PUBLISHED,
          t.ELP,
         t.EML,
         t.ELMO
    from TITLESAUTHORSANDLISTS t;
grant select on TITLESAUTHORSANDLISTS_EML to KATHY;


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
select "BOOKID","TITLE","AUTHORNAME","FIRSTPUBLISHED","MBP","EML","PP","HARDCOVER","PAPERBACK","HAVE","READ" from
(
Select t.BOOKID, t.TITLE, t.authorname, BOOKSLISTSLINK.LISTID, decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist,
      t.have, decode(t.read, null, null, 'X') as read, t.firstpublished, t.hardcover, t.paperback
  From BIRL_BOOKS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
)
 pivot(max(onlist) for listid  in('MBP' as MBP, 'EML' as EML, 'PP' as PP))
-- order by 1000, author
;
grant select on TITLESAUTHORSLISTS_MANBOOKER to KATHY;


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
