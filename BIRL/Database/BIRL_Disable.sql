alter table books disable all triggers;
alter table authors disable all triggers;
alter table books disable all triggers;
alter table booksauthorslink disable all triggers;
alter table booksgenrelink disable all triggers;
alter table bookslistslink disable all triggers;
alter table genres disable all triggers;
alter table lists disable all triggers;
alter table filters disable all triggers;
alter table filter_groups disable all triggers;
alter table options disable all triggers;
alter table sort disable all triggers;
alter table activity_log disable all triggers;
alter table err_log disable all triggers;
--
alter table booksauthorslink disable constraint fk_book_author;
alter table booksauthorslink disable constraint fk_author_book;
alter table booksauthorslink disable constraint pk_booksauthors;
--
alter table booksgenrelink disable constraint fk_genre_book;
alter table booksgenrelink disable constraint fk_book_genre;
alter table booksgenrelink disable constraint pk_genrelink;
--
alter table bookslistslink disable constraint fk_list_book;
alter table bookslistslink disable constraint fk_book_list;
alter table bookslistslink disable constraint pk_listslink;
--
alter table books disable constraint pk_bookid;
--
alter table authors disable constraint pk_authorid;
alter table authors disable constraint uk_authorname;
--
alter table genres disable constraint pk_genre;
alter table genres disable constraint uk_genre;
--
alter table lists disable constraint pk_listid;
alter table lists disable constraint uk_listname;
--
alter table filters disable constraint pk_filters;
alter table filters disable constraint fk_filters_groups; 

alter table activity_log disable constraint pk_log;
--
alter table filter_groups disable constraint pk_filter_groups;
--
alter table options disable constraint pk_options;
--
alter table sort disable constraint pk_sort;




