using DataDictionary.BusinessLayer.AppScripting;
using DataDictionary.BusinessLayer.ToolSet;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;
using Toolbox.BindingTable;

namespace DataDictionary.Main.Forms.Scripting
{
    partial class Document
    {
        // Allows the DataBinding.TryGetCurrent function to be passed in.
        delegate Boolean TryGetCurrent<TOut>([NotNullWhen(true)] out TOut? outputValue);

        /// <summary>
        /// Class contains supplemental binding values.
        /// </summary>
        [Obsolete("Working to remove")]
        class OtherBinding : IBindingPropertyChanged, IBindingRowState
        {   // This is a wrapper class to create additional properties that don't exist in the business layer.
            // They also need to be "simplified" so Data Binding would work.
            // 
            // To get this to work, OnPropertyChanged needs to be called from outside.
            // DataBinding then sees the change and updates the field.
            // 
            // Could not bind using IDirectoryValue.
            // FindGoodRow throws exceptions during OnPropertyChanged.
            // It is suspected the use of an interface.
            // Other possibility is that OnPropertyChanged passed with the complex types
            // while the actual binding is a child of the complex type.
            // 
            // TODO: Would prefer to implement this in the Business Layer but don't know how it would work.
            // * Figured this out. The method needs to be passed during the InsertItem call.

            public required TryGetCurrent<TemplateValue> GetTemplate { private get; init; }
            public required TryGetCurrent<SchemaDefinitionValue> GetSchema { private get; init; }
            public required TryGetCurrent<TransformValue> GetTransform { private get; init; }
            public required TryGetCurrent<DocumentValue> GetDocument { private get; init; }
            public required TryGetCurrent<DocumentSubjectValue> GetSubject { private get; init; }

            [Obsolete("Working to remove")]
            public String SchemaDirectory
            {
                get
                {
                    if (TryGetSchemaDirectory(out IDirectoryValue? directory))
                    { return directory.InitialDirectory; }
                    else { return String.Empty; }
                }
            }

            [Obsolete("Working to remove")]
            public String SchemaFileName
            {
                get
                {
                    if (TryGetSchemaFile(out IFileValue? file))
                    { return file.FileName; }
                    else { return String.Empty; }
                }
                set
                {
                    if (TryGetSchemaFile(out IFileValue? file))
                    { file.FileName = value; }

                    OnPropertyChanged(nameof(SchemaFileName));
                }
            }

            [Obsolete("Working to remove")]
            public String SchemaFileContent
            {
                get
                {
                    if (TryGetSchemaFile(out IFileValue? file))
                    { return file.FileContent; }
                    else { return String.Empty; }
                }
                set
                {
                    if (TryGetSchemaFile(out IFileValue? file))
                    { file.FileContent = value; }

                    OnPropertyChanged(nameof(TransformFileContent));
                }
            }

            [Obsolete("Working to remove")]
            public Boolean TryGetSchemaDirectory([NotNullWhen(true)] out IDirectoryValue? directory)
            {
                directory = null;

                if (GetDocument(out DocumentValue? document))
                {
                    if (new SchemaDefinitionIndex(document).HasValue
                        && GetSchema(out SchemaDefinitionValue? schema)
                        && schema.IsDirectoryValid(out _))
                    { directory = schema; }
                    else if (GetTemplate(out TemplateValue? template))
                    { directory = template; }
                }

                return directory is not null;
            }

            [Obsolete("Working to remove")]
            public Boolean TryGetSchemaFile([NotNullWhen(true)] out IFileValue? file)
            {
                file = null;

                if (GetDocument(out DocumentValue? document))
                { file = document.StructuredFile; }

                return file is not null;
            }

            [Obsolete("Working to remove")]
            public String TransformDirectory
            {
                get
                {
                    if (TryGetTransformDirectory(out IDirectoryValue? directory))
                    { return directory.InitialDirectory; }
                    else { return String.Empty; }
                }
            }

            [Obsolete("Working to remove")]
            public String TransformFileName
            {
                get
                {
                    if (TryGetTransformFile(out IFileValue? file))
                    { return file.FileName; }
                    else { return String.Empty; }
                }
                set
                {
                    if (GetDocument(out DocumentValue? document))
                    {
                        if (document.TransformId != Guid.Empty)
                        { document.TransformId = Guid.Empty; }

                        if (GetTransform(out TransformValue? transform))
                        { document.TransformFile.FileContent = transform.FileContent; }

                        document.TransformFile.FileName = value;
                    }

                    OnPropertyChanged(nameof(TransformFileName));
                }
            }

            [Obsolete("Working to remove")]
            public String TransformFileContent
            {
                get
                {
                    if (TryGetTransformFile(out IFileValue? file))
                    { return file.FileContent; }
                    else { return String.Empty; }
                }
                set
                {
                    if (GetDocument(out DocumentValue? document))
                    {
                        if (document.TransformId != Guid.Empty)
                        { document.TransformId = Guid.Empty; }

                        document.TransformFile.FileContent = value;
                    }

                    OnPropertyChanged(nameof(TransformFileContent));
                }
            }

            public Boolean TryGetTransformDirectory([NotNullWhen(true)] out IDirectoryValue? directory)
            {
                directory = null;

                if (GetDocument(out DocumentValue? document))
                {
                    if (new TemplateIndex(document).HasValue
                        && GetTemplate(out TemplateValue? template))
                    { directory = template; }
                }

                return directory is not null;
            }

            public Boolean TryGetTransformFile([NotNullWhen(true)] out IFileValue? file)
            {
                file = null;

                if (GetDocument(out DocumentValue? document))
                {
                    if (new TransformIndex(document).HasValue
                        && GetTransform(out TransformValue? transform))
                    { file = transform; }
                    else { file = document.TransformFile; }
                }

                return file is not null;
            }

            [Obsolete("Working to remove")]
            public String ScriptedDirectory
            {
                get
                {
                    if (TryGetScriptedDirectory(out IDirectoryValue? directory))
                    { return directory.InitialDirectory; }
                    else { return String.Empty; }
                }
            }

            [Obsolete("Working to remove")]
            public String ScriptedFileName
            {
                get
                {
                    if (TryGetScriptedFile(out IFileValue? file))
                    { return file.FileName; }
                    else { return String.Empty; }
                }
                set
                {
                    if (TryGetScriptedFile(out IFileValue? file))
                    { file.FileName = value; }

                    OnPropertyChanged(nameof(ScriptedFileName));
                }
            }

            [Obsolete("Working to remove")]
            public String ScriptedFileContent
            {
                get
                {
                    if (TryGetScriptedFile(out IFileValue? file))
                    { return file.FileContent; }
                    else { return String.Empty; }
                }
                set
                {
                    if (TryGetScriptedFile(out IFileValue? file))
                    { file.FileContent = value; }

                    OnPropertyChanged(nameof(ScriptedFileContent));
                }
            }

            public Boolean TryGetScriptedDirectory([NotNullWhen(true)] out IDirectoryValue? directory)
            {
                directory = null;

                if (GetDocument(out DocumentValue? document))
                {
                    if (new TransformIndex(document).HasValue
                        && GetTransform(out TransformValue? transform)
                        && transform.IsDirectoryValid(out _))
                    { directory = transform; }
                    else if (GetTemplate(out TemplateValue? template))
                    { directory = template; }
                }

                return directory is not null;
            }

            public Boolean TryGetScriptedFile([NotNullWhen(true)] out IFileValue? file)
            {
                file = null;

                if (GetDocument(out DocumentValue? document))
                { file = document.ScriptedFile; }

                return file is not null;
            }

            public Boolean TryExecuteTransform([NotNullWhen(false)] out Exception? exception)
            {
                exception = null;

                if (TryGetSchemaFile(out IFileValue? source)
                    && TryGetTransformFile(out IFileValue? process)
                    && TryGetScriptedFile(out IFileValue? result))
                {
                    // Setup the XML Transform
                    XslCompiledTransform xslt = new XslCompiledTransform();
                    using (StringReader xsltReader = new StringReader(process.FileContent))
                    using (XmlReader xmlReader = XmlReader.Create(xsltReader))
                    { xslt.Load(xmlReader); }

                    // Execute the XML Transform
                    using (StringReader xmlInputReader = new StringReader(source.FileContent))
                    using (XmlReader xmlReader = XmlReader.Create(xmlInputReader))
                    using (StringWriter stringWriter = new StringWriter())
                    {
                        try
                        { xslt.Transform(xmlReader, null, stringWriter); }
                        catch (Exception ex)
                        {
                            ex.Data.Add(nameof(SchemaFileName), source.FileName);
                            ex.Data.Add(nameof(TransformFileName), process.FileName);
                            exception = ex;
                        }

                        result.FileContent = stringWriter.ToString();
                    }
                }
                else
                {   // Should not occur
                    exception = new InvalidOperationException();
                    exception.Data.Add(nameof(SchemaFileName), SchemaFileName);
                    exception.Data.Add(nameof(TransformFileName), TransformFileName);
                    exception.Data.Add(nameof(ScriptedFileName), ScriptedFileName);
                }

                return exception is null;
            }

            [Obsolete("Working to remove")]
            public Boolean IsObjectInModel
            {
                get
                {

                    if (GetSubject(out DocumentSubjectValue? value))
                    { return BusinessData.Model.IsInModel(value); }
                    else { return false; }
                }
            }

            public event PropertyChangedEventHandler? PropertyChanged;

            /// <inheritdoc cref="BindingPropertyChanged.OnPropertyChanged"/>
            public virtual void OnPropertyChanged(String propertyName)
            { this.OnPropertyChanged(PropertyChanged, propertyName); }

            // Needed for DataBinding class, but not actually used.
            public event EventHandler<RowStateEventArgs>? RowStateChanged;
            public DataRowState RowState()
            { throw new InvalidOperationException(); }
        }

        class FormBinding : PresenterData<DocumentIndex>
        {
            public Func<ITemplateData> GetData { get; set; } = () => BusinessData.Templates;
            public DataBinding<TemplateValue> TemplateData { get; }
            public DataBinding<SchemaDefinitionValue> SchemaData { get; }
            public DataBinding<TransformValue> TransformData { get; }
            public DataBinding<DocumentValue> DocumentData { get; }
            public DataBinding<DocumentSubjectValue> SubjectData { get; }

            /// <summary>
            /// This is additional data elements for Data Binding.
            /// </summary>
            /// <remarks>
            /// It is setup to fake an actual data set, even with only one data item in it.
            /// This could be done other approaches but it is being done this way to leverage existing code.
            /// </remarks>
            public DataBinding<OtherBinding> OtherData { get; }
            OtherBinding otherValue; // Internal reference so I can deal with the values directly

            public FormBinding(
                BindingSource templateBinding,
                BindingSource schemaBinding,
                BindingSource transformBinding,
                BindingSource documentBinding,
                BindingSource subjectBinding,
                BindingSource otherBinding) : base()
            {
                TemplateData = new DataBinding<TemplateValue>(templateBinding, GetData);
                SchemaData = new DataBinding<SchemaDefinitionValue>(schemaBinding, () => GetData().Schemata);
                TransformData = new DataBinding<TransformValue>(transformBinding, () => GetData().Transforms);
                DocumentData = new DataBinding<DocumentValue>(documentBinding, () => GetData().Documents);
                SubjectData = new DataBinding<DocumentSubjectValue>(subjectBinding, () => GetData().DocumentSubjects);

                otherValue = new OtherBinding()
                {
                    GetTemplate = TemplateData.TryGetCurrent,
                    GetSchema = SchemaData.TryGetCurrent,
                    GetTransform = TransformData.TryGetCurrent,
                    GetDocument = DocumentData.TryGetCurrent,
                    GetSubject = SubjectData.TryGetCurrent
                };

                IBindingList<OtherBinding> otherValues = new BindingView<OtherBinding>(new BindingList<OtherBinding>()) { otherValue };
                OtherData = new DataBinding<OtherBinding>(otherBinding, () => { return otherValues; });

                GetLocked = TemplateData.GetLocked;
                GetAuthorization = () => TemplateData.GetAuthorization(BusinessData.Authorization);
            }


            public override void LoadValue(DocumentIndex key)
            {
                DocumentData.LoadBinding(w => key.Equals(w));
                SubjectData.LoadBinding(w => key.Equals(w));

                if (DocumentData.TryGetSingle(out DocumentValue? document))
                {
                    TemplateIndex templateKey = new TemplateIndex(document);

                    TemplateData.LoadBinding(w => templateKey.Equals(w));
                    SchemaData.LoadBinding(w => templateKey.Equals(w));
                    TransformData.LoadBinding(w => templateKey.Equals(w));
                    OtherData.LoadBinding(w => true);
                }

                // OtherData needs to be informed when it needs to recompute what the values are. 
                // Set that up here.
                DocumentData.ListChanged += DocumentData_ListChanged;
                TemplateData.ListChanged += TemplateData_ListChanged;
                SchemaData.ListChanged += SchemaData_ListChanged;
                TransformData.ListChanged += TransformData_ListChanged;
                SubjectData.CurrentChanged += SubjectData_CurrentChanged;
                SubjectData.ListChanged += SubjectData_ListChanged;

                void DocumentData_ListChanged(Object? sender, ListChangedEventArgs e)
                {
                    if (e.PropertyDescriptor is PropertyDescriptor property)
                    {
                        if (property.Name is nameof(DocumentValue.SchemaId))
                        { otherValue.OnPropertyChanged(nameof(otherValue.SchemaDirectory)); }

                        if (property.Name is nameof(DocumentValue.TransformId))
                        {
                            otherValue.OnPropertyChanged(nameof(otherValue.ScriptedDirectory));
                            otherValue.OnPropertyChanged(nameof(otherValue.TransformDirectory));
                            otherValue.OnPropertyChanged(nameof(otherValue.TransformFileName));
                            otherValue.OnPropertyChanged(nameof(otherValue.TransformFileContent));
                        }
                    }
                }

                void TemplateData_ListChanged(Object? sender, ListChangedEventArgs e)
                {
                    if (e.PropertyDescriptor is PropertyDescriptor property
                        && property.Name is nameof(TemplateValue.InitialDirectory) or nameof(TemplateValue.RelativePath) or nameof(TemplateValue.RootFolder))
                    {
                        otherValue.OnPropertyChanged(nameof(otherValue.SchemaDirectory));
                        otherValue.OnPropertyChanged(nameof(otherValue.TransformDirectory));
                        otherValue.OnPropertyChanged(nameof(otherValue.ScriptedDirectory));
                    }
                }

                void SchemaData_ListChanged(Object? sender, ListChangedEventArgs e)
                {
                    if (e.PropertyDescriptor is PropertyDescriptor property
                        && property.Name is nameof(SchemaDefinitionValue.InitialDirectory) or nameof(SchemaDefinitionValue.RelativePath) or nameof(SchemaDefinitionValue.RootFolder))
                    {
                        otherValue.OnPropertyChanged(nameof(otherValue.SchemaDirectory));
                    }
                }

                void TransformData_ListChanged(Object? sender, ListChangedEventArgs e)
                {
                    if (e.PropertyDescriptor is PropertyDescriptor property
                        && property.Name is nameof(TransformValue.InitialDirectory) or nameof(TransformValue.RelativePath) or nameof(TransformValue.RootFolder))
                    {
                        otherValue.OnPropertyChanged(nameof(otherValue.TransformDirectory));
                        otherValue.OnPropertyChanged(nameof(otherValue.ScriptedDirectory));
                    }
                }

                void SubjectData_ListChanged(Object? sender, ListChangedEventArgs e)
                {
                    if (e.PropertyDescriptor is PropertyDescriptor property
                        && property.Name is nameof(DocumentSubjectValue.SubjectPath) or nameof(DocumentSubjectValue.SubjectScope))
                    { otherValue.OnPropertyChanged(nameof(otherValue.IsObjectInModel)); }
                }

                void SubjectData_CurrentChanged(Object? sender, EventArgs e)
                { otherValue.OnPropertyChanged(nameof(otherValue.IsObjectInModel)); }

            }


            public Boolean TryCreate(TemplateIndex template, ref DocumentIndex document, [NotNullWhen(false)] out Exception? exception)
            {
                if (GetData().TryCreate(template, out DocumentValue? value, out exception))
                { document = new DocumentIndex(value); }

                return exception is null;
            }

            public void BuildFileContent()
            {
                if (DocumentData.TryGetCurrent(out DocumentValue? value)
                    && SchemaData.TryGetCurrent(out SchemaDefinitionValue? schema))
                {
                    XDocument document = new XDocument(new XDeclaration("1.0", "utf-8", null));
                    XElement root = new XElement("Root");
                    var subjectValues = SubjectData.Where(w => w.BuildSubject).ToList();

                    XmlBuilderData nodeValues = new XmlBuilderData();
                    nodeValues.Load(new SchemaDefinitionIndex(schema), GetData().SchemataNodes);

                    foreach (DocumentSubjectValue item in subjectValues)
                    {
                        var builder = BusinessData.Model.GetBuilder(item);

                        if (builder is not null)
                        {
                            if (subjectValues.Count == 1)
                            { root = builder(nodeValues); }
                            else { root.Add(builder(nodeValues)); }
                        }
                    }

                    document.Add(root);
                    value.StructuredFile.FileContent = document.Format();
                }
            }

            // TODO: Add other functions that are dependent on if a value is selected.
            // DO NOT trust TryGetCurrent to return a correct value when nothing is selected.
            // Must check the current document value has a Key before executing function.
        }
    }
}
