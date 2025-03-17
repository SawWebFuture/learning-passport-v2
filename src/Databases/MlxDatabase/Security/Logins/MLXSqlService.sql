/* Name:                AzureMLXDB-Logins.sql
** Location:            TFS:MLX\Dev\Databases\MLX\AzureMLXDB-Logins.sql
** Purpose:             Setup Azure MLX DB logins
** Notes: 	
** Author:				elainech
** ChangeHistory:		09/07/2012 created
**						09/21/2012, jbenner added MLXLogger
**					    
** <copyright file="AzureMLXDB-Logins.sql" company="Microsoft Corporation">           
**     (c) © 2012 Microsoft. All rights reserved.  
** </copyright>  
**/

 
-- Create DB logins.  Note that SQL Azure doesn't support DEFAULT_DATABASE, CHECK_EXPIRATION, CHECK_POLICY, etc.


	CREATE LOGIN [MLXSqlService] WITH  PASSWORD = N'$(MLXSqlServicePassword)'

 

