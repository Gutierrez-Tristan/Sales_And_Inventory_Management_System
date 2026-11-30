CREATE TABLE [dbo].[tblProduct]
(
    [ProductID]    INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [ItemName]     VARCHAR(100) NOT NULL,
    [SupplierID]   INT NOT NULL,
    [CategoryID]   INT NULL,
    [CostPrice]    DECIMAL(10,2) NOT NULL,
    [SellingPrice] DECIMAL(10,2) NOT NULL,   -- final price, VAT already included
    [Stock]        INT NOT NULL DEFAULT 0,
    [ReorderLevel] INT NOT NULL DEFAULT 0,
    CONSTRAINT [FK_tblProduct_tblSuppliers]
        FOREIGN KEY ([SupplierID]) REFERENCES [dbo].[tblSuppliers]([SupplierID]),
    CONSTRAINT [FK_tblProduct_tblCategory]
        FOREIGN KEY ([CategoryID]) REFERENCES [dbo].[tblCategory]([CategoryID])
);