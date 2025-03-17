CREATE TABLE [MSLCatalog].[CourseUsers]
(
	[CourseId] INT NOT NULL , 
    [UserId] INT NOT NULL, 
    [CreatedDate] DATETIME NOT NULL DEFAULT GETUTCDATE(), 
    PRIMARY KEY ([CourseId], [UserId]),
	CONSTRAINT [FK_Course_CourseUsers_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [MSLCatalog].[Course] ([CourseID]) ON DELETE CASCADE,
	CONSTRAINT [FK_MLXUser_CourseUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE CASCADE
);
GO

CREATE NONCLUSTERED INDEX [NCIdx_CourseUsers_UserId] ON  
[MSLCatalog].[CourseUsers] ([UserId])
GO