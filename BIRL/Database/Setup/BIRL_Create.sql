prompt PL/SQL Developer Export User Objects for user BIRL@PDBPROD
prompt Created by keith on Tuesday, June 7, 2022
set define off
spool BIRL_Create.log

prompt
prompt Creating table ACTIVITY_LOG
prompt ===========================
prompt
create table ACTIVITY_LOG
(
  id       NUMBER(10) not null,
  log_date DATE,
  entry    VARCHAR2(2048),
  status   VARCHAR2(2048),
  moddate  DATE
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
alter table ACTIVITY_LOG
  add constraint PK_LOG primary key (ID)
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
grant select, insert, update, delete, alter on ACTIVITY_LOG to BIRL_RW_ROLE;
grant select, insert, update, delete on ACTIVITY_LOG to KATHY;
grant select, insert, update, delete on ACTIVITY_LOG to KEITH;

prompt
prompt Creating table AUTHORS
prompt ======================
prompt
create table AUTHORS
(
  authorid    NUMBER(10) not null,
  authorname  NVARCHAR2(255) not null,
  born        VARCHAR2(25),
  died        VARCHAR2(25),
  description NCLOB,
  ownerid     NVARCHAR2(256) not null,
  createdate  DATE,
  moddate     DATE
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
create unique index UK_AUTHOR on AUTHORS (UPPER(AUTHORNAME), OWNERID)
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
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
grant select, insert, update, delete, alter on AUTHORS to BIRL_RW_ROLE;
grant select, insert, update, delete on AUTHORS to KATHY;
grant select, insert, update, delete on AUTHORS to KEITH;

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
  sortdir        VARCHAR2(4) default 'NA' not null,
  createdate     DATE,
  moddate        DATE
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
grant select, insert, update, delete, alter on BIRLCONFIG to BIRL_RW_ROLE;
grant select, insert, update, delete on BIRLCONFIG to KATHY;
grant select, insert, update, delete on BIRLCONFIG to KEITH;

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
  createdate     DATE,
  moddate        DATE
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
    initial 64K
    next 1M
    minextents 1
    maxextents unlimited
  );
grant select, insert, update, delete, alter on BOOKS to BIRL_RW_ROLE;
grant select, insert, update, delete on BOOKS to KATHY;
grant select, insert, update, delete on BOOKS to KEITH;

prompt
prompt Creating table BOOKSAUTHORSLINK
prompt ===============================
prompt
create table BOOKSAUTHORSLINK
(
  bookid     NUMBER(10) not null,
  authorid   NUMBER(10) not null,
  ownerid    NVARCHAR2(256) not null,
  createdate DATE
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
    initial 64K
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
grant select, insert, update, delete, alter on BOOKSAUTHORSLINK to BIRL_RW_ROLE;
grant select, insert, update, delete on BOOKSAUTHORSLINK to KATHY;
grant select, insert, update, delete on BOOKSAUTHORSLINK to KEITH;

prompt
prompt Creating table GENRES
prompt =====================
prompt
create table GENRES
(
  genreid    NUMBER(10) not null,
  genrename  VARCHAR2(25) not null,
  ownerid    NVARCHAR2(256) not null,
  createdate DATE,
  moddate    DATE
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
create unique index UK_GENRE on GENRES (UPPER(GENRENAME), OWNERID)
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
alter table GENRES
  add constraint PK_GENRE primary key (GENREID, OWNERID)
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
  check (regexp_like(genrename, '^[a-zA-Z][0-9a-zA-Z\ ]+'));
grant select, insert, update, delete, alter on GENRES to BIRL_RW_ROLE;
grant select, insert, update, delete on GENRES to KATHY;
grant select, insert, update, delete on GENRES to KEITH;

prompt
prompt Creating table BOOKSGENRELINK
prompt =============================
prompt
create table BOOKSGENRELINK
(
  bookid     NUMBER(10) not null,
  genreid    NUMBER(10) not null,
  ownerid    NVARCHAR2(256) not null,
  createdate DATE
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
  references GENRES (GENREID, OWNERID) on delete cascade;
alter table BOOKSGENRELINK
  add constraint FK_GENRE_BOOK foreign key (BOOKID, OWNERID)
  references BOOKS (BOOKID, OWNERID) on delete cascade;
grant select, insert, update, delete, alter on BOOKSGENRELINK to BIRL_RW_ROLE;
grant select, insert, update, delete on BOOKSGENRELINK to KATHY;
grant select, insert, update, delete on BOOKSGENRELINK to KEITH;

prompt
prompt Creating table LISTS
prompt ====================
prompt
create table LISTS
(
  listid      NUMBER(10) not null,
  listname    VARCHAR2(10) not null,
  description VARCHAR2(255),
  listurl     VARCHAR2(255),
  ownerid     NVARCHAR2(256) not null,
  createdate  DATE,
  moddate     DATE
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
create unique index IDX_LISTNAME on LISTS (LISTNAME, OWNERID)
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
  add constraint PK_LISTID primary key (LISTID, OWNERID)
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
alter table LISTS
  add constraint CHK_LISTS
  check (regexp_like(listname, '^[a-zA-Z][0-9a-zA-Z]+$'));
grant select, insert, update, delete, alter on LISTS to BIRL_RW_ROLE;
grant select, insert, update, delete on LISTS to KATHY;
grant select, insert, update, delete on LISTS to KEITH;

prompt
prompt Creating table BOOKSLISTSLINK
prompt =============================
prompt
create table BOOKSLISTSLINK
(
  bookid     NUMBER(10) not null,
  listid     NUMBER(10) not null,
  rank       NUMBER(10),
  ownerid    NVARCHAR2(256) not null,
  createdate DATE,
  moddate    DATE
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
  references LISTS (LISTID, OWNERID) on delete cascade;
alter table BOOKSLISTSLINK
  add constraint FK_LIST_BOOK foreign key (BOOKID, OWNERID)
  references BOOKS (BOOKID, OWNERID) on delete cascade;
grant select, insert, update, delete, alter on BOOKSLISTSLINK to BIRL_RW_ROLE;
grant select, insert, update, delete on BOOKSLISTSLINK to KATHY;
grant select, insert, update, delete on BOOKSLISTSLINK to KEITH;

prompt
prompt Creating table ERR_LOG
prompt ======================
prompt
create table ERR_LOG
(
  id          NUMBER(10) not null,
  message     VARCHAR2(2048) not null,
  err_details VARCHAR2(2048),
  err_date    DATE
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
alter table ERR_LOG
  add constraint PK_ERR primary key (ID)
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
prompt Creating table FILTERS
prompt ======================
prompt
create table FILTERS
(
  filterid    NUMBER(10) not null,
  description VARCHAR2(50) not null,
  query       VARCHAR2(2048) not null,
  ownerid     VARCHAR2(256) not null,
  createdate  DATE,
  moddate     DATE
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
grant select, insert, update, delete, alter on FILTERS to BIRL_RW_ROLE;
grant select, insert, update, delete on FILTERS to KATHY;
grant select, insert, update, delete on FILTERS to KEITH;

prompt
prompt Creating view BIRL_BOOKS
prompt ========================
prompt
create or replace force view birl_books as
select bookid, title, authorname, listagg(genre, '; ') within group (order by genre) as genre, edition, firstpublished, published, hardcover, paperback, kindle, nook, acquired, read, isbn, have, comments, description, thumbnail_url, preview_url, createdate, moddate, OwnerId  from
(
    select bookid, title, listagg(cast(authorname as varchar2(255)), '; ') within group (order by authorname) as authorname,
    genrename as genre,
    edition, firstpublished, published, hardcover, paperback, kindle, nook, acquired, read, isbn, have, comments, description, thumbnail_url, preview_url, createdate, moddate, OwnerId
        from
        (
            Select books.BOOKID, TITLE, AUTHORS.AUTHORNAME, EDITION, FIRSTPUBLISHED, PUBLISHED,
                   (select g.genrename from genres g where g.genreid=booksgenrelink.genreid and g.ownerid=books.ownerid) as genrename,
                   HARDCOVER, PAPERBACK,Kindle, Nook, acquired,read,isbn, DECODE(acquired, null, null, 'X') as HAVE,
                   comments, dbms_lob.substr(books.description,500) as description,
                   thumbnail_url, preview_url, books.createdate, books.moddate, books.OwnerId
              From BOOKS, AUTHORS, BOOKSAUTHORSLINK, booksgenrelink
             Where BOOKS.BOOKID = BOOKSAUTHORSLINK.BOOKID(+)
               And BOOKS.Ownerid = BOOKSAUTHORSLINK.OWNERID(+)
               And BOOKSAUTHORSLINK.AUTHORID = AUTHORS.AUTHORID(+)
               And BOOKSAUTHORSLINK.Ownerid = AUTHORS.OWNERID(+)
               And BOOKS.BOOKID = booksgenrelink.bookid(+)
               And BOOKS.OWNERID = booksgenrelink.ownerid(+)
         )
         group by bookid, title, genrename, edition, firstpublished, published, hardcover, paperback, kindle, nook, acquired, read, isbn, have, comments, description, thumbnail_url, preview_url, createdate, moddate, OwnerId
)  group by bookid, title, authorname, edition, firstpublished, published, hardcover, paperback, kindle, nook, acquired, read, isbn, have, comments, description, thumbnail_url, preview_url, createdate, moddate, OwnerId
     order by title;
grant select on BIRL_BOOKS to BIRL_RW_ROLE;


prompt
prompt Creating view BIRL_BOOKS_BY_AUTHOR
prompt ==================================
prompt
create or replace force view birl_books_by_author as
select
a.authorid,
a.authorname,
count(b.bookid) as NumBooks,
count(b.acquired) as NumAcquired,
count(b.read) as NumRead,
a.OwnerId
       from AUTHORS a, BOOKSAUTHORSLINK l, books b
       where l.AUTHORID(+) = a.authorid
       and l.ownerid(+) = a.ownerid
       and b.bookid(+) = l.BOOKID
       and b.ownerid(+) = l.ownerid
group by a.authorid, a.authorname, a.ownerid
order by NumBooks desc, Upper(a.authorname);

prompt
prompt Creating view BIRL_TITLESANDAUTHORS
prompt ===================================
prompt
create or replace force view birl_titlesandauthors as
Select t.BOOKID, t.TITLE, t.genre, t.authorname,
       t.have, t.read, t.edition, t.hardcover, t.paperback, t.kindle, t.nook,
       t.acquired, t.firstpublished, t.published, t.isbn, t.comments, t.description,
       t.thumbnail_url, t.preview_url, t.createdate, t.moddate, t.OwnerId,
       (
        select(count(BOOKSLISTSLINK.LISTID))
        from bookslistslink
         Where BOOKSLISTSLINK.BOOKID = t.BOOKID
         And BOOKSLISTSLINK.Ownerid = t.OwnerId
       ) as numlists,
       trunc(sysdate - t.moddate) as AGE
  From BIRL_BOOKS t
  order by upper(authorname), title;
grant select on BIRL_TITLESANDAUTHORS to BIRL_RW_ROLE;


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
  :new.createdate := sysdate;
  :new.moddate := sysdate;
  :new.authorname := TRIM(REGEXP_REPLACE(:new.authorname,'( ){2,}', ' '));
  :new.authorname := REPLACE(:new.authorname, '’', '''');
  :new.authorname := REPLACE(:new.authorname, '‘', '''');
  :new.Ownerid := UPPER(:new.Ownerid);
end TRG_AUTHORID;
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
  :new.createdate := sysdate;
  :new.moddate := sysdate;
  :new.title := TRIM(REGEXP_REPLACE(:new.title,'( ){2,}', ' '));
  :new.title := REPLACE(:new.title, '’', '''');
  :new.title := REPLACE(:new.title, '‘', '''');
end TRG_BOOKID;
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
  :new.createdate := :old.createdate;
  :new.moddate := sysdate;
  :new.authorname := TRIM(REGEXP_REPLACE(:new.authorname,'( ){2,}', ' '));
  :new.authorname := REPLACE(:new.authorname, '’', '''');
  :new.authorname := REPLACE(:new.authorname, '‘', '''');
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
  :new.createdate := :old.createdate;
  :new.moddate := sysdate;
  :new.title := TRIM(REGEXP_REPLACE(:new.title,'( ){2,}', ' '));
  :new.title := REPLACE(:new.title, '’', '''');
  :new.title := REPLACE(:new.title, '‘', '''');
end TRG_EDITBOOKID;
/

prompt
prompt Creating trigger TRG_EDITCONFIG
prompt ===============================
prompt
create or replace trigger TRG_EDITCONFIG
  before update
  on BIRLCONFIG
  for each row
declare
  -- local variables here
begin
  :new.createdate := :old.createdate;
  :new.moddate := sysdate;
end TRG_EDITCONFIG;
/

prompt
prompt Creating trigger TRG_INSERTBOOKAUTHORLNK
prompt ========================================
prompt
create or replace trigger TRG_INSERTBOOKAUTHORLNK
  before insert
  on BOOKSAUTHORSLINK
  for each row
declare
  -- local variables here
begin
  :new.createdate := sysdate;
end TRG_INSERTBOOKAUTHORLNK;
/

prompt
prompt Creating trigger TRG_INSERTBOOKSGENRELNK
prompt ========================================
prompt
create or replace trigger TRG_INSERTBOOKSGENRELNK
  before insert
  on BOOKSGENRELINK
  for each row
declare
  -- local variables here
begin
  :new.createdate := sysdate;
end TRG_INSERTBOOKSGENRELNK;
/

prompt
prompt Creating trigger TRG_INSERTBOOKSLISTSLNK
prompt ========================================
prompt
create or replace trigger TRG_INSERTBOOKSLISTSLNK
  before insert
  on BOOKSLISTSLINK
  for each row
declare
  -- local variables here
begin
  :new.createdate := sysdate;
  :new.moddate := sysdate;
  if(:new.rank = 0) then
    :new.rank := null;
    end if;
end TRG_INSERTBOOKSLISTSLNK;
/

prompt
prompt Creating trigger TRG_INSERTCONFIG
prompt =================================
prompt
create or replace trigger TRG_INSERTCONFIG
  before insert
  on BIRLCONFIG
  for each row

begin
  :new.createdate := sysdate;
  :new.moddate := sysdate;
  :new.Ownerid := UPPER(:new.Ownerid);
end TRG_INSERTCONFIG;
/

prompt
prompt Creating trigger TRG_INSERTFILTER
prompt =================================
prompt
create or replace trigger TRG_INSERTFILTER
  before insert
  on FILTERS
  for each row
declare
  -- local variables here

begin
  :new.createdate := sysdate;
  :new.moddate := sysdate;
  :new.Ownerid := UPPER(:new.Ownerid);
end TRG_INSERTFILTER;
/

prompt
prompt Creating trigger TRG_INSERTGENRE
prompt ================================
prompt
create or replace trigger TRG_INSERTGENRE
  before insert
  on GENRES
  for each row
declare
  -- local variables here
  new_id number(10) null;
begin
  select (select max(genreid)+1 from genres where ownerid = :new.ownerid) into new_id from dual;
  select decode(new_id, null, 1, new_id) into :new.genreid from dual;
  :new.createdate := sysdate;
  :new.moddate := sysdate;
  :new.genrename := TRIM(REGEXP_REPLACE(:new.genrename,'( ){2,}', ' '));
  :new.Ownerid := UPPER(:new.Ownerid);
end TRG_INSERTGENRE;
/

prompt
prompt Creating trigger TRG_INSERTLIST
prompt ===============================
prompt
create or replace trigger TRG_INSERTLIST
  before insert
  on LISTS
  for each row
declare
  -- local variables here
  new_id number(10) null;
begin
  select (select max(listid)+1 from lists where ownerid = :new.ownerid) into new_id from dual;
  select decode(new_id, null, 1, new_id) into :new.listid from dual;
  :new.createdate := sysdate;
  :new.moddate := sysdate;
  :new.listname := TRIM(REGEXP_REPLACE(:new.listname,'( ){2,}', ' '));
  :new.description := TRIM(REGEXP_REPLACE(:new.description,'( ){2,}', ' '));
  :new.Ownerid := UPPER(:new.Ownerid);
end TRG_INSERTLIST;
/

prompt
prompt Creating trigger TRG_INSERT_ERR
prompt ===============================
prompt
create or replace trigger TRG_INSERT_ERR
  before insert
  on ERR_LOG
  for each row
declare
  new_id number(10) null;
begin
  select (select max(id)+1 from err_log) into new_id from dual;
  select decode(new_id, null, 1, new_id) into :new.id from dual;
  select decode(:new.err_date, null, sysdate, :new.err_date) into :new.err_date from dual;
end TRG_INSERT_ERR;
/

prompt
prompt Creating trigger TRG_INSERT_LOG
prompt ===============================
prompt
create or replace trigger TRG_INSERT_LOG
  before insert
  on ACTIVITY_LOG
  for each row
declare
  new_id number(10) null;
begin
  select (select max(id)+1 from activity_log) into new_id from dual;
  select decode(new_id, null, 1, new_id) into :new.id from dual;
  select decode(:new.log_date, null, sysdate, :new.log_date) into :new.log_date from dual;
end TRG_INSERT_LOG;
/

prompt
prompt Creating trigger TRG_UPDATEBOOKSLISTSLNK
prompt ========================================
prompt
create or replace trigger TRG_UPDATEBOOKSLISTSLNK
  before update
  on BOOKSLISTSLINK
  for each row
declare
  -- local variables here
begin
  :new.createdate := :old.createdate;
  :new.moddate := sysdate;
  if(:new.rank = 0) then
    :new.rank := null;
    end if;
end TRG_UPDATEBOOKSLISTSLNK;
/

prompt
prompt Creating trigger TRG_UPDATEFILTER
prompt =================================
prompt
create or replace trigger TRG_UPDATEFILTER
  before update
  on FILTERS
  for each row
declare
  -- local variables here

begin
  :new.createdate := :old.createdate;
  :new.moddate := sysdate;
end TRG_UPDATEFILTER;
/

prompt
prompt Creating trigger TRG_UPDATEGENRE
prompt ================================
prompt
create or replace trigger TRG_UPDATEGENRE
  before update
  on GENRES
  for each row
declare
  -- local variables here

begin
  :new.createdate := :old.createdate;
  :new.moddate := sysdate;
  :new.genrename := TRIM(REGEXP_REPLACE(:new.genrename,'( ){2,}', ' '));
end TRG_UPDATEGENRE;
/

prompt
prompt Creating trigger TRG_UPDATELIST
prompt ===============================
prompt
create or replace trigger TRG_UPDATELIST
  before update
  on LISTS
  for each row
declare
  -- local variables here

begin
  :new.moddate := sysdate;
  :new.createdate := :old.createdate;
  :new.listname := TRIM(REGEXP_REPLACE(:new.listname,'( ){2,}', ' '));
  :new.description := TRIM(REGEXP_REPLACE(:new.description,'( ){2,}', ' '));
end TRG_UPDATELIST;
/

prompt
prompt Creating trigger TRG_UPDATE_LOG
prompt ===============================
prompt
create or replace trigger TRG_UPDATE_LOG
  before update
  on ACTIVITY_LOG
  for each row
declare

begin
  select sysdate into :new.moddate from dual;
end TRG_UPDATE_LOG;
/


prompt Done
spool off
set define on
