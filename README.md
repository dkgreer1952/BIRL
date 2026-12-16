# BIRL
## Book Inventory and Reading List
*Oracle implementation*

> The installation and configuration of Oracle is beyond the scope of this document.  Please refer to the [Oracle documentation](https://docs.oracle.com/en/database/oracle/oracle-database/21/) for instructions on how to install and configure Oracle on your system.  
> 
> BIRL is known to work with Oracle XE, but beware that Oracle XE has a 12GB database size limit.  If you have a large library, you may want to consider using a full Oracle installation.

___
### BIRL is a web-based application for inventorying and tracking books in a personal library.  It can accommodate multiple users, providing data isolation within a single database.  

### In addition to this project, you will need the [BIRL_Lib](https://github.com/dkgreer1952/BIRL_Lib) , and the [Common](https://github.com/dkgreer1952/Common) project. All three projects should be located at the same hierarchy in your development environment.  e.g.:  
	  Code\BIRL
	  Code\BIRL_Lib
	  Code\Common
### BIRL is implemented as a .NET 11 Razor Pages application, using the Entity Framework Core ORM to access an Oracle database.  The BIRL project contains the database context and entity classes, as well as the Oracle database creation script. This is a database-first design and is not intended to be migrated.

### The UI relies on the Bootstrap 5 framework, and the Font Awesome 6.4.2 icon library. See the Installation section below for instructions on how to install these libraries.

### The UI experience is enhanced significantly by TypeScript/JavaScript, working in conjunction with C# Minimal APIs to provide a responsive, interactive experience.

### BIRL security is based on ASP.NET Core Identity.  The application supports multiple users, with data isolation provided by a OwnerId column in each table.  Each user can only see and manipulate their own data.

## Installation
1. Install the BIRL_Lib and Common projects, as described above.
2. Install the BIRL project.
3. Install the Bootstrap 5 framework and Font Awesome 6.4.2 icon library under wwwroot/lib/bootstrap and wwwroot/lib/fonts, respectively by right-clicking libman.json in Visual Studio and selecting "Restore Client-Side Libraries". 

	- The following scripts are found in the BIRL project Database/Setup folder and should be executed in the order shown.   
	- Use your preferred Oracle client tool (e.g., SQL Developer, [PL/SQL Developer](https://www.allroundautomations.com/products/pl-sql-developer/), etc)
4. Execute the script **No Expire.sql** as DBA to create a default profile that does not expire passwords.  This is required so that the process ids you are about to create in the next step will not encounter password expiration issues.
5. Connect with DBA privileges and create two new users and assign them to the DEFAULT profile:  
	- The first user will be used for the Identity system, and should be named **BIRL_ID**.  Assign it a password of your choice.  This user will be used to create the Identity tables in the BIRL database.
	- The second user will be used for the BIRL application, and should be named **BIRL**.  Assign it a password of your choice.  This user will be used to create the application tables in the BIRL database.  
	The schema name must match the value in the appsettings.json file (and its environment derivatives).  Edit the appsettings.json file (and its environment derivatives):  

		  "ConnectionStrings": {
			"BIRL_IDContext": "User Id=<identity_id>;Password=<identity_password>;Data Source=<tns_name>; LOAD BALANCING=False; HA Events=False;",
			"BIRLContext": "User Id=<birl_id;Password=<birl_password>;Data Source=<tns_name>; LOAD BALANCING=False; HA Events=False;"
		  }

	to reflect the schema names and passwords you created.
	
6. Edit the script **01 Create Tablespace.sql** to adapt the DATAFILE string to your installed Oracle environment, and execute it as DBA .
7. Execute the script **02 Create Roles.sql** as DBA to create the necessary roles for the BIRL application.
8. Assign the SCHEMA_OWNER role to both the BIRL_ID and BIRL users.  Assign the BIRL_RW_ROLE to the BIRL user.  This will allow them to create tables in their respective schemas.
9. Now log in as BIRL, and execute the script **03 BIRL_Create.sql** in a **command** window to create the application tables in the BIRL schema.
10. Execute the script **04 Grant Obj Privs.sql** as DBA to grant the necessary object privileges to the BIRL user.
11. Prepare the database to support the Identity system. In Visual Studio, open the Package Manager Console and select the BIRL project as the Default Project.  Then run the following command to create the Identity tables in the BIRL database in the BIRL_ID schema:
	- Add-Migration CreateIdentitySchema
	- Update-Database -Context BIRLSecurityContext
12. Configure the Oracle database NLS parameters to support case-insensitive searches and linguistic sorting.  This is done by executing the following script as DBA:
	- **Set NLS.sql**;

### You should now be able to build and run the application.

## Initial user configuration
- The first time you run the application, a default user (**BIRLAdmin**) will be created automatically. The initial password for this user is located in Program.cs
- You can use this user to log in and configure additional users and settings from the landing page "User Administration" link.  BIRLAdmin is granted the <u>Administrators</u> role, which allows it to create additional users and assign roles to them.
- **You should change the default password for the BIRLAdmin user immediately** after logging in for the first time.  You can do this from the "User Administration" page, by clicking on the user name to edit it, and entering and confirming a new password.
- BIRLAdmin is not intended for use as a regular user.  **You should create a new user for your own use**, and optionally assign it an <u>Administrators</u> or <u>Managers</u> role.  The BIRLAdmin user should only be used for administrative purposes.
	- Normal users should have neither the <u>Administrators</u> nor <u>Managers</u> role, and will only be able to view and manipulate their own data.  They will not have access to the "User Administration" page.
- Only <u>Administrators</u> will have access to the "User Administration" page.
- <u>Managers</u> will have access to see and edit other users' data via a Data Owner selection drop-down on the landing page, but will not have access to the "User Administration" page.
- When a user is added, the database will be seeded with an initial set of book lists and genres for that user.  These lists and genres can be subsequently modified or deleted by the user. They can be assigned to books in the user's library, and can be used to filter the book list on the books page.
		
