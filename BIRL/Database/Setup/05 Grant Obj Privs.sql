-- Grant/Revoke object privileges 
grant select, insert, update, delete, alter on BOOKS.AUTHORS to SCHEMA_OWNER;
grant select, insert, update, delete, alter on BOOKS.BIRLCONFIG to SCHEMA_OWNER;
grant select on BOOKS.BIRL_DUPLICATE_TITLES to SCHEMA_OWNER;
grant select, insert, update, delete, alter on BOOKS.BOOKS to SCHEMA_OWNER;
grant select, insert, update, delete, alter on BOOKS.BOOKSAUTHORSLINK to SCHEMA_OWNER;
grant select, insert, update, delete, alter on BOOKS.BOOKSGENRELINK to SCHEMA_OWNER;
grant select, insert, update, delete, alter on BOOKS.BOOKSLISTSLINK to SCHEMA_OWNER;
grant select, insert, update, delete, alter on BOOKS.GENRES to SCHEMA_OWNER;
grant select, insert, update, delete, alter on BOOKS.LISTS to SCHEMA_OWNER;
grant select on ECD.AEPCOLUMBUSPERSONS to SCHEMA_OWNER;
