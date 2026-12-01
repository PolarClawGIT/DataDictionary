using DataDictionary.BusinessLayer.AppScripting;
using DataDictionary.BusinessLayer.NamedScope;
using DataDictionary.BusinessLayer.ToolSet;
using DataDictionary.Main.Controls;
using DataDictionary.Main.Controls.ComboBoxList;
using DataDictionary.Main.Dialogs;
using DataDictionary.Main.Enumerations;
using DataDictionary.Main.Messages;
using DataDictionary.Resource;
using DataDictionary.Resource.Enumerations;
using System.ComponentModel;
using Toolbox.BindingTable;

namespace DataDictionary.Main.Forms.Scripting
{
    partial class Document : ApplicationData
    {
        // An issue was identified is that XSML is not supported by browsers anymore.
        // This means I cannot test the XML Transform in the browser.
        // The move appears to be to go with JSON for data (replacing XML).
        // But JSON has nothing that does the job of an XML Transform.
        // Instead JSON depends on just in time scripting by 3rd party processing (like JINT).
        // The schema would need to use System.Text.Json.Nodes.
        // See: https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/use-dom
        // This is an area that I don't know anything about and will take considerable research.


        TemplateIndex templateIndex = new TemplateIndex();
        DocumentIndex documentIndex = new DocumentIndex();
        TemporalIndex? temporalIndex = null;
        FormBinding formBinding;

        public override Boolean IsOpenItem(object? item)
        { return item is ITemplateIndex key && templateIndex.Equals(key); }

        public Document() : base()
        {
            InitializeComponent();

            formBinding = new FormBinding(
                templateBinding: bindingTemplate,
                schemaBinding: bindingSchema,
                transformBinding: bindingTransform,
                documentBinding: bindingDocument,
                subjectBinding: bindingSubject,
                otherBinding: bindingOther);

            SetRowState(bindingDocument);
            SetIcon(bindingDocument);
            SetTitle(bindingDocument);

            SetCommand(ButtonType.Delete);

            subjectAddCommand.Image = ScopeType.ModelObject.GetImage(ButtonType.Add);
            subjectSelectCommand.Image = ScopeType.ModelObject.GetImage(ButtonType.Select);
            subjectDeleteCommand.Image = ScopeType.ModelObject.GetImage(ButtonType.Delete);

            schemaOpenCommand.Image = ScopeType.ScriptingSchema.GetImage(ButtonType.Open);
            schemaBuildCommand.Image = ScopeType.ScriptingSchema.GetImage(ButtonType.Export);
            schemaSaveCommand.Image = ScopeType.ScriptingSchema.GetImage(ButtonType.Save);

            transformOpenCommand.Image = ScopeType.ScriptingTransform.GetImage(ButtonType.Open);
            transformSaveCommand.Image = ScopeType.ScriptingTransform.GetImage(ButtonType.Save);

            scriptedOpenCommand.Image = ScopeType.ScriptingDocument.GetImage(ButtonType.Open);
            scriptedBuildCommand.Image = ScopeType.ScriptingDocument.GetImage(ButtonType.Export);
            scriptedSaveCommand.Image = ScopeType.ScriptingDocument.GetImage(ButtonType.Save);


        }

        public Document(ITemplateIndex template, IDocumentIndex? document, Func<ITemplateData> getData) : this()
        {
            templateIndex = new TemplateIndex(template);
            formBinding.GetData = getData;

            if (document is IDocumentIndex key)
            { documentIndex = new DocumentIndex(key); }
        }

        public Document(IDocumentIndex document) : this()
        { documentIndex = new DocumentIndex(document); }

        public Document(IDocumentIndex document, Func<ITemplateData> getData) : this(document)
        { formBinding.GetData = getData; }

        private void Document_Load(object sender, EventArgs e)
        {
            if (documentIndex.HasValue)
            {
                formBinding.LoadValue(documentIndex);
                DoBinding();
            }
            else if (formBinding.TryCreate(templateIndex, ref documentIndex, out Exception? exception))
            {
                formBinding.LoadValue(documentIndex);
                SendMessage(new RefreshNavigation());
                DoBinding();
            }
            else
            { IsLocked(true); throw exception; }

            void DoBinding()
            {
                formBinding.TemplateData.AddBinding(templateTitleData, e => e.TemplateTitle);
                formBinding.DocumentData.AddBinding(documentTitleData, e => e.DocumentTitle);

                // Object tab (Input)
                ScopeNameList.Load(subjectScopeColumn, XmlBuilder.SupportedScopes());
                ScopeNameList.Load(subjectScopeData, XmlBuilder.SupportedScopes());

                formBinding.SubjectData.AddBinding(subjectData);
                formBinding.SubjectData.AddBinding(subjectScopeData, e => e.SubjectScope, ScopeNameList.NullValue);

                formBinding.SubjectData.AddBinding(subjectPathData, e => e.SubjectPath,
                    (p) => p.MemberFullPath, (c) => new PathItem(PathItem.Parse(c)));

                formBinding.OtherData.AddBinding(isInModelData, e => e.IsObjectInModel);
                formBinding.SubjectData.AddBinding(buildSubjectData, e => e.BuildSubject);

                // Schema Tab (Input)
                SchemaDefinitionList.Load(schemaIdData, formBinding.SchemaData.AsBindingList());
                formBinding.DocumentData.AddBinding(schemaIdData, e => e.SchemaId, SchemaDefinitionList.NullValue);
                formBinding.OtherData.AddBinding(structuredFileLocationData, e => e.SchemaDirectory);

                formBinding.DocumentData.AddBinding(structuredFileNameData, e => e.StructuredFile.FileName);
                formBinding.DocumentData.AddBinding(structuredFileContentData, e => e.StructuredFile.FileContent);

                // Transform Tab
                TransformList.Load(transformIdData, formBinding.TransformData.AsBindingList());
                formBinding.DocumentData.AddBinding(transformIdData, e => e.TransformId, TransformList.NullValue);
                formBinding.OtherData.AddBinding(transformFileLocationData, e => e.TransformDirectory);

                formBinding.OtherData.AddBinding(transformFileNameData, e => e.TransformFileName);
                formBinding.OtherData.AddBinding(transformFileContentData, e => e.TransformFileContent);

                // Scripted Tab
                formBinding.OtherData.AddBinding(scriptedFileLocationData, e => e.ScriptedDirectory);
                formBinding.OtherData.AddBinding(scriptedFileName, e => e.ScriptedFileName);
                formBinding.OtherData.AddBinding(scriptedFileContent, e => e.ScriptedFileContent);

                ValidateChildren();

                // Security
                IsLocked(formBinding.GetLocked());
                SetAuthorization(formBinding.Authorize);
            }
        }

        protected override void AddCommand_Click(Object? sender, EventArgs e)
        {
            base.AddCommand_Click(sender, e);
        }

        protected override void DeleteCommand_Click(Object? sender, EventArgs e)
        {
            base.DeleteCommand_Click(sender, e);
        }

        protected override void OpenFromDatabaseCommand_Click(Object? sender, EventArgs e)
        {
            base.OpenFromDatabaseCommand_Click(sender, e);
        }

        protected override void SaveToDatabaseCommand_Click(Object? sender, EventArgs e)
        {
            base.SaveToDatabaseCommand_Click(sender, e);
        }

        protected override void DeleteFromDatabaseCommand_Click(Object? sender, EventArgs e)
        {
            base.DeleteFromDatabaseCommand_Click(sender, e);
        }

        protected override void HistoryCommand_Click(Object sender, EventArgs e)
        {
            base.HistoryCommand_Click(sender, e);
        }

        #region Main
        private void DocumentTitleData_Validated(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document)
                && formBinding.SubjectData.TryGetCurrent(out DocumentSubjectValue? subject)
                && (String.IsNullOrWhiteSpace(document.DocumentTitle)
                    || document.DocumentTitle == new DocumentValue().DocumentTitle))
            { document.DocumentTitle = subject.SubjectPath.Member; }
        }
        #endregion

        #region Subject Tab
        private void SubjectSelectCommand_Click(object sender, EventArgs e)
        {
            using (SelectionDialog dialog = new SelectionDialog(this))
            {
                dialog.MultiSelect = true;
                dialog.FilterScopes.AddRange(XmlBuilder.SupportedScopes());
                dialog.BuildData(formBinding.SubjectData.Select(s => new PathIndex(new DocumentSubjectIndex(s))));

                if (dialog.ShowDialog(this) is DialogResult.OK)
                {
                    var selected = dialog.SelectedByNamedScope().OfType<IPathIndex>().Select(s => new PathIndex(s)).ToList();
                    var current = formBinding.SubjectData.Where(w => BusinessData.Model.IsInModel(w)).ToList();

                    var toRemove = current.ExceptBy(selected, k => new PathIndex(new DocumentSubjectIndex(k))).ToList();
                    var toAdd = selected.Except(current.Select(s => new PathIndex(new DocumentSubjectIndex(s)))).ToList();

                    if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document))
                    {
                        foreach (PathIndex item in toAdd)
                        { formBinding.SubjectData.Add(new DocumentSubjectValue(document, item)); }

                        formBinding.SubjectData.RemoveRange(toRemove);
                    }

                    structuredFileNameData.ValidateChildren();
                    documentTitleData.ValidateChildren();
                }
            }
        }

        private void SubjectScopeData_Validated(object sender, EventArgs e)
        {
            if (formBinding.OtherData.TryGetCurrent(out OtherBinding? other))
            {
                other.OnPropertyChanged(nameof(other.IsObjectInModel));
            }
        }

        private void SubjectPathData_Validated(object sender, EventArgs e)
        { }

        private void SubjectAddCommand_Click(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document))
            {
                DocumentSubjectValue newValue = new DocumentSubjectValue(document);
                formBinding.SubjectData.Add(newValue);
                formBinding.SubjectData.TrySetCurrent(newValue);
            }
        }

        private void SubjectDeleteCommand_Click(object sender, EventArgs e)
        {
            if (formBinding.SubjectData.TryGetCurrent(out DocumentSubjectValue? subject))
            { formBinding.SubjectData.Remove(subject); }
        }

        private void BindingSubject_CurrentChanged(object sender, EventArgs e)
        {
            Boolean hasCurrent = formBinding.SubjectData.TryGetCurrent(out _);
            subjectDeleteCommand.Enabled = hasCurrent;
            subjectScopeData.Enabled = hasCurrent;
            subjectPathData.Enabled = hasCurrent;
        }

        private void SubjectData_Validated(object sender, EventArgs e)
        {
            Boolean hasCurrent = formBinding.SubjectData.TryGetCurrent(out _);
            subjectDeleteCommand.Enabled = hasCurrent;
            subjectScopeData.Enabled = hasCurrent;
            subjectPathData.Enabled = hasCurrent;
        }

        private void IsInModelData_Validated(object sender, EventArgs e)
        { }
        #endregion

        #region Schema Tab

        private void SchemaIdData_Validated(object sender, EventArgs e)
        {
            errorProvider.SetError(schemaIdData.ErrorControl, String.Empty);
            structuredFileLocationData.ValidateChildren();
            structuredFileNameData.ValidateChildren();
        }

        private void StructuredFileNameData_Validated(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document))
            {
                if (formBinding.SubjectData.TryGetCurrent(out DocumentSubjectValue? subject)
                    && formBinding.SchemaData.TryGetCurrent(out SchemaDefinitionValue? schema)
                    && new SchemaDefinitionIndex(document).HasValue
                    && (String.IsNullOrWhiteSpace(document.StructuredFileName)
                        || formBinding.SubjectData.Count == 1))
                {
                    document.StructuredFile.FileName = String.Concat(
                        schema.FilePrefix,
                        subject.SubjectPath.Member,
                        schema.FileSuffix,
                        ".", schema.FileExtension);
                }

                document.StructuredFile.IsValid(out Exception? exception);
                errorProvider.SetError(structuredFileNameData.ErrorControl, exception);
            }
            else { throw ThrowDataNotFound(sender); } // Should never occur
        }

        private void SchemaFileContentData_Validated(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document))
            {
                document.StructuredFile.TryParseXml(out Exception? exception);
                errorProvider.SetError(structuredFileContentData.ErrorControl, exception);
            }
            else { throw ThrowDataNotFound(sender); } // Should never occur
        }

        private void SchemaOpenCommand_Click(object sender, EventArgs e)
        {
            if (formBinding.OtherData.TryGetCurrent(out OtherBinding? other)
                && other.TryGetSchemaDirectory(out IDirectoryValue? directory)
                && other.TryGetSchemaFile(out IFileValue? file))
            { DoWork(openFileDialog.OpenDialog(directory, file), onCompleting); }

            void onCompleting(RunWorkerCompletedEventArgs args)
            {
                structuredFileNameData.ValidateChildren();
                structuredFileContentData.ValidateChildren();

                if (args.Error is not null)
                { throw args.Error; }
            }
        }

        private void SchemaSaveCommand_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void SchemaBuildCommand_Click(object sender, EventArgs e)
        {
            structuredFileNameData.ValidateChildren();
            formBinding.BuildFileContent();

            structuredFileContentData.ValidateChildren();
        }
        #endregion
        #region Transform Tab

        private void TransformIdData_Validated(object sender, EventArgs e)
        {
            errorProvider.SetError(transformIdData.ErrorControl, String.Empty);

            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document))
            {
                TransformIndex key = new TransformIndex(document);

                if (key.HasValue)
                { formBinding.TransformData.TrySetCurrent(w => key.Equals(w)); }

                transformFileContentData.ValidateChildren();
                transformFileNameData.ValidateChildren();
            }
            else { throw ThrowDataNotFound(sender); } // Should never occur
        }

        private void TransformOpenCommand_Click(object sender, EventArgs e)
        {
            if (formBinding.OtherData.TryGetCurrent(out OtherBinding? other)
                && other.TryGetTransformDirectory(out IDirectoryValue? directory)
                && other.TryGetTransformFile(out IFileValue? file))
            { DoWork(openFileDialog.OpenDialog(directory, file), onCompleting); }

            void onCompleting(RunWorkerCompletedEventArgs args)
            {
                other.OnPropertyChanged(nameof(other.TransformFileName));
                other.OnPropertyChanged(nameof(other.TransformFileContent));

                transformFileContentData.ValidateChildren();
                transformFileNameData.ValidateChildren();

                if (args.Error is not null)
                { throw args.Error; }
            }
        }

        private void TransformSaveCommand_Click(object sender, EventArgs e)
        {
            if (formBinding.OtherData.TryGetCurrent(out OtherBinding? other)
                && other.TryGetTransformDirectory(out IDirectoryValue? directory)
                && other.TryGetTransformFile(out IFileValue? file))
            { DoWork(saveFileDialog.SaveDialog(directory, file), onCompleting); }

            void onCompleting(RunWorkerCompletedEventArgs args)
            {
                other.OnPropertyChanged(nameof(other.TransformFileName));
                other.OnPropertyChanged(nameof(other.TransformFileContent));

                if (args.Error is not null)
                { throw args.Error; }
            }

        }

        private void TransformFileNameData_Validated(object sender, EventArgs e)
        {
            if (formBinding.OtherData.TryGetCurrent(out OtherBinding? other)
                && other.TryGetTransformFile(out IFileValue? file))
            {
                file.IsValid(out Exception? exception);
                errorProvider.SetError(transformFileNameData.ErrorControl, exception);
            }
            else { throw ThrowDataNotFound(sender); } // Should never occur
        }

        private void TransformFileContentData_Validated(object sender, EventArgs e)
        {
            if (formBinding.OtherData.TryGetCurrent(out OtherBinding? other)
                && other.TryGetTransformFile(out IFileValue? file))
            {
                file.TryParseXml(out Exception? exception);
                errorProvider.SetError(transformFileContentData.ErrorControl, exception);
            }
            else { throw ThrowDataNotFound(sender); } // Should never occur
        }
        #endregion

        #region Scripted Tab
        private void ScriptedOpenCommand_Click(object sender, EventArgs e)
        {
            if (formBinding.OtherData.TryGetCurrent(out OtherBinding? other)
                && other.TryGetScriptedDirectory(out IDirectoryValue? directory)
                && other.TryGetScriptedFile(out IFileValue? file))
            { DoWork(openFileDialog.OpenDialog(directory, file), onCompleting); }

            void onCompleting(RunWorkerCompletedEventArgs args)
            {
                other.OnPropertyChanged(nameof(other.ScriptedFileName));
                other.OnPropertyChanged(nameof(other.ScriptedFileContent));

                if (args.Error is not null)
                { throw args.Error; }
            }
        }

        private void ScriptedBuildCommand_Click(object sender, EventArgs e)
        {
            if (formBinding.OtherData.TryGetCurrent(out OtherBinding? other))
            {
                other.TryExecuteTransform(out Exception? exception);
                other.OnPropertyChanged(nameof(other.ScriptedFileContent));
                errorProvider.SetError(scriptedFileContent.ErrorControl, exception);
            }
            else { throw ThrowDataNotFound(sender); } // Should never occur
        }

        private void ScriptedSaveCommand_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion
        private void BindingOther_CurrentItemChanged(object sender, EventArgs e)
        {
            if (formBinding.OtherData.TryGetCurrent(out OtherBinding? otherData))
            {
                if (otherData.TryGetSchemaDirectory(out IDirectoryValue? schemaDirectory))
                {
                    schemaDirectory.IsValid(out Exception? schema);
                    schemaOpenCommand.Enabled = schema is null;
                    schemaSaveCommand.Enabled = schema is null;
                    errorProvider.SetError(structuredFileLocationData.ErrorControl, schema);
                }

                if (otherData.TryGetTransformDirectory(out IDirectoryValue? transformDirectory))
                {
                    transformDirectory.IsValid(out Exception? transform);
                    transformOpenCommand.Enabled = transform is null;
                    transformSaveCommand.Enabled = transform is null;
                    errorProvider.SetError(transformFileLocationData.ErrorControl, transform);
                }

                if (otherData.TryGetScriptedDirectory(out IDirectoryValue? scriptedDirectory))
                {
                    scriptedDirectory.IsValid(out Exception? scripted);
                    scriptedOpenCommand.Enabled = scripted is null;
                    scriptedSaveCommand.Enabled = scripted is null;
                    errorProvider.SetError(scriptedFileLocationData.ErrorControl, scripted);
                }
            }
            else { throw ThrowDataNotFound(sender); } // Should never occur
        }


        private Exception ThrowDataNotFound(object source, params IEnumerable<KeyValuePair<String, String>> data)
        {   // This is never expected to be called as Data should always exist.

            Exception result = new InvalidOperationException("data not found");

            if (source is Control control)
            { result.Data.Add(nameof(control.Name), control.Name); }

            foreach (KeyValuePair<String, String> item in data)
            { result.Data.Add(item.Key, item.Value); }

            return result;
        }


    }
}
