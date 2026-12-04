CREATE TABLE [AppScript].[DocumentSubject]
(	-- M:N relationship between Document and Subject (Object)
	[DocumentId]		UniqueIdentifier Not Null,
	[ObjectId]			UniqueIdentifier Not Null,
	-- Temporal History Support
	[SysStart] DATETIME2 (7) GENERATED ALWAYS AS ROW START HIDDEN NOT NULL CONSTRAINT [DF_DocumentSubject_SysStart] DEFAULT (sysdatetime()),
	[SysEnd] DATETIME2 (7) GENERATED ALWAYS AS ROW END HIDDEN NOT NULL CONSTRAINT [DF_DocumentSubject_SysEnd] DEFAULT ('9999-12-31 23:59:59.9999999'),
   	PERIOD FOR SYSTEM_TIME ([SysStart], [SysEnd]),
	-- Keys
	CONSTRAINT [PK_DocumentSubject] PRIMARY KEY CLUSTERED ([DocumentId] ASC, [ObjectId] ASC),
	CONSTRAINT [FK_DocumentSubjectDocument] FOREIGN KEY ([DocumentId]) REFERENCES [AppScript].[Document] ([DocumentId]),
	CONSTRAINT [FK_DocumentSubjectObject] FOREIGN KEY ([ObjectId]) REFERENCES [AppScript].[TemplateObject] ([ObjectId]),
)	WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [HsScript].[DocumentSubject]))
