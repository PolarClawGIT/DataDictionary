using DataDictionary.BusinessLayer.AppScripting;
using DataDictionary.BusinessLayer.ToolSet;
using DataDictionary.Main.Controls;
using DataDictionary.Main.Controls.ComboBoxList;
using DataDictionary.Main.Enumerations;
using DataDictionary.Main.Messages;
using DataDictionary.Resource.Enumerations;
using System.ComponentModel;

namespace DataDictionary.Main.Forms.Scripting
{
    partial class Template : ApplicationData
    {
        TemplateIndex templateIndex = new TemplateIndex();
        TemporalIndex? temporalIndex = null;
        FormBinding formBinding;

        public override Boolean IsOpenItem(object? item)
        { return item is ITemplateIndex key && templateIndex.Equals(key); }

        public Template() : base()
        {
            InitializeComponent();

            formBinding = new FormBinding(
                templateBinding: bindingTemplate,
                schemaBinding: bindingSchema,
                transformBinding: bindingTransform,
                documentBinding: bindingDocument)
            { DoWork = base.DoWork };

            SetRowState(
                bindingTemplate,
                bindingObject,
                bindingSchema,
                bindingTransform,
                bindingDocument);
            SetTitle(bindingTemplate);
            SetIcon(bindingTemplate);

            SetCommand(
                ButtonType.Delete,
                ButtonType.OpenDatabase,
                ButtonType.SaveDatabase,
                ButtonType.DeleteDatabase);

            schemaOpenCommand.Image = ScopeType.ScriptingSchema.GetImage(ButtonType.Open);
            schemaNewCommand.Image = ScopeType.ScriptingSchema.GetImage(ButtonType.Add);
            schemaDeleteCommand.Image = ScopeType.ScriptingSchema.GetImage(ButtonType.Delete);

            transformOpenCommand.Image = ScopeType.ScriptingTransform.GetImage(ButtonType.Open);
            transformNewCommand.Image = ScopeType.ScriptingTransform.GetImage(ButtonType.Add);
            transformDeleteCommand.Image = ScopeType.ScriptingTransform.GetImage(ButtonType.Delete);

            documentNewCommand.Image = ScopeType.ScriptingDocument.GetImage(ButtonType.Add);
            documentOpenCommand.Image = ScopeType.ScriptingDocument.GetImage(ButtonType.Open);
            documentDeleteCommand.Image = ScopeType.ScriptingDocument.GetImage(ButtonType.Delete);
        }

        public Template(ITemplateIndex? template) : this()
        {
            if (template is ITemplateIndex key)
            { templateIndex = new TemplateIndex(key); }
        }

        public Template(ITemplateIndex template, ITemporalIndex temporal) : this(template)
        { temporalIndex = new TemporalIndex(temporal); }

        private void Template_Load(object sender, EventArgs e)
        {
            if (temporalIndex is null)
            {
                if (templateIndex.HasValue)
                {
                    formBinding.LoadValue(templateIndex);
                    DoBinding();
                }
                else if (formBinding.TryCreate(ref templateIndex, out Exception? exception))
                {
                    formBinding.LoadValue(templateIndex);
                    SendMessage(new RefreshNavigation());
                    DoBinding();
                }
                else
                { IsLocked(true); throw exception; }
            }
            else
            { formBinding.LoadData(templateIndex, temporalIndex, onCompleting); }

            void onCompleting(RunWorkerCompletedEventArgs args)
            {
                if (args.Error is null)
                {
                    formBinding.LoadValue(templateIndex);
                    CommandButtons[ButtonType.Delete].Enabled = false;
                    CommandButtons[ButtonType.DeleteDatabase].Enabled = false;

                    DoBinding();
                }
            }

            void DoBinding()
            {
                formBinding.TemplateData.AddBinding(templateTitleData, e => e.TemplateTitle);
                formBinding.TemplateData.AddBinding(templateDescriptionData, e => e.TemplateDescription);

                DirectoryTypeList.Load(rootFolderData);
                formBinding.TemplateData.AddBinding(rootFolderData, e => e.RootFolder, DirectoryTypeList.NullValue);
                formBinding.TemplateData.AddBinding(relativePathData, e => e.RelativePath);
                formBinding.TemplateData.AddBinding(localPathData, e => e.InitialDirectory);

                // Schema Tab
                formBinding.SchemaData.AddBinding(schemaData);
                BindingSchema_CurrentChanged(bindingSchema, new EventArgs());

                // Transform Tab
                formBinding.TransformData.AddBinding(transformsData);
                BindingTransform_CurrentChanged(bindingTransform, new EventArgs());

                // Document Tab
                formBinding.DocumentData.AddBinding(documentData);
                BindingDocument_CurrentChanged(bindingDocument, new EventArgs());

                // Security
                ValidateChildren();
                IsLocked(formBinding.GetLocked());
                SetAuthorization(formBinding.Authorize);
            }
        }

        protected override void DeleteCommand_Click(Object? sender, EventArgs e)
        {
            base.DeleteCommand_Click(sender, e);

            formBinding.RemoveValue();
            IsLocked(true);
            SendMessage(new RefreshRow<TemplateIndex>(templateIndex));
            SendMessage(new RefreshNavigation());
        }

        protected override void OpenFromDatabaseCommand_Click(Object? sender, EventArgs e)
        {
            base.OpenFromDatabaseCommand_Click(sender, e);

            if (temporalIndex is null)
            { formBinding.LoadData(templateIndex, complete); }
            else { formBinding.LoadData(templateIndex, temporalIndex, complete); }

            void complete(RunWorkerCompletedEventArgs args)
            {
                IsLocked(formBinding.GetLocked());
                SendMessage(new RefreshRow<TemplateIndex>(templateIndex));
                SendMessage(new RefreshNavigation());
            }
        }

        protected override void SaveToDatabaseCommand_Click(Object? sender, EventArgs e)
        {
            base.SaveToDatabaseCommand_Click(sender, e);

            formBinding.SaveData(templateIndex, complete);

            void complete(RunWorkerCompletedEventArgs args)
            {
                IsLocked(formBinding.GetLocked());
                SendMessage(new RefreshRow<TemplateIndex>(templateIndex));
            }
        }

        protected override void DeleteFromDatabaseCommand_Click(Object? sender, EventArgs e)
        {
            base.DeleteFromDatabaseCommand_Click(sender, e);

            formBinding.DeleteData(templateIndex, complete);

            void complete(RunWorkerCompletedEventArgs args)
            { IsLocked(formBinding.GetLocked()); }
        }

        private void SchemaAddCommand_Click(object sender, EventArgs e)
        {
            Activate(() => new Forms.Scripting.SchemaDefinition(
                template: templateIndex,
                schema: null,
                getData: formBinding.GetData));
        }

        private void SchemaOpenCommand_Click(object sender, EventArgs e)
        {
            if (formBinding.SchemaData.TryGetCurrent(out SchemaDefinitionValue? value))
            {
                Activate(() => new Forms.Scripting.SchemaDefinition(
                    template: templateIndex,
                    schema: value,
                    getData: formBinding.GetData),
                    (form) => form.IsOpenItem(value));
            }
        }

        private void SchemaDeleteCommand_Click(object sender, EventArgs e)
        {
            if (formBinding.SchemaData.TryGetCurrent(out SchemaDefinitionValue? value))
            { formBinding.SchemaData.Remove(value); }
        }


        private void BindingSchema_CurrentChanged(object sender, EventArgs e)
        {
            if (formBinding.SchemaData.TryGetCurrent(out SchemaDefinitionValue? value))
            {
                schemaOpenCommand.Enabled = true;
                schemaDeleteCommand.Enabled = true;
            }
            else
            {
                schemaOpenCommand.Enabled = false;
                schemaDeleteCommand.Enabled = false;
            }
        }

        private void TransformNewCommand_Click(object sender, EventArgs e)
        {
            Activate(() => new Forms.Scripting.Transform(
                template: templateIndex,
                transform: null,
                getData: formBinding.GetData));
        }

        private void TransformOpenCommand_Click(object sender, EventArgs e)
        {
            if (formBinding.TransformData.TryGetCurrent(out TransformValue? value))
            {
                Activate(() => new Forms.Scripting.Transform(
                    template: templateIndex,
                    transform: value,
                    getData: formBinding.GetData),
                    (form) => form.IsOpenItem(value));
            }
        }

        private void TransformDeleteCommand_Click(object sender, EventArgs e)
        {
            if (formBinding.TransformData.TryGetCurrent(out TransformValue? value))
            { formBinding.TransformData.Remove(value); }
        }


        private void BindingTransform_CurrentChanged(object sender, EventArgs e)
        {
            if (formBinding.TransformData.TryGetCurrent(out TransformValue? value))
            {
                transformOpenCommand.Enabled = true;
                transformDeleteCommand.Enabled = true;
            }
            else
            {
                transformOpenCommand.Enabled = false;
                transformDeleteCommand.Enabled = false;
            }
        }


        private void DocumentNewCommand_Click(object sender, EventArgs e)
        {
            Activate(() => new Forms.Scripting.Document(
                template: templateIndex,
                getData: formBinding.GetData));
        }

        private void DocumentOpenCommand_Click(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? value))
            {
                Activate(() => new Forms.Scripting.Document(
                    document: value,
                    getData: formBinding.GetData));
            }
        }

        private void DocumentDeleteCommand_Click(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? value))
            { formBinding.DocumentData.Remove(value); }
        }

        private void BindingDocument_CurrentChanged(object sender, EventArgs e)
        {
            if (formBinding.DocumentData.TryGetCurrent(out DocumentValue? value))
            {
                documentOpenCommand.Enabled = true;
                documentDeleteCommand.Enabled = true;
            }
            else
            {
                documentOpenCommand.Enabled = false;
                documentDeleteCommand.Enabled = false;
            }
        }

        private void RootFolderData_Validated(object sender, EventArgs e)
        {
            errorProvider.SetError(rootFolderData.ErrorControl, String.Empty);

            if (formBinding.TemplateData.TryGetCurrent(out TemplateValue? template)
                 && template is IDirectoryValue directory
                 && !directory.IsValid(out Exception? exception))
            { errorProvider.SetError(rootFolderData.ErrorControl, exception); }
        }

        private void RelativePathData_SelectCommand(object sender, EventArgs e)
        {
            if (formBinding.TemplateData.TryGetCurrent(out TemplateValue? current))
            {
                folderBrowserDialog.Reset();
                folderBrowserDialog.RootFolder = current.RootFolder.GetSystemFolder();
                folderBrowserDialog.InitialDirectory = current.InitialDirectory;

                if (folderBrowserDialog.ShowDialog() is DialogResult.OK)
                { current.InitialDirectory = folderBrowserDialog.SelectedPath; }
            }
        }


    }
}
