prompt PL/SQL Developer Export User Objects for user BIRL@BIRL_PROD
prompt Created by keith on Tuesday, November 3, 2026
set define off
spool Custom_Views.log

prompt
prompt Creating view ACQUIRED_BY_YEAR
prompt ==============================
prompt
create or replace force view ACQUIRED_BY_YEAR as
select extract (year from b.acquired) as year, b.ownerid, count(b.acquired) as numbooks from
    books b
    where b.acquired is not null
    group by extract (year from b.acquired), ownerid
    order by year;

prompt
prompt Creating view TITLESAUTHORSANDLISTS
prompt ===================================
prompt
create or replace force view TITLESAUTHORSANDLISTS as
select BOOKID,TITLE,AUTHORNAME,genre,edition,
hardcover, paperback, kindle, nook,
READ,ACQUIRED,
FIRSTPUBLISHED, PUBLISHED, ISBN,
description, comments,
createdate, moddate, NumLists, Age, OwnerId,
ABC,ABR,ABRL,ALABC,ALANBA,ATONB,BA,B4UDIE,BAN,BBC,BBTA,BCC,BCNYT,BGB,BMM,BMMO,BN,BNC,BOB,BOTC,BPLOH,BTCTW,BUNBC,CBYSHRS,CFP,CIGURL,COA,CP,DLA,ELP,EML,
EMLO,FBTW,FBYW,FCOGB,FRA,GAN,GBOTWW,GCA,GFSF,GMBP,GOBNB,GTO,HA,HC,HMR,HPB,IMBP,JOR,JTBM,LH,LHTT,LJMI,LOA,LOF,MBP,MKCRL,MLB,MLBNIE,MLNB,MLNR,MLP,MLR,NBA,NBCC,
NM,NP,NPR,NRBN,NYT,OBCL,OBNB,OCBR,OCLCCFH,OCLCTN,OLCB,OMNLH,OMRCN,OMRHF,OMRPWN,ONETH,OP,OSFFN,OTHER,OTHERS,OTSBC,OVSI,OWC,PCLCC,PHA,PP,PW,QRFB,RDBRS,
RPH,RRFCR,SFBC,TAOF,TBTAB,TCNAT,TG,TGAR,TGBOAT,TGFSN,TGOBN,"TIME",TLBD,TNLRP,TNO,TOW,TWP,UTLC,WOB
from
(

Select t.BOOKID, t.TITLE, t.authorname, t.genre, t.edition, t.hardcover, t.paperback, t.kindle, t.nook, t.acquired,
t.read, t.firstpublished, t.published, t.isbn, t.comments, dbms_lob.substr(t.description,500) as description, t.createdate, t.moddate, t.NumLists,
t.Age, t.OwnerId,
(select listname from lists where listid=BOOKSLISTSLINK.LISTID and ownerid='kathy') as listid,
decode(listid, null, null, DECODE(BOOKSLISTSLINK.RANK, null, 'X', BOOKSLISTSLINK.RANK)) as onlist
   From BIRL_TITLESANDAUTHORS t, BOOKSLISTSLINK
 Where t.BOOKID = BOOKSLISTSLINK.BOOKID(+)
 And t.OwnerId = BOOKSLISTSLINK.Ownerid(+)
 and t.OwnerId = 'kathy'
 )
 pivot(max(onlist) for listid  in('ABC' as ABC, 'ABR' as ABR, 'ABRL' as ABRL, 'ALABC' as ALABC, 'ALANBA' as ALANBA, 'ATONB' as ATONB, 'BA' as BA,
 'B4UDIE' as B4UDIE,'BAN' as BAN, 'BBC' AS BBC, 'BBTA' as BBTA, 'BCC' as BCC,'BCNYT' as BCNYT, 'BGB' as BGB, 'BMM' AS BMM, 'BMMO' AS BMMO, 'BN' as BN,
 'BNC' as BNC, 'BOB' as BOB, 'BOTC' as BOTC, 'BPLOH' as BPLOH, 'BTCTW' as BTCTW, 'BUNBC' as BUNBC, 'CBYSHRS' as CBYSHRS, 'CFP' as CFP, 'CIGURL' as CIGURL,
 'COA' as COA, 'CP' as CP, 'DLA' as DLA, 'ELP' as ELP, 'EML' as EML, 'EMLO' as EMLO, 'FBTW' as FBTW,'FBYW' as FBYW, 'FCOGB' as FCOGB,'FRA' as FRA,
 'GAN' as GAN, 'GBOTWW' as GBOTWW, 'GCA' as GCA, 'GFSF' as GFSF, 'GMBP' as GMBP, 'GOBNB' as GOBNB,'GTO' as GTO, 'HA' as HA,'HC' as HC,'HMR' as HMR,'HPB' as HPB,
 'IMBP' as IMBP, 'JOR' as JOR,'JTBM' as JTBM,'LH' as LH, 'LHTT' as LHTT,'LJMI' as LJMI, 'LOA' as LOA, 'LOF' as LOF, 'MBP' as MBP, 'MKCRL' as MKCRL,
 'MLB' AS MLB,'MLBNiE' as MLBNiE, 'MLNB' as MLNB, 'MLNR' as MLNR, 'MLP' as MLP, 'MLR' as MLR, 'NBA' as NBA, 'NBCC' as NBCC, 'NM' as NM, 'NP' as NP, 'NPR' as NPR,
 'NRBN' as NRBN, 'NYT' as NYT, 'OBCL' as OBCL, 'OBNB' as OBNB,'OCBR' as OCBR, 'OCLCCFH' as OCLCCFH,'OCLCTN' as OCLCTN, 'OLCB' as OLCB, 'OMNLH' as OMNLH,
 'OMRCN' as OMRCN,'OMRHF' as OMRHF, 'OMRPWN' as OMRPWN,'ONETH' as ONETH, 'OP' as OP,'OSFFN' as OSFFN, 'OTHER' as OTHER, 'OTHERS' as OTHERS, 'OTSBC' as OTSBC,
 'OVSI' AS OVSI, 'OWC' as OWC, 'PCLCC' as PCLCC, 'PHA' as PHA,'PP' as PP, 'PW' as PW, 'QRFB' as QRFB, 'RDBRS' as RDBRS, 'RPH' as RPH, 'RRFCR' as RRFCR,
 'SFBC' as SFBC, 'TAOF' as TAOF,'TBTAB' as TBTAB,'TCNAT' as TCNAT,'TG' as TG, 'TGAR' as TGAR, 'TGBOAT' as TGBOAT, 'TGFSN' as TGFSN,'TGOBN' as TGOBN,'TIME' as TIME,
 'TLBD' as TLBD,'TNLRP' as TNLRP, 'TNO' as TNO, 'TOW' as TOW,'TWP' as TWP,'UTLC' as UTLC, 'WOB' as WOB))
 order by authorname, title;

prompt
prompt Creating view BN_HAVENOT
prompt ========================
prompt
create or replace force view BN_HAVENOT as
select "BOOKID","TITLE","AUTHORNAME","ACQUIRED","PUBLISHED","ABRL","ALABC","B4UDIE","BAN","BBC","BBTA","BCC","BCNYT","BGB","BMM","BN","BNC","BOB","BOTC","BPLOH","BTCTW","CP","ELP","EML","EMLO","FRA","GCA","GFSF","GTO","HC","HMR","HPB","JOR","LH","LJMI","LOA","LOF","MBP","MKCRL","MLB","MLBNIE","MLNB","MLNR","MLP","MLR","NBA","NM","NP","NPR","NRBN","NYT","OBCL","OCLCTN","OLCB","OMRCN","OMRHF","OMRPWN","ONETH","OTHER","OTSBC","PP","RPH","TG","TGAR","TGOBN","TIME","TNLRP","TNO","WOB" from TITLESAUTHORSANDLISTS t
where t.BN='X' and t.ACQUIRED is null
order by t.authorname, t.title;

prompt
prompt Creating view BOOKS_ON_LISTS
prompt ============================
prompt
create or replace force view BOOKS_ON_LISTS as
select "BOOKID","TITLE","GENRE","AUTHORNAME","EDITION","HARDCOVER","PAPERBACK","KINDLE","NOOK","ACQUIRED","READ","FIRSTPUBLISHED","PUBLISHED","ISBN","COMMENTS","DESCRIPTION","THUMBNAIL_URL","PREVIEW_URL","CREATEDATE","MODDATE","OWNERID","NUMLISTS","AGE" from birl_titlesandauthors b
where b.OwnerId='kathy' and b.NumLists > 0
order by b.authorname, b.title;

prompt
prompt Creating view VW_BOOKS
prompt ======================
prompt
create or replace force view VW_BOOKS as
select b.bookid, b.title, a2.authorname, b.edition, b.firstpublished, b.published, b.hardcover, b.paperback, b.kindle, b.nook, b.acquired, b.read, b.isbn, b.createdate, b.moddate, b.OwnerId,
  (select(count(*)) from BOOKSLISTSLINK bl
  where bl.bookid = b.bookid and bl.ownerid = b.ownerid) as NumLists
   From BOOKS b,
   (
      select b2.bookid, listagg(cast(authorname as varchar2(255)), '; ') within group (order by authorname) as authorname, b2.ownerid
      from books b2, booksauthorslink al, authors a
      where
      al.ownerid(+)=b2.ownerid and al.bookid(+)=b2.bookid
      and a.authorid(+)=al.authorid and a.ownerid(+)=b2.ownerid
      group by b2.bookid, b2.ownerid
   ) a2
 where a2.ownerid=b.ownerid and a2.bookid=b.bookid;

prompt
prompt Creating view BOOKS_ON_LIST_NOT_HAVE
prompt ====================================
prompt
create or replace force view BOOKS_ON_LIST_NOT_HAVE as
Select b.bookid, b.title, b.authorname
  From VW_BOOKS b
 Where b.OwnerId='kathy' and b.NumLists > 0 and b.acquired is null
 Order By b.authorname, b.title;

prompt
prompt Creating view BOOKS_ON_NO_LIST
prompt ==============================
prompt
create or replace force view BOOKS_ON_NO_LIST as
select "BOOKID","TITLE","GENRE","AUTHORNAME","EDITION","HARDCOVER","PAPERBACK","KINDLE","NOOK","ACQUIRED","READ","FIRSTPUBLISHED","PUBLISHED","ISBN","COMMENTS","DESCRIPTION","THUMBNAIL_URL","PREVIEW_URL","CREATEDATE","MODDATE","OWNERID","NUMLISTS","AGE" from birl_titlesandauthors
where ownerid = 'KATHY' and NumLists=0
order by authorname, title;

prompt
prompt Creating view BOOKS_WITHOUT_AUTHORS
prompt ===================================
prompt
create or replace force view BOOKS_WITHOUT_AUTHORS as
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

prompt
prompt Creating view BOOKS_WITHOUT_GENRE
prompt =================================
prompt
create or replace force view BOOKS_WITHOUT_GENRE as
Select B."BOOKID",B."TITLE",B."AUTHORNAME",B."EDITION",B."FIRSTPUBLISHED",B."HARDCOVER",B."PAPERBACK",B."KINDLE",B."NOOK",B."ACQUIRED",B."READ",B."ISBN",B."MODDATE"
  From VW_BOOKS B, BOOKSGENRELINK L
 Where B.BOOKID = L.BOOKID(+)
 And B.OwnerId='kathy'
   And L.GENREID Is Null
   order by title, authorname;

prompt
prompt Creating view DUPLICATE_ISBN
prompt ============================
prompt
create or replace force view DUPLICATE_ISBN as
select bookid, title, authorname, isbn, OwnerId
from vw_books
    where isbn in
    (
        select isbn from books
        group by isbn, OwnerId having count(isbn) > 1
    )
order by isbn,authorname, title;

prompt
prompt Creating view DUPLICATE_TITLES
prompt ==============================
prompt
CREATE OR REPLACE FORCE VIEW DUPLICATE_TITLES AS
SELECT "b0"."BOOKID" "Bookid", "b0"."TITLE" "Title", "b0"."OWNERID" "Ownerid", "b0"."EDITION" "Edition", "b0"."FIRSTPUBLISHED" "Firstpublished", "b0"."ACQUIRED" "Acquired", "b0"."ISBN" "Isbn", "b0"."AUTHORNAME" "Authorname"
FROM (
    SELECT "b"."TITLE" "Title", "b"."OWNERID" "Ownerid", "b"."AUTHORNAME" "Authorname"
    FROM "BIRL"."BIRL_TITLESANDAUTHORS" "b"
    GROUP BY "b"."TITLE", "b"."OWNERID", "b"."AUTHORNAME"
    HAVING COUNT(*) > 1
) "t"
INNER JOIN "BIRL"."BIRL_TITLESANDAUTHORS" "b0" ON (((("t"."Title" = "b0"."TITLE") AND ("t"."Ownerid" = "b0"."OWNERID"))) AND ((("t"."Authorname" = "b0"."AUTHORNAME") OR ("t"."Authorname" IS NULL AND "b0"."AUTHORNAME" IS NULL))))
ORDER BY "t"."Title";

prompt
prompt Creating view GROUPSFILTERS
prompt ===========================
prompt
create or replace force view GROUPSFILTERS as
select g.group_name, f.sort_order, f.description, f.query, g.ownerid from filters f, filter_groups g
where f.ownerid=g.ownerid
and f.groupid=g.groupid
order by g.ownerid, g.sort_order, f.sort_order, f.description;

prompt
prompt Creating view KINDLE_BOOKS
prompt ==========================
prompt
create or replace force view KINDLE_BOOKS as
select "BOOKID","TITLE","AUTHORNAME","EDITION","FIRSTPUBLISHED","HARDCOVER","PAPERBACK","KINDLE","NOOK","ACQUIRED","READ","ISBN","MODDATE","OWNERID"
    from vw_books
    where ownerid='kathy' and kindle is not null
    order by authorname, title;

prompt
prompt Creating view KKG_BIRL_TITLESANDAUTHORS
prompt =======================================
prompt
create or replace force view KKG_BIRL_TITLESANDAUTHORS as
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
  From VW_BOOKS t
  order by upper(authorname), title;

prompt
prompt Creating view LISTSANDNUMBOOKS
prompt ==============================
prompt
create or replace force view LISTSANDNUMBOOKS as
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

prompt
prompt Creating view MEDIA_COUNTS
prompt ==========================
prompt
create or replace force view MEDIA_COUNTS as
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
select b.bookid, b.title, b.authorname from vw_books b
where b.bookid in
(
SELECT bookid FROM booksauthorslink
              where ownerid='kathy'
                GROUP BY bookid, ownerid HAVING count(bookid) > 1
)
and b.OwnerId='kathy'
  order by b.title;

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

prompt
prompt Creating view NO_FICTION
prompt ========================
prompt
create or replace force view NO_FICTION as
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

prompt
prompt Creating view ORIG_DUPLICATE_TITLES
prompt ===================================
prompt
create or replace force view ORIG_DUPLICATE_TITLES as
select "BOOKID","TITLE","EDITION","FIRSTPUBLISHED","HARDCOVER","PAPERBACK","KINDLE","NOOK","ACQUIRED","READ","COMMENTS","ISBN","MODDATE" from books b
where rowid in (select rowid from (select rowid, row_number() over (partition by title order by title) dup
 from books)
  where dup > 1)
  order by title;

prompt
prompt Creating view PUBLISHED_HAVE
prompt ============================
prompt
create or replace force view PUBLISHED_HAVE as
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

prompt
prompt Creating view TITLESAUTHORSANDLISTS_ACQUIRED
prompt ============================================
prompt
create or replace force view TITLESAUTHORSANDLISTS_ACQUIRED as
select BOOKID,TITLE,AUTHORNAME,genre,edition,
hardcover, paperback, kindle, nook,
READ,ACQUIRED,
FIRSTPUBLISHED, PUBLISHED, ISBN,
description, comments,
createdate, moddate, NumLists, Age, OwnerId,
ABR,ABRL,ALABC,B4UDIE,BAN,BBC,BBTA,BCC,BCNYT,BGB,BMM,BN,BNC,BOB,BOTC,BPLOH,BTCTW,COA,CP,ELP,EML,EMLO,FRA,GCA,GFSF,GTO,
HC,HMR,HPB,JOR,LH,LJMI,LOA,LOF,MBP,MKCRL,MLB,MLBNIE,MLNB,MLNR,MLP,MLR,
NBA,NM,NP,NPR,NRBN,NYT,OBCL,OCLCCFH,OCLCTN,OTHER,OTHERS,PP,TLBD,TNLRP,TNO,UTLC,WOB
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
 pivot(max(onlist) for listid  in('ABR' as ABR, 'ABRL' as ABRL, 'ALABC' as ALABC, 'B4UDIE' as B4UDIE, 'BAN' as BAN, 'BBC' AS BBC, 'BBTA' as BBTA,
 'BCC' as BCC, 'BCNYT' as BCNYT, 'BGB' as BGB, 'BMM' as BMM, 'BN' as BN, 'BNC' as BNC, 'BOB' as BOB, 'BOTC' as BOTC, 'BPLOH' as BPLOH,
 'BTCTW' as BTCTW, 'COA' as COA, 'CP' as CP, 'ELP' as ELP, 'EML' as EML, 'EMLO' as EMLO, 'FRA' as FRA, 'GCA' as GCA, 'GFSF' as GFSF, 'GTO' as GTO,
 'HC' as HC, 'HMR' as HMR, 'HPB' as HPB, 'JOR' as JOR, 'LH' as LH, 'LJMI' as LJMI, 'LOA' as LOA, 'LOF' as LOF, 'MBP' as MBP, 'MKCRL' as MKCRL,
 'MLB' AS MLB, 'MLBNiE' as MLBNiE, 'MLNB' as MLNB, 'MLNR' as MLNR, 'MLP' as MLP, 'MLR' as MLR, 'NBA' as NBA, 'NM' as NM, 'NP' as NP,
 'NPR' as NPR, 'NRBN' as NRBN, 'NYT' as NYT, 'OBCL' as OBCL, 'OCLCCFH' as OCLCCFH, 'OCLCTN' as OCLCTN, 'OLCB' as OLCB, 'OMRCN' as OMRCN,
 'OMRHF' as OMRHF, 'OMRPWN' as OMRPWN, 'ONETH' as ONETH, 'OTHER' as OTHER, 'OTHERS' as OTHERS, 'OTSBC' as OTSBC, 'PP' as PP, 'RDBRS' as RDBRS,
 'RPH' as RPH, 'RRFCR' as RRFCR, 'TG' as TG, 'TGAR' as TGAR, 'TGBOAT' AS TGBOAT,'TGOBN' as TGOBN, 'TIME' as TIME, 'TLBD' as TLBD,
 'TNLRP' as TNLRP, 'TNO' as TNO, 'UTLC' as UTLC, 'WOB' as WOB))
 order by authorname, title;

prompt
prompt Creating view UNUSED_LISTS
prompt ==========================
prompt
create or replace force view UNUSED_LISTS as
select l.listid, l.listname, l.description from BIRL.lists l
      where l.listid not in
      (
            select distinct(bl.listid) from BIRL.bookslistslink bl where bl.ownerid='kathy'
      )
      and l.ownerid='kathy'
  order by l.listname;

prompt
prompt Creating view VW_BOOKCOVERS
prompt ===========================
prompt
create or replace force view VW_BOOKCOVERS as
select t.bookid, t.title, t.preview_url, t.thumbnail_url, t.book_cover, DBMS_LOB.GETLENGTH(t.book_cover) AS blob_size, t.ownerid, t.moddate from BOOKS t
where t.book_cover is not null
order by DBMS_LOB.GETLENGTH(t.book_cover) desc;

prompt
prompt Creating view VW_BOOKSBYLISTANDRANK
prompt ===================================
prompt
create or replace force view VW_BOOKSBYLISTANDRANK as
select g2."LISTID",g2."NUMBOOKS",g2."RANK",g2."OWNERID", l2.listname, l2.description, q2.qty from
    (
        select g.listid, count(g.bookid) as NumBooks, g.rank, g.ownerid from
        (
            select L2.LISTID, g2.bookid, g2.rank, g2.qty, L2.Ownerid from
            (
                  select coalesce(l.listid, q.listid) as listId,
                  L.bookid,
                  coalesce(L.rank, q.rank) as rank,
                  q.qty,
                  coalesce(l.ownerid, q.ownerid) as Ownerid
                  from bookslistslink L
                  full outer join lists_qty q
                  on
                  (
                  L.OWNERID = q.ownerid
                  and L.listid = q.listid
                  and L.rank = q.RANK
                  )
            ) g2
            right join lists L2 on ((g2.listid = L2.LISTID) and (g2.ownerid = L2.OWNERID))
         ) g
        group by g.listid, g.ownerid, g.rank
    ) g2
    join lists l2 on ((g2.listid = l2.listid) and (g2.ownerid = l2.ownerid))
    left join lists_qty q2 on ((q2.listid = g2.listid) and (q2.ownerid = g2.ownerid) and (q2.rank = g2.rank))
    order by g2.ownerid, listname;

prompt
prompt Creating view VW_FILTERS
prompt ========================
prompt
CREATE OR REPLACE FORCE VIEW VW_FILTERS AS
SELECT     FILTER_GROUPS.GROUP_NAME, FILTER_GROUPS.SORT_ORDER AS Group_Order, FILTERS.FILTERID, FILTERS.SORT_ORDER AS Filter_Order, FILTERS.DESCRIPTION, FILTERS.QUERY, FILTER_GROUPS.OWNERID
  FROM        FILTERS, FILTER_GROUPS
  WHERE     FILTERS.GROUPID(+) = FILTER_GROUPS.GROUPID AND FILTERS.OWNERID(+) = FILTER_GROUPS.OWNERID
  ORDER BY Ownerid,Group_Order, FILTER_GROUPS.GROUP_NAME, Filter_Order, FILTERS.DESCRIPTION;

prompt
prompt Creating view VW_LOGS
prompt =====================
prompt
create or replace force view VW_LOGS as
select
t.log_id,
t.category,
t.log_level,
t.event_id,
dbms_lob.substr(t.message) as message,
t.source,
t.stacktrace,
t.log_date
from logs t;


prompt Done
spool off
set define on
