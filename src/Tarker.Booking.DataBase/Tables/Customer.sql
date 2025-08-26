CREATE TABLE [dbo].[Customer]
(
	[CustomerId] INT NOT NULL PRIMARY KEY IDENTITY(1,1), 
    [FullName] VARCHAR(50) NOT NULL, 
    [DocumentNumber] VARCHAR(8) NOT NULL
)
