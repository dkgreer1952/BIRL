-- Create the role 
create role BIRL_ID_RW_ROLE;
-- Grant/Revoke object privileges 
grant select, insert, update, delete, alter on BIRL_ID."AspNetRoleClaims" to BIRL_ID_RW_ROLE;
grant select, insert, update, delete, alter on BIRL_ID."AspNetRoles" to BIRL_ID_RW_ROLE;
grant select, insert, update, delete, alter on BIRL_ID."AspNetUserClaims" to BIRL_ID_RW_ROLE;
grant select, insert, update, delete, alter on BIRL_ID."AspNetUserLogins" to BIRL_ID_RW_ROLE;
grant select, insert, update, delete, alter on BIRL_ID."AspNetUserRoles" to BIRL_ID_RW_ROLE;
grant select, insert, update, delete, alter on BIRL_ID."AspNetUsers" to BIRL_ID_RW_ROLE;
grant select, insert, update, delete, alter on BIRL_ID."AspNetUserTokens" to BIRL_ID_RW_ROLE;
