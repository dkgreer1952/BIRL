prompt PL/SQL Developer Export User Objects for user BIRL@PDBDEV2
prompt Created by keith on Saturday, February 5, 2022
set define off
spool BIRL_Create.log

prompt
prompt Creating table AUTHORS
prompt ======================
prompt
create table AUTHORS
(
  authorid    NUMBER(10) not null,
  author      NVARCHAR2(255) not null,
  born        VARCHAR2(25),
  died        VARCHAR2(25),
  description NCLOB,
  ownerid     NVARCHAR2(256) not null,
  moddate     DATE not null
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
create unique index UK_AUTHOR on AUTHORS (UPPER(AUTHOR), OWNERID)
  tablespace INDX
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
alter table AUTHORS
  add constraint PK_AUTHORID primary key (AUTHORID, OWNERID)
  using index 
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 128K
    next 1M
    minextents 1
    maxextents unlimited
  );

prompt
prompt Creating table BIRLCONFIG
prompt =========================
prompt
create table BIRLCONFIG
(
  configcategory VARCHAR2(25) not null,
  config_key     VARCHAR2(25) not null,
  config_value   VARCHAR2(2048),
  ownerid        VARCHAR2(256) not null,
  sortdir        VARCHAR2(4) default 'NA' not null
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
alter table BIRLCONFIG
  add constraint PK_CONFIG primary key (CONFIGCATEGORY, CONFIG_KEY, OWNERID, SORTDIR)
  using index 
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
alter table BIRLCONFIG
  add constraint CK_SORTDIR
  check (SORTDIR in ('ASC', 'DESC', 'NA'));

prompt
prompt Creating table BOOKS
prompt ====================
prompt
create table BOOKS
(
  bookid         NUMBER(10) not null,
  title          NVARCHAR2(255) not null,
  edition        VARCHAR2(20),
  firstpublished VARCHAR2(20),
  published      VARCHAR2(20),
  hardcover      VARCHAR2(10),
  paperback      VARCHAR2(10),
  kindle         VARCHAR2(10),
  nook           VARCHAR2(10),
  acquired       DATE,
  read           DATE,
  isbn           VARCHAR2(30),
  comments       NVARCHAR2(1000),
  description    NCLOB,
  thumbnail_url  VARCHAR2(1024),
  preview_url    VARCHAR2(1024),
  ownerid        NVARCHAR2(256) not null,
  moddate        DATE not null
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
create index IDX_TITLE on BOOKS (TITLE, OWNERID)
  tablespace INDX
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
alter table BOOKS
  add constraint PK_BOOKID primary key (BOOKID, OWNERID)
  using index 
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 256K
    next 1M
    minextents 1
    maxextents unlimited
  );

prompt
prompt Creating table BOOKSAUTHORSLINK
prompt ===============================
prompt
create table BOOKSAUTHORSLINK
(
  bookid   NUMBER(10) not null,
  authorid NUMBER(10) not null,
  ownerid  NVARCHAR2(256) not null,
  moddate  DATE not null
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
alter table BOOKSAUTHORSLINK
  add constraint PK_BOOKSAUTHORS primary key (BOOKID, AUTHORID, OWNERID)
  using index 
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 256K
    next 1M
    minextents 1
    maxextents unlimited
  );
alter table BOOKSAUTHORSLINK
  add constraint FK_AUTHOR_BOOK foreign key (BOOKID, OWNERID)
  references BOOKS (BOOKID, OWNERID) on delete cascade;
alter table BOOKSAUTHORSLINK
  add constraint FK_BOOK_AUTHOR foreign key (AUTHORID, OWNERID)
  references AUTHORS (AUTHORID, OWNERID) on delete cascade;

prompt
prompt Creating table GENRES
prompt =====================
prompt
create table GENRES
(
  genre   VARCHAR2(25) not null,
  ownerid NVARCHAR2(256) not null,
  moddate DATE not null
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
alter table GENRES
  add constraint PK_GENRE primary key (GENRE, OWNERID)
  using index 
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
alter table GENRES
  add constraint CHK_GENRE
  check (regexp_like(genre, '^[a-zA-Z][0-9a-zA-Z\ ]+'));

prompt
prompt Creating table BOOKSGENRELINK
prompt =============================
prompt
create table BOOKSGENRELINK
(
  bookid  NUMBER(10) not null,
  genreid VARCHAR2(25) not null,
  ownerid NVARCHAR2(256) not null,
  moddate DATE
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
create unique index PK_BOOKGENRE on BOOKSGENRELINK (BOOKID, GENREID, OWNERID)
  tablespace INDX
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
alter table BOOKSGENRELINK
  add constraint PK_GENRELINK primary key (BOOKID, GENREID, OWNERID);
alter table BOOKSGENRELINK
  add constraint FK_BOOK_GENRE foreign key (GENREID, OWNERID)
  references GENRES (GENRE, OWNERID) on delete cascade;
alter table BOOKSGENRELINK
  add constraint FK_GENRE_BOOK foreign key (BOOKID, OWNERID)
  references BOOKS (BOOKID, OWNERID) on delete cascade;

prompt
prompt Creating table LISTS
prompt ====================
prompt
create table LISTS
(
  name        VARCHAR2(10) not null,
  description VARCHAR2(255),
  listurl     VARCHAR2(255),
  ownerid     NVARCHAR2(256) not null,
  moddate     DATE not null
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
create unique index IDX_LISTNAME on LISTS (NAME, OWNERID)
  tablespace INDX
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
alter table LISTS
  add constraint PK_LISTID primary key (NAME, OWNERID);
alter table LISTS
  add constraint CHK_LISTS
  check (regexp_like(name, '^[a-zA-Z][0-9a-zA-Z]+$'));

prompt
prompt Creating table BOOKSLISTSLINK
prompt =============================
prompt
create table BOOKSLISTSLINK
(
  bookid  NUMBER(10) not null,
  listid  VARCHAR2(10) not null,
  rank    NUMBER(10),
  ownerid NVARCHAR2(256) not null,
  moddate DATE not null
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
create unique index PK_BOOKSLISTS on BOOKSLISTSLINK (BOOKID, LISTID, OWNERID)
  tablespace INDX
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
alter table BOOKSLISTSLINK
  add constraint PK_LISTSLINK primary key (BOOKID, LISTID, OWNERID);
alter table BOOKSLISTSLINK
  add constraint FK_BOOK_LIST foreign key (LISTID, OWNERID)
  references LISTS (NAME, OWNERID) on delete cascade;
alter table BOOKSLISTSLINK
  add constraint FK_LIST_BOOK foreign key (BOOKID, OWNERID)
  references BOOKS (BOOKID, OWNERID) on delete cascade;

prompt
prompt Creating table FILTERS
prompt ======================
prompt
create table FILTERS
(
  filterid    NUMBER(10) not null,
  description VARCHAR2(50) not null,
  filter      VARCHAR2(2048),
  ownerid     VARCHAR2(256) not null
)
tablespace USERS
  pctfree 10
  initrans 1
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
create unique index UK_FILTERDESC on FILTERS (DESCRIPTION, OWNERID)
  tablespace INDX
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
alter table FILTERS
  add constraint PK_FILTERS primary key (FILTERID, OWNERID)
  using index 
  tablespace USERS
  pctfree 10
  initrans 2
  maxtrans 255
  storage
  (
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );

prompt
prompt Creating view BIRL_AUTHORS_NUMBOOKS
prompt ===================================
prompt
create or replace force view birl_authors_numbooks as
select
      a.authorid,
      a.author,
      count(b.bookid) as NumBooks,
      count(b.acquired) as Have,
      count(b.read) as Read,
      a.OwnerId
             from AUTHORS a, BOOKSAUTHORSLINK l, books b
             where l.AUTHORID(+) = a.authorid
             and l.ownerid(+) = a.ownerid
             and b.bookid(+) = l.BOOKID
             and b.ownerid(+) = l.ownerid
      group by a.authorid, a.author, a.ownerid
      order by NumBooks desc, Upper(a.author);

prompt
prompt Creating view BIRL_AUTHORS_WITHOUT_BOOKS
prompt ========================================
prompt
create or replace force view birl_authors_without_books as
Select AUTHORS.AUTHORID, AUTHORS.AUTHOR, AUTHORS.MODDATE, AUTHORS.OWNERID
  From AUTHORS, BOOKSAUTHORSLINK
 Where AUTHORS.AUTHORID = BOOKSAUTHORSLINK.AUTHORID(+)
 and AUTHORS.Ownerid = BOOKSAUTHORSLINK.Ownerid(+)
   And BOOKSAUTHORSLINK.BOOKID Is Null
 Order By AUTHORS.AUTHOR;

prompt
prompt Creating view BIRL_BOOKS
prompt ========================
prompt
create or replace force view birl_books as
select bookid, title, author, listagg(genre, '; ') within group (order by genre) as genre, edition, firstpublished, published, hardcover, paperback, kindle, nook, acquired, read, isbn, have, comments, description, thumbnail_url, preview_url, moddate, OwnerId  from
(
    select bookid, title, listagg(cast(author as varchar2(255)), '; ') within group (order by author) as author, genreid as genre, edition, firstpublished, published, hardcover, paperback, kindle, nook, acquired, read, isbn, have, comments, description, thumbnail_url, preview_url, moddate, OwnerId
        from
        (
            Select books.BOOKID, TITLE, AUTHORS.AUTHOR, EDITION, FIRSTPUBLISHED, PUBLISHED, booksgenrelink.genreid,
                   HARDCOVER, PAPERBACK,Kindle, Nook, acquired,read,isbn, DECODE(acquired, null, null, 'X') as HAVE,
                   comments, dbms_lob.substr(books.description,500) as description,
                   thumbnail_url, preview_url, books.moddate, books.OwnerId
              From BOOKS, AUTHORS, BOOKSAUTHORSLINK, booksgenrelink
             Where BOOKS.BOOKID = BOOKSAUTHORSLINK.BOOKID(+)
               And BOOKS.Ownerid = BOOKSAUTHORSLINK.OWNERID(+)
               And BOOKSAUTHORSLINK.AUTHORID = AUTHORS.AUTHORID(+)
               And BOOKSAUTHORSLINK.Ownerid = AUTHORS.OWNERID(+)
               And BOOKS.BOOKID = booksgenrelink.bookid(+)
               And BOOKS.OWNERID = booksgenrelink.ownerid(+)
         )
         group by bookid, title, genreid, edition, firstpublished, published, hardcover, paperback, kindle, nook, acquired, read, isbn, have, comments, description, thumbnail_url, preview_url, moddate, OwnerId
)  group by bookid, title, author, edition, firstpublished, published, hardcover, paperback, kindle, nook, acquired, read, isbn, have, comments, description, thumbnail_url, preview_url, moddate, OwnerId
     order by title;

prompt
prompt Creating view BIRL_BOOKS_LISTS_REPORT
prompt =====================================
prompt
create or replace force view birl_books_lists_report as
Select          distinct(b.BOOKID),
                b.TITLE,
                listagg(cast(author as varchar2(255)), '; ') within group (order by author) over (PARTITION BY b.bookid,b.ownerid) as author,
                b.firstpublished,
                count(l.listid) as numlists,
                DECODE(b.acquired, null, null, 'X') as HAVE,
                DECODE(b.read, null, null, 'X') as "READ",
                b.Ownerid
  From BOOKS b, AUTHORS, BOOKSAUTHORSLINK, BOOKSLISTSLINK l
 Where BOOKSAUTHORSLINK.BOOKID(+) = b.BOOKID
   and BOOKSAUTHORSLINK.OWNERID(+) = b.ownerid
   and l.bookid(+) = b.bookid
   and l.ownerid(+) = b.ownerid
   and AUTHORS.AUTHORID(+) = BOOKSAUTHORSLINK.AUTHORID
   and authors.ownerid(+) = BOOKSAUTHORSLINK.OWNERID
   group by b.bookid, author, b.title, b.firstpublished, b.acquired, b.read, b.Ownerid
   order by numlists desc, upper(author), b.title;

prompt
prompt Creating view BIRL_DUPLICATE_ISBN_REPORT
prompt ========================================
prompt
create or replace force view birl_duplicate_isbn_report as
select bookid, title, author, isbn, OwnerId
from birl_books
    where isbn in
    (
        select isbn from books
        group by isbn, OwnerId having count(isbn) > 1
    )
order by isbn,author, title;

prompt
prompt Creating view BIRL_DUPLICATE_TITLES
prompt ===================================
prompt
CREATE OR REPLACE FORCE VIEW BIRL_DUPLICATE_TITLES AS
select BOOKID,TITLE, AUTHOR, EDITION, FIRSTPUBLISHED,ACQUIRED, ISBN, OwnerId
from birl_books
where bookid in
(
  select bookid from BOOKS
  WHERE title IN (SELECT title FROM books
                  GROUP BY title, OwnerId HAVING count(title) > 1)
)
order by title, author;

prompt
prompt Creating view BIRL_LISTS
prompt ========================
prompt
CREATE OR REPLACE FORCE VIEW BIRL_LISTS AS
SELECT        "NAME", DESCRIPTION, LISTURL, l.OwnerId, count(ll.BOOKID) as numbooks
  FROM            LISTS l, BOOKSLISTSLINK ll
  WHERE ll.LISTID(+) = l.NAME
  AND ll.ownerid(+) = l.ownerid
  GROUP BY l.name, DESCRIPTION, l.OwnerId, LISTURL
  ORDER BY "NAME";

prompt
prompt Creating view BIRL_TITLESANDAUTHORS
prompt ===================================
prompt
create or replace force view birl_titlesandauthors as
Select t.BOOKID, t.TITLE, t.genre, t.author,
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
  order by upper(author), title;

prompt
prompt Creating trigger TRG_AUTHORID
prompt =============================
prompt
create or replace trigger TRG_AUTHORID
  before insert
  on AUTHORS
  for each row
declare
  new_id number(10) null;

begin
  select (select max(authorid)+1 from authors where ownerid = :new.ownerid) into new_id from dual;
  select decode(new_id, null, 1, new_id) into :new.authorid from dual;
  :new.moddate := sysdate;
  :new.author := TRIM(REGEXP_REPLACE(:new.author,'( ){2,}', ' '));
  :new.author := REPLACE(:new.author, '’', '''');
  :new.author := REPLACE(:new.author, '‘', '''');
  :new.Ownerid := UPPER(:new.Ownerid);
end TRG_AUTHORID;
/

prompt
prompt Creating trigger TRG_BOOKAUTHORLNK
prompt ==================================
prompt
create or replace trigger TRG_BOOKAUTHORLNK
  before insert or update
  on BOOKSAUTHORSLINK
  for each row
declare
  -- local variables here
begin
  :new.moddate := sysdate;
end TRG_BOOKAUTHORLNK;
/

prompt
prompt Creating trigger TRG_BOOKID
prompt ===========================
prompt
create or replace trigger TRG_BOOKID
  before insert
  on BOOKS
  for each row
declare
  new_id number(10) null;
begin
  :new.Ownerid := UPPER(:new.Ownerid);
  select (select max(bookid)+1 from books where ownerid = :new.ownerid) into new_id from dual;
  select decode(new_id, null, 1, new_id) into :new.bookid from dual;
  :new.moddate := sysdate;
  :new.title := TRIM(REGEXP_REPLACE(:new.title,'( ){2,}', ' '));
  :new.title := REPLACE(:new.title, '’', '''');
  :new.title := REPLACE(:new.title, '‘', '''');
end TRG_BOOKID;
/

prompt
prompt Creating trigger TRG_BOOKSGENRELNK
prompt ==================================
prompt
create or replace trigger TRG_BOOKSGENRELNK
  before insert or update
  on BOOKSGENRELINK
  for each row
declare
  -- local variables here
begin
  :new.moddate := sysdate;
end TRG_BOOKSGENRELNK;
/

prompt
prompt Creating trigger TRG_BOOKSLISTSLNK
prompt ==================================
prompt
create or replace trigger TRG_BOOKSLISTSLNK
  before insert or update
  on BOOKSLISTSLINK
  for each row
declare
  -- local variables here
begin
  :new.moddate := sysdate;
  if(:new.rank = 0) then
    :new.rank := null;
    end if;
end TRG_BOOKSLISTSLNK;
/

prompt
prompt Creating trigger TRG_EDITAUTHORID
prompt =================================
prompt
create or replace trigger TRG_EDITAUTHORID
  before update
  on AUTHORS
  for each row
declare
  -- local variables here
begin
  :new.moddate := sysdate;
  :new.author := TRIM(REGEXP_REPLACE(:new.author,'( ){2,}', ' '));
  :new.author := REPLACE(:new.author, '’', '''');
  :new.author := REPLACE(:new.author, '‘', '''');
end TRG_EDITAUTHORID;
/

prompt
prompt Creating trigger TRG_EDITBOOKID
prompt ===============================
prompt
create or replace trigger TRG_EDITBOOKID
  before update
  on BOOKS
  for each row
declare
  -- local variables here
begin
  :new.moddate := sysdate;
  :new.title := TRIM(REGEXP_REPLACE(:new.title,'( ){2,}', ' '));
  :new.title := REPLACE(:new.title, '’', '''');
  :new.title := REPLACE(:new.title, '‘', '''');
end TRG_EDITBOOKID;
/

prompt
prompt Creating trigger TRG_EDITGENRE
prompt ==============================
prompt
create or replace trigger TRG_EDITGENRE
  before insert
  on GENRES
  for each row
declare
  -- local variables here
begin
  :new.moddate := sysdate;
  :new.genre := TRIM(REGEXP_REPLACE(:new.genre,'( ){2,}', ' '));
  :new.Ownerid := UPPER(:new.Ownerid);
end TRG_EDITGENRE;
/

prompt
prompt Creating trigger TRG_EDITLIST
prompt =============================
prompt
create or replace trigger TRG_EDITLIST
  before insert or update
  on LISTS
  for each row
declare
  -- local variables here
begin
  :new.moddate := sysdate;
  :new.name := TRIM(REGEXP_REPLACE(:new.name,'( ){2,}', ' '));
  :new.description := TRIM(REGEXP_REPLACE(:new.description,'( ){2,}', ' '));
  :new.Ownerid := UPPER(:new.Ownerid);
end TRG_EDITLIST;
/


prompt Done
spool off
set define on
