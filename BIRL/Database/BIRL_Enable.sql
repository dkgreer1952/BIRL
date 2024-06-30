--
alter table books enable constraint pk_bookid;
--
alter table authors enable constraint pk_authorid;
alter table authors enable constraint uk_authorname;
--
alter table genres enable constraint pk_genre;
alter table genres enable constraint uk_genre;
--
alter table lists enable constraint pk_listid;
alter table lists enable constraint uk_listname;
--
alter table booksauthorslink enable constraint fk_book_author;
alter table booksauthorslink enable constraint fk_author_book;
alter table booksauthorslink enable constraint pk_booksauthors;
--
alter table booksgenrelink enable constraint fk_genre_book;
alter table booksgenrelink enable constraint fk_book_genre;
alter table booksgenrelink enable constraint pk_genrelink;
--
alter table bookslistslink enable constraint fk_list_book;
alter table bookslistslink enable constraint fk_book_list;
alter table bookslistslink enable constraint pk_listslink;
--
alter table filters enable constraint pk_filters;
alter table filter_groups enable constraint pk_filter_groups;
alter table filters enable constraint fk_filters_groups;
alter table activity_log enable constraint pk_log;
--
alter table options enable constraint pk_options;
alter table sort enable constraint pk_sort;
--
alter table books enable all triggers;
alter table authors enable all triggers;
alter table books enable all triggers;
alter table booksauthorslink enable all triggers;
alter table booksgenrelink enable all triggers;
alter table bookslistslink enable all triggers;
alter table genres enable all triggers;
alter table lists enable all triggers;
alter table filters enable all triggers;
alter table filter_groups enable all triggers;
alter table options enable all triggers;
alter table sort enable all triggers;
alter table activity_log enable all triggers;
alter table err_log enable all triggers;

