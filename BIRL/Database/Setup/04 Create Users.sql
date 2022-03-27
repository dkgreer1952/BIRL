-- Create the user 
create user KEITH identified by Imacoder52
  default tablespace USERS
  temporary tablespace TEMP
  profile DEFAULT
  quota unlimited on indx
  quota unlimited on users;
-- Grant/Revoke role privileges 
grant connect to KEITH with admin option;
grant dba to KEITH with admin option;
grant schema_owner to KEITH with admin option;
-- Grant/Revoke system privileges 
grant unlimited tablespace to KEITH with admin option;

-- Create the user 
create user BOOKS identified by books220
  default tablespace USERS
  temporary tablespace TEMP
  profile DEFAULT
  quota unlimited on indx
  quota unlimited on users;
-- Grant/Revoke object privileges 
-- Grant/Revoke role privileges 
grant connect to BOOKS;
grant schema_owner to BOOKS;

-- Create the user 
create user DKGPHONE  identified by Imacoder52
  default tablespace USERS
  temporary tablespace TEMP
  profile DEFAULT
  quota unlimited on indx
  quota unlimited on users;
-- Grant/Revoke role privileges 
grant schema_owner to DKGPHONE;

-- Create the user 
create user KATHY identified by kathy56
  default tablespace USERS
  temporary tablespace TEMP
  profile DEFAULT
  quota unlimited on indx
  quota unlimited on users;
-- Grant/Revoke role privileges 
grant connect to KATHY;
grant schema_owner to KATHY;
-- Grant/Revoke system privileges 
grant unlimited tablespace to KATHY with admin option;
