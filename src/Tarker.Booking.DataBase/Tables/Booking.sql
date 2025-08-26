CREATE TABLE [dbo].[Booking]
(
	[BookingId] INT NOT NULL PRIMARY KEY IDENTITY(1,1), 
    [RegisterDate] DATETIME NOT NULL, 
    [Code] VARCHAR(50) NOT NULL, 
    [Type] VARCHAR(50) NOT NULL, 
    [CustomerId] INT NOT NULL, 
    [UserId] INT NOT NULL,

    FOREIGN KEY (CustomerId) REFERENCES [dbo].[Customer](CustomerId),
    FOREIGN KEY (UserId) REFERENCES [dbo].[User](UserId),
)
