CREATE TABLE [dbo].[tblProductUnit]
(
    [UnitID]        INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [ProductID]     INT NOT NULL REFERENCES [dbo].[tblProduct]([ProductID]),
    [UnitName]      NVARCHAR(30) NOT NULL,
    [PiecesPerUnit] INT NOT NULL CHECK ([PiecesPerUnit] >= 1),
    [Price]         DECIMAL(18,2) NOT NULL,
    CONSTRAINT [UQ_ProductUnit] UNIQUE ([ProductID], [UnitName])
)