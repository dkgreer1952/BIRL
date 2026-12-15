
-- Grant/Revoke object privileges 
grant select, insert, update, delete, alter on BIRL.ACTIVITY_LOG to BIRL_RW_ROLE;
grant select, insert, update, delete, alter on BIRL.AUTHORS to BIRL_RW_ROLE;
grant select on BIRL.BIRL_TITLESANDAUTHORS to BIRL_RW_ROLE;
grant select, insert, update, delete, alter on BIRL.BOOKS to BIRL_RW_ROLE;
grant select, insert, update, delete, alter on BIRL.BOOKSAUTHORSLINK to BIRL_RW_ROLE;
grant select, insert, update, delete, alter on BIRL.BOOKSGENRELINK to BIRL_RW_ROLE;
grant select, insert, update, delete, alter on BIRL.BOOKSLISTSLINK to BIRL_RW_ROLE;
grant select, insert, update, delete, alter on BIRL.FILTERS to BIRL_RW_ROLE;
grant select, insert, update, delete, alter on BIRL.FILTER_GROUPS to BIRL_RW_ROLE;
grant select, insert, update, delete, alter on BIRL.GENRES to BIRL_RW_ROLE;
grant select, insert, update, delete, alter on BIRL.LISTS to BIRL_RW_ROLE;
