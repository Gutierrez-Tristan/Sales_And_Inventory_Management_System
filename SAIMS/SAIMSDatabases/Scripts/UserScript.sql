/*
Post-Deployment Script Template							
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be appended to the build script.		
 Use SQLCMD syntax to include a file in the post-deployment script.			
 Example:      :r .\myfile.sql								
 Use SQLCMD syntax to reference a variable in the post-deployment script.		
 Example:      :setvar TableName MyTable							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/

INSERT INTO Users (Username, Password, Role)
SELECT v.Username, v.Password, v.Role
FROM (VALUES
    ('admin',    'admin123',   'Admin'),
    ('cashier',  'cashier123', 'Cashier'),
    ('cashier2', 'cashier123', 'Cashier')
) v(Username, Password, Role)
WHERE NOT EXISTS (SELECT 1 FROM Users u WHERE u.Username = v.Username);