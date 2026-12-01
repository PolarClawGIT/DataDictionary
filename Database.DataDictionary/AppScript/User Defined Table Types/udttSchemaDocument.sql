CREATE TYPE [AppScript].[udttSchemaDocument] AS TABLE
(
	[DocumentId]			UniqueIdentifier Null,
	[TemplateId]			UniqueIdentifier Null,
	[SchemaId]				UniqueIdentifier Null,
	[SubjectScope]			[AppGeneral].[uddtScopeName] Null,
	[SubjectPath]			[AppGeneral].[uddtPath] Null, -- Full Name including Member Name
	[IsExcluded]			Bit Null,
	[KeepOrphaned]			Bit Null,
	[DataFileName]			[AppGeneral].[uddtFileName] Null,
	-- Temporal Data
	[CreatedOn]             DateTime2 (7) Null,
	[CreatedBy]             NVarChar(4000) Null,
	[RemovedOn]             DateTime2 (7) Null,
	[RemovedBy]             NVarChar(4000) Null,
	[IsInserted]            Bit Null,
	[IsUpdated]             Bit Null,
	[IsDeleted]             Bit Null,
	[IsCurrent]             Bit Null);