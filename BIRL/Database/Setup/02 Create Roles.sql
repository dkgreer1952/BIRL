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

create role BIRL_RW_ROLE;
-- Grant/Revoke role privileges 
grant connect to BIRL_RW_ROLE;
grant resource to BIRL_RW_ROLE;
grant select_catalog_role to BIRL_RW_ROLE;
-- Grant/Revoke system privileges 
grant create procedure to BIRL_RW_ROLE;
grant create sequence to BIRL_RW_ROLE;
grant create table to BIRL_RW_ROLE;
grant create trigger to BIRL_RW_ROLE;
grant create view to BIRL_RW_ROLE;
