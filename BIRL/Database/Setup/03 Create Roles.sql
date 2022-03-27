-- Create the role 
create role SCHEMA_OWNER;
-- Grant/Revoke role privileges 
grant connect to SCHEMA_OWNER;
grant resource to SCHEMA_OWNER;
grant select_catalog_role to SCHEMA_OWNER;
-- Grant/Revoke system privileges 
grant create procedure to SCHEMA_OWNER;
grant create sequence to SCHEMA_OWNER;
grant create table to SCHEMA_OWNER;
grant create trigger to SCHEMA_OWNER;
grant create view to SCHEMA_OWNER;
