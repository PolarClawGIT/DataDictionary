using DataDictionary.BusinessLayer.AppScripting;
using DataDictionary.BusinessLayer.ToolSet;
using DataDictionary.Main.Controls;
using DataDictionary.Main.Controls.ComboBoxList;
using DataDictionary.Main.Dialogs;
using DataDictionary.Main.Enumerations;
using DataDictionary.Main.Messages;
using DataDictionary.Resource;
using DataDictionary.Resource.Enumerations;
using System.ComponentModel;
using System.Xml.Linq;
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
        { return item is IDocumentIndex key && documentIndex.Equals(key); }

        /// <summary>
        /// Provides a mechanism to pass the Schema Index into the form to auto-populate on create.
        /// </summary>
        /// <remarks>This is only valid if the calling form passed the value as part of a New Document call.</remarks>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ISchemaDefinitionIndex InitialSchema { protected get; init; } = new SchemaDefinitionIndex();

        /// <summary>
        /// Provides a mechanism to pass the Transform Index into the form to auto-populate on create.
        /// </summary>
        /// <remarks>This is only valid if the calling form passed the value as part of a New Document call.</remarks>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ITransformIndex InitialTransform { protected get; init; } = new TransformIndex();

        public Document() : base()
        {
            InitializeComponent();

            formBinding = new FormBinding(
                templateBinding: bindingTemplate,
                schemaBinding: bindingSchema,
                transformBinding: bindingTransform,
                documentBinding: bindingDocument,
                subjectBinding: bindingSubject);

            SetRowState(bindingDocument);
            SetIcon(bindingDocument);
            SetTitle(bindingDocument);

            SetCommand(ButtonType.Delete);

            subjectAddCommand.Image = ScopeType.ModelObject.GetImage(ButtonType.Add);
            subjectSelectCommand.Image = ScopeType.ModelObject.GetImage(ButtonType.Select);
            subjectDeleteCommand.Image = ScopeType.ModelObject.GetImage(ButtonType.Delete);

            structuredFileOpenCommand.Image = ScopeType.ScriptingSchema.GetImage(ButtonType.Open);
            structuredFileBuildCommand.Image = ScopeType.ScriptingSchema.GetImage(ButtonType.Export);
            structuredFileSaveCommand.Image = ScopeType.ScriptingSchema.GetImage(ButtonType.Save);

            transformOpenCommand.Image = ScopeType.ScriptingTransform.GetImage(ButtonType.Open);
            transformSaveCommand.Image = ScopeType.ScriptingTransform.GetImage(ButtonType.Save);

            scriptedOpenCommand.Image = ScopeType.ScriptingDocument.GetImage(ButtonType.Open);
            scriptedBuildCommand.Image = ScopeType.ScriptingDocument.GetImage(ButtonType.Export);
            scriptedSaveCommand.Image = ScopeType.ScriptingDocument.GetImage(ButtonType.Save);
        }

        /// <summary>
        /// Constructor, causes a new Document to be created.
        /// </summary>
        /// <param name="template"></param>
        /// <param name="getData"></param>
        public Document(ITemplateIndex template, Func<ITemplateData>? getData = null) : this()
        {
            templateIndex = new TemplateIndex(template);

            if (getData is not null)
            { formBinding.GetData = getData; }
        }

        /// <summary>
        /// Constructor, uses existing Document.
        /// </summary>
        /// <param name="document"></param>
        /// <param name="getData"></param>
        public Document(IDocumentIndex document, Func<ITemplateData>? getData = null) : this()
        {
            documentIndex = new DocumentIndex(document);

            if (getData is not null)
            { formBinding.GetData = getData; }
        }

        private void Document_Load(object sender, EventArgs e)
        {
            if (documentIndex.HasValue)
            {
                formBinding.LoadValue(documentIndex);

                DoWork(formBinding.OpenFiles(), onCompleting);
            }
            else if (formBinding.TryCreate(templateIndex, ref documentIndex, out Exception? exception))
            {
                formBinding.LoadValue(documentIndex);

                if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? value))
                {   // Set the initial values, if any.
                    value.SchemaId = InitialSchema.SchemaId;
                    value.TransformId = InitialTransform.TransformId;
                }

                SendMessage(new RefreshNavigation());
                DoBinding();
            }
            else
            { IsLocked(true); throw exception; }

            void onCompleting(RunWorkerCompletedEventArgs args)
            { DoBinding(); }

            void DoBinding()
            {
                formBinding.TemplateData.AddBinding(templateTitleData, e => e.TemplateTitle);
                formBinding.DocumentData.AddBinding(documentTitleData, e => e.DocumentTitle);

                // Subject tab (Input)
                ScopeNameList.Load(subjectScopeColumn, XmlBuilder.SupportedScopes());
                ScopeNameList.Load(subjectScopeData, XmlBuilder.SupportedScopes());

                formBinding.SubjectData.AddBinding(subjectData);
                formBinding.SubjectData.AddBinding(subjectScopeData, e => e.SubjectScope, ScopeNameList.NullValue);
                formBinding.SubjectData.AddBinding(subjectPathData, e => e.SubjectPath);
                formBinding.SubjectData.AddBinding(isInModelData, e => e.InModel);
                formBinding.SubjectData.AddBinding(buildSubjectData, e => e.BuildSubject);

                // Structured File Tab (Input)
                SchemaDefinitionList.Load(schemaIdData, formBinding.SchemaData);
                formBinding.DocumentData.AddBinding(schemaIdData, e => e.SchemaId, SchemaDefinitionList.NullValue);

                formBinding.DocumentData.AddBinding(structuredFileLocationData, e => e.StructuredDirectoryName);
                formBinding.DocumentData.AddBinding(structuredFileNameData, e => e.StructuredFileName);
                formBinding.DocumentData.AddBinding(structuredFileContentData, e => e.StructuredFileContent);

                // Transform File Tab
                TransformList.Load(transformIdData, formBinding.TransformData);
                formBinding.DocumentData.AddBinding(transformIdData, e => e.TransformId, TransformList.NullValue);
                transformIdData.SelectedValue = InitialTransform.TransformId ?? TransformList.NullValue; //TODO: Will this work?

                formBinding.DocumentData.AddBinding(transformFileLocationData, e => e.TransformDirectoryName);
                formBinding.DocumentData.AddBinding(transformFileNameData, e => e.TransformFileName);
                formBinding.DocumentData.AddBinding(transformFileContentData, e => e.TransformFileContent);

                // Scripted File Tab
                formBinding.DocumentData.AddBinding(scriptedFileLocationData, e => e.ScriptedDirectoryName);
                formBinding.DocumentData.AddBinding(scriptedFileNameData, e => e.ScriptedFileName);
                formBinding.DocumentData.AddBinding(scriptedFileContentData, e => e.ScriptedFileContent);

                // Security
                ValidateChildren();
                IsLocked(formBinding.GetLocked());
                SetAuthorization(formBinding.Authorize);
            }


        }


        private void BindingTemplate_CurrentItemChanged(object sender, EventArgs e)
        {
            bindingDocument.ResetCurrentItem();
            StructuredValidate();
            TransformValidate();
            ScriptedValidate();
        }

        private void BindingSchema_CurrentItemChanged(object sender, EventArgs e)
        {
            bindingDocument.ResetCurrentItem();
            StructuredValidate();
            TransformValidate();
            ScriptedValidate();
        }

        private void BindingTransform_CurrentItemChanged(object sender, EventArgs e)
        {
            bindingDocument.ResetCurrentItem();
            bindingSubject.ResetCurrentItem();
            StructuredValidate();
            TransformValidate();
            ScriptedValidate();
        }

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
        { }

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

        #region Structured File Tab
        private void SchemaIdData_Validated(object sender, EventArgs e)
        {
            StructuredValidate();
            ScriptedValidate();
        }

        private void StructuredFileNameData_Validated(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document)
                && document.TryGetStructuredFile(out IFileValue? file))
            {
                file.IsValid(out Exception? exception);
                errorProvider.SetError(structuredFileNameData.ErrorControl, exception);
            }
            else { throw ThrowDataNotFound(sender); } // Should never occur
        }

        private void StructuredFileLocationData_Validated(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document)
                && document.TryGetStructuredDirectory(out IDirectoryValue? directory))
            {
                directory.IsValid(out Exception? exception);
                errorProvider.SetError(structuredFileLocationData, exception);
            }
            else { throw ThrowDataNotFound(sender); } // Should never occur
        }

        private void StructuredFileContentData_Validated(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document)
                && document.TryGetStructuredFile(out IFileValue? file))
            {
                file.FileContent.TryParse(out XDocument? _, out Exception? exception);
                errorProvider.SetError(structuredFileContentData.ErrorControl, exception);
            }
            else { throw ThrowDataNotFound(sender); } // Should never occur
        }

        private void StructuredFileOpenCommand_Click(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document)
                && document.TryGetStructuredDirectory(out IDirectoryValue? directory)
                && document.TryGetStructuredFile(out IFileValue? file))
            { DoWork(openFileDialog.OpenFile(directory, file), onCompleting); }
            else { throw ThrowDataNotFound(sender); } // Should never occur

            void onCompleting(RunWorkerCompletedEventArgs args)
            {
                if (String.IsNullOrWhiteSpace(document.DocumentTitle)
                    || document.DocumentTitle == new DocumentValue().DocumentTitle)
                { document.DocumentTitle = Path.GetFileNameWithoutExtension(document.StructuredFileName); }

                StructuredValidate();
                ScriptedValidate();

                if (args.Error is not null)
                { throw args.Error; }
            }
        }

        private void StructuredFileSaveCommand_Click(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document)
                 && document.TryGetStructuredDirectory(out IDirectoryValue? directory)
                 && document.TryGetStructuredFile(out IFileValue? file))
            { DoWork(saveFileDialog.SaveFile(directory, file), onCompleting); }
            else { throw ThrowDataNotFound(sender); } // Should never occur

            void onCompleting(RunWorkerCompletedEventArgs args)
            {
                StructuredValidate();

                if (args.Error is not null)
                { throw args.Error; }
            }
        }

        private void StructuredFileBuildCommand_Click(object sender, EventArgs e)
        {
            formBinding.BuildFileContent();

            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document)
                && formBinding.SubjectData.TryGetCurrent(out DocumentSubjectValue? subject)
                && formBinding.SchemaData.TryGetCurrent(out SchemaDefinitionValue? schema))
            {
                if (formBinding.SubjectData.Count == 1)
                {
                    document.StructuredFileName = String.Concat(
                        schema.FilePrefix,
                        subject.SubjectPath.Member,
                        schema.FileSuffix,
                        ".", schema.FileExtension);

                    document.DocumentTitle = subject.SubjectPath.Member;
                }
            }
            else { throw ThrowDataNotFound(sender); } // Should never occur

            StructuredValidate();
        }

        void StructuredValidate()
        {
            structuredFileLocationData.ValidateChildren();
            structuredFileNameData.ValidateChildren();
            structuredFileContentData.ValidateChildren();

            // Button and Control state
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document))
            {
                Boolean canOpen = document.TryGetStructuredDirectory(out IDirectoryValue? directory)
                    && directory.IsValid(out Exception? _);
                Boolean canSave = canOpen
                    && document.TryGetStructuredFile(out IFileValue? file)
                    && !String.IsNullOrWhiteSpace(file.FileContent);
                Boolean canBuild = formBinding.SubjectData.Count > 0;

                structuredFileOpenCommand.Enabled = canOpen;
                structuredFileSaveCommand.Enabled = canSave;
                structuredFileBuildCommand.Enabled = canBuild;
            }
        }
        #endregion

        #region Transform Tab
        private void TransformIdData_Validated(object sender, EventArgs e)
        {
            TransformValidate();
            ScriptedValidate();
        }

        private void TransformOpenCommand_Click(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document)
                && document.TryGetTransformDirectory(out IDirectoryValue? directory)
                && document.TryGetTransformFile(out IFileValue? file))
            { DoWork(openFileDialog.OpenFile(directory, file), onCompleting); }

            void onCompleting(RunWorkerCompletedEventArgs args)
            {
                document.TransformId = TransformList.NullValue;
                TransformValidate();
                ScriptedValidate();

                if (args.Error is not null)
                { throw args.Error; }
            }
        }

        private void TransformSaveCommand_Click(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document)
                && document.TryGetTransformDirectory(out IDirectoryValue? directory)
                && document.TryGetTransformFile(out IFileValue? file))
            { DoWork(saveFileDialog.SaveFile(directory, file), onCompleting); }

            void onCompleting(RunWorkerCompletedEventArgs args)
            {
                TransformValidate();

                if (args.Error is not null)
                { throw args.Error; }
            }
        }

        private void TransformFileLocationData_Validated(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document)
                && document.TryGetTransformDirectory(out IDirectoryValue? directory))
            {
                directory.IsValid(out Exception? exception);
                errorProvider.SetError(transformFileLocationData, exception);
            }
            else { throw ThrowDataNotFound(sender); } // Should never occur
        }

        private void TransformFileNameData_Validated(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document)
                && document.TryGetTransformFile(out IFileValue? file))
            {
                Boolean canEdit = !new TransformIndex(document).HasValue;
                transformFileNameData.Enabled = canEdit;

                file.IsValid(out Exception? exception);
                errorProvider.SetError(transformFileNameData, exception);
            }
            else { throw ThrowDataNotFound(sender); } // Should never occur
        }

        private void TransformFileContentData_Validated(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document)
                && document.TryGetTransformFile(out IFileValue? file))
            {
                Boolean canEdit = !new TransformIndex(document).HasValue;
                transformFileContentData.Enabled = canEdit;

                file.FileContent.TryParse(out XDocument? _, out Exception? exception);
                errorProvider.SetError(transformFileContentData, exception);
            }
            else { throw ThrowDataNotFound(sender); } // Should never occur
        }

        void TransformValidate()
        {
            transformFileLocationData.ValidateChildren();
            transformFileNameData.ValidateChildren();
            transformFileContentData.ValidateChildren();

            // Handle Buttons and control state
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document))
            {
                Boolean canOpen = document.TryGetTransformDirectory(out IDirectoryValue? directory)
                    && directory.IsValid(out Exception? _);
                Boolean canSave = canOpen && document.TryGetTransformFile(out IFileValue? file)
                    && !String.IsNullOrWhiteSpace(file.FileContent);

                transformOpenCommand.Enabled = canOpen;
                transformSaveCommand.Enabled = canSave;
            }
        }
        #endregion

        #region Scripted Tab
        private void ScriptedOpenCommand_Click(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document)
                && document.TryGetScriptedDirectory(out IDirectoryValue? directory)
                && document.TryGetScriptedFile(out IFileValue? file))
            { DoWork(openFileDialog.OpenFile(directory, file), onCompleting); }

            void onCompleting(RunWorkerCompletedEventArgs args)
            {
                ScriptedValidate();

                if (args.Error is not null)
                { throw args.Error; }
            }
        }

        private void ScriptedBuildCommand_Click(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document))
            {
                document.TryTransform(out Exception? exception);
                errorProvider.SetError(scriptedFileContentData, exception);

                String memberName = String.Empty;
                if (formBinding.SubjectData.TryGetSingle(out DocumentSubjectValue? subject))
                { memberName = subject.SubjectPath.Member; }
                else
                { memberName = String.Join("_", (document.DocumentTitle ?? String.Empty).Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries)).Trim(); }

                if (formBinding.TransformData.TryGetCurrent(out TransformValue? transform))
                {
                    document.ScriptedFileName = String.Concat(
                        transform.FilePrefix,
                        memberName,
                        transform.FileSuffix,
                        ".", transform.FileExtension);
                }

                ScriptedValidate();
            }
            else { throw ThrowDataNotFound(sender); } // Should never occur
        }

        private void ScriptedSaveCommand_Click(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document)
                && document.TryGetScriptedDirectory(out IDirectoryValue? directory)
                && document.TryGetScriptedFile(out IFileValue? file))
            { DoWork(saveFileDialog.SaveFile(directory, file), onCompleting); }

            void onCompleting(RunWorkerCompletedEventArgs args)
            {
                if (args.Error is not null)
                { throw args.Error; }
            }
        }

        private void ScriptedFileLocationData_Validated(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document)
                && document.TryGetScriptedDirectory(out IDirectoryValue? directory))
            {
                directory.IsValid(out Exception? exception);
                errorProvider.SetError(scriptedFileLocationData.ErrorControl, exception);
            }
            else { throw ThrowDataNotFound(sender); } // Should never occur
        }

        private void ScriptedFileNameData_Validated(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document)
                && document.TryGetScriptedFile(out IFileValue? file))
            {
                file.IsValid(out Exception? exception);
                errorProvider.SetError(scriptedFileNameData.ErrorControl, exception);
            }
            else { throw ThrowDataNotFound(sender); } // Should never occur
        }

        private void ScriptedFileContentData_Validated(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document)
                && document.TryGetScriptedFile(out IFileValue? file))
            {
                document.TryParseScripted(out Exception? exception);
                errorProvider.SetError(scriptedFileContentData.ErrorControl, exception);
            }
            else { throw ThrowDataNotFound(sender); } // Should never occur
        }

        void ScriptedValidate()
        {
            scriptedFileLocationData.ValidateChildren();
            scriptedFileNameData.ValidateChildren();
            scriptedFileContentData.ValidateChildren();

            // Handle Buttons and Control State
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? document))
            {
                Boolean canOpen = document.TryGetScriptedDirectory(out IDirectoryValue? directory)
                    && directory.IsValid(out Exception? _);
                Boolean canSave = canOpen
                    && document.TryGetScriptedFile(out IFileValue? file)
                    && !String.IsNullOrWhiteSpace(file.FileContent);
                Boolean canBuild = document.StructuredFileContent.TryParse(out XDocument? _, out Exception? _)
                    && document.TransformFileContent.TryParse(out XDocument? _, out Exception? _);

                scriptedOpenCommand.Enabled = canOpen;
                scriptedSaveCommand.Enabled = canSave;
                scriptedBuildCommand.Enabled = canBuild;
            }
        }
        #endregion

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
