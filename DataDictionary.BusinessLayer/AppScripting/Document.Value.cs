using DataDictionary.BusinessLayer.NamedScope;
using DataDictionary.BusinessLayer.ToolSet;
using DataDictionary.DataLayer.AppScript;
using DataDictionary.Resource.Enumerations;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Xml;
using System.Xml.Xsl;

namespace DataDictionary.BusinessLayer.AppScripting
{
    /// <inheritdoc/>
    public interface IDocumentValue : IDocumentItem,
        IDocumentIndex, ITemplateIndex, ISchemaDefinitionIndex, ITransformIndex,
        IScopeType, ITemporal
    { }

    /// <inheritdoc/>
    public class DocumentValue : DocumentItem, IDocumentValue, IPathValue, INamedScopeSourceValue
    {
        /// <summary>
        /// This performs Dependency Injection of the <see cref="TemplateValue"/> Directory.
        /// </summary>
        protected internal Func<ITemplateIndex, IDirectoryValue?> GetTemplateDirectory { protected get; set; } = (key) => null;

        IPathValue pathValue; // Backing field for IPathValue

        /// <inheritdoc/>
        PathItem IPathIndex.Path { get { return pathValue.Path; } }

        /// <inheritdoc/>
        DataIndex IDataValue.Index { get { return pathValue.Index; } }

        /// <inheritdoc/>
        String IDataValue.Title { get { return pathValue.Title; } }

        /// <inheritdoc/>
        public ScopeType Scope { get { return ScopeType.ScriptingDocument; } }

        // Used for a empty/blank directory value.
        readonly IDirectoryValue emptyDirectory = new DirectoryValue();

        #region Structured File, Dependency Injection
        FileValue InitStructuredFile()
        {
            FileValue newValue = new FileValue()
            {
                GetFileName = () => StructuredFileName ?? String.Empty,
                SetFileName = (value) => { StructuredFileName = value; OnPropertyChanged(nameof(StructuredName)); },
                FileFormats = StructuredFileFormats
            };

            newValue.PropertyChanged += NewValue_PropertyChanged;

            return newValue;

            void NewValue_PropertyChanged(Object? sender, PropertyChangedEventArgs e)
            {
                if (e.PropertyName is nameof(newValue.FileName))
                { OnPropertyChanged(nameof(StructuredFileContent)); }
            }
        }

        /// <inheritdoc/>
        public override Guid? SchemaId
        {
            get { return base.SchemaId; }
            set
            {
                base.SchemaId = value;
                OnPropertyChanged(nameof(StructuredDirectoryName));
            }
        }

        /// <summary>
        /// List of File Extension used by the Structured Files (Input).
        /// </summary>
        public static IEnumerable<FileFormatType> StructuredFileFormats { get; } = new List<FileFormatType>() { FileFormatType.XMLData };

        /// <summary>
        /// This performs Dependency Injection of the <see cref="SchemaDefinitionValue"/> Directory.
        /// </summary>
        protected internal Func<ISchemaDefinitionIndex, IDirectoryValue?> GetSchemaDirectory { protected get; set; } = (key) => null;

        /// <summary>
        /// Returns the Directory Value information for the Structured File.
        /// </summary>
        /// <param name="directory"></param>
        /// <returns></returns>
        public Boolean TryGetStructuredDirectory([NotNullWhen(true)] out IDirectoryValue? directory)
        {
            directory = null;

            if (GetSchemaDirectory(this) is IDirectoryValue schema)
            { directory = schema; }
            else if (GetTemplateDirectory(this) is IDirectoryValue template)
            { directory = template; }

            return directory is not null;
        }

        /// <summary>
        /// The name of the Directory for the Structured File.
        /// </summary>
        /// <remarks>Flattened structure for DataBinding.</remarks>
        public String StructuredDirectoryName
        {
            get
            {
                if (TryGetStructuredDirectory(out IDirectoryValue? directory))
                { return directory.InitialDirectory; }
                else { return String.Empty; }
            }
        }

        /// <summary>
        /// Reference to the File Value used by the StructuredFile.
        /// </summary>
        protected IFileValue StructuredFile;

        /// <summary>
        /// Returns the File Value information for the Structured File.
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public Boolean TryGetStructuredFile([NotNullWhen(true)] out IFileValue? file)
        {
            file = null;

            if (!String.IsNullOrWhiteSpace(StructuredFileName))
            { file = StructuredFile; }

            return file is not null;
        }

        /// <summary>
        /// The file content for the Structured File.
        /// </summary>
        /// <remarks>Flattened structure for DataBinding.</remarks>
        public String StructuredFileContent
        {
            get
            {
                if (TryGetStructuredFile(out IFileValue? file))
                { return file.FileContent; }
                else { return String.Empty; }
            }
            set
            {
                if (TryGetStructuredFile(out IFileValue? file))
                { file.FileContent = value; }
                OnPropertyChanged(nameof(StructuredFileContent));
            }
        }

        /// <summary>
        /// The Name of the Structured File (without directory information).
        /// </summary>
        /// <remarks>For DataGridView data binding</remarks>
        public String StructuredName
        {
            get
            {
                if (TryGetStructuredFile(out IFileValue? file))
                { return Path.GetFileName(file.FileName); }
                else { return String.Empty; }
            }
        }
        #endregion

        #region Transform File, Dependency Injection
        FileValue InitTransformFile()
        {   // The Transform may be part of the Document (TransformId is empty) or it is in the Transform data of the Template.
            // This code allows the switching between the two.
            String transformContent = String.Empty;

            FileValue newValue = new FileValue()
            {
                GetFileName = () =>
                {
                    if (GetTransformFile(this) is IFileValue value)
                    { return value.FileContent; }
                    else { return transformContent; }
                },
                SetFileName = (name) =>
                {
                    if (GetTransformFile(this) is not IFileValue value)
                    { TransformFileName = name; }
                },
                FileFormats = TransformFileFormats,
                GetContent = () =>
                {
                    if (GetTransformFile(this) is IFileValue value)
                    { return value.FileContent; }
                    else { return transformContent; }
                },
                SetContent = (content) =>
                {
                    if (GetTransformFile(this) is not IFileValue value)
                    { transformContent = content; }
                }
            };

            newValue.PropertyChanged += NewValue_PropertyChanged;

            return newValue;

            void NewValue_PropertyChanged(Object? sender, PropertyChangedEventArgs e)
            {
                if (e.PropertyName is nameof(newValue.FileContent))
                { OnPropertyChanged(nameof(TransformFileContent)); }
            }
        }

        /// <inheritdoc/>
        public override Guid? TransformId
        {
            get { return base.TransformId; }
            set
            {
                base.TransformId = value;
                OnPropertyChanged(nameof(TransformDirectoryName));
                OnPropertyChanged(nameof(TransformFileName));
                OnPropertyChanged(nameof(TransformFileContent));
                OnPropertyChanged(nameof(ScriptedDirectoryName));
            }
        }

        /// <summary>
        /// This performs Dependency Injection of the <see cref="TransformValue"/> Directory.
        /// </summary>
        protected internal Func<ITransformIndex, IDirectoryValue?> GetTransformDirectory { protected get; set; } = (key) => null;

        /// <summary>
        /// This performs Dependency Injection of the <see cref="TransformValue"/> File.
        /// </summary>
        protected internal Func<ITransformIndex, IFileValue?> GetTransformFile { protected get; set; } = (key) => null;

        /// <summary>
        /// List of File Extension used by the Transform Files (Process).
        /// </summary>
        public static IEnumerable<FileFormatType> TransformFileFormats { get; } = new List<FileFormatType>() { FileFormatType.XSLTransform };

        /// <summary>
        /// Returns the Directory Value information for the Transform File.
        /// </summary>
        /// <param name="directory"></param>
        /// <returns></returns>
        public Boolean TryGetTransformDirectory([NotNullWhen(true)] out IDirectoryValue? directory)
        {
            directory = null;

            if (GetTemplateDirectory(this) is IDirectoryValue template)
            { directory = template; }

            return directory is not null;
        }

        /// <summary>
        /// File Details for the Transform (Process) file.
        /// </summary>
        protected IFileValue TransformFile;

        /// <summary>
        /// The name of the Directory for the Transform File.
        /// </summary>
        /// <remarks>Flattened structure for DataBinding.</remarks>
        public String TransformDirectoryName
        {
            get
            {
                if (TryGetTransformDirectory(out IDirectoryValue? directory))
                { return directory.InitialDirectory; }
                else { return String.Empty; }
            }
        }

        /// <summary>
        /// Returns the File Value information for the Structured File.
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public Boolean TryGetTransformFile([NotNullWhen(true)] out IFileValue? file)
        {
            file = null;

            if (GetTransformFile(this) is IFileValue transform)
            { file = transform; }
            else { file = TransformFile; }

            return file is not null;
        }

        /// <inheritdoc/>
        public override String TransformFileName
        {
            get
            {
                if (TryGetTransformFile(out IFileValue? file))
                { return file.FileName; }
                else { return TransformFile.FileName; }
            }

            set
            {
                if (TryGetTransformFile(out IFileValue? file))
                {
                    base.TransformFileName = value;
                    TransformFile.FileContent = file.FileContent; // Copy the content to the local item.
                    TransformId = Guid.Empty; // Triggers OnPropertyChanged
                }
                else
                {
                    base.TransformFileName = value;
                    OnPropertyChanged(nameof(TransformFileName));
                }
            }
        }

        /// <summary>
        /// The file content for the Transform File.
        /// </summary>
        /// <remarks>Flattened structure for DataBinding.</remarks>
        public String TransformFileContent
        {
            get
            {
                if (TryGetTransformFile(out IFileValue? file))
                { return file.FileContent; }
                else { return TransformFile.FileContent; }
            }
            set
            {
                TransformFile.FileContent = value;
                TransformId = Guid.Empty; // Triggers OnPropertyChanged
            }
        }
        #endregion

        #region Scripted File, Dependency Injection
        FileValue InitScriptedFile()
        {
            FileValue newValue = new FileValue()
            {
                GetFileName = () => ScriptedFileName ?? String.Empty,
                SetFileName = (value) => ScriptedFileName = value,
                FileFormats = ScriptedFileFormats
            };

            newValue.PropertyChanged += NewValue_PropertyChanged;

            return newValue;

            void NewValue_PropertyChanged(Object? sender, PropertyChangedEventArgs e)
            {
                if (e.PropertyName is nameof(newValue.FileContent))
                { OnPropertyChanged(nameof(ScriptedFileContent)); }
            }
        }

        /// <summary>
        /// List of File Extension used by Scripted Files (Output).
        /// </summary>
        public static IEnumerable<FileFormatType> ScriptedFileFormats { get; } = Enum.GetValues<FileFormatType>().
                        Except(new List<FileFormatType>() { FileFormatType.Other, FileFormatType.XSLTransform });

        /// <summary>
        /// Returns the Directory Value information for the Scripted File.
        /// </summary>
        /// <param name="directory"></param>
        /// <returns></returns>
        public Boolean TryGetScriptedDirectory([NotNullWhen(true)] out IDirectoryValue? directory)
        {
            directory = null;

            if (GetTransformDirectory(this) is IDirectoryValue transform)
            { directory = transform; }
            else if (GetTemplateDirectory(this) is IDirectoryValue template)
            { directory = template; }

            return directory is not null;
        }

        /// <summary>
        /// The name of the Directory for the Structured File.
        /// </summary>
        /// <remarks>Flattened structure for DataBinding.</remarks>
        public String ScriptedDirectoryName
        {
            get
            {
                if (TryGetScriptedDirectory(out IDirectoryValue? directory))
                { return directory.InitialDirectory; }
                else { return String.Empty; }
            }
        }

        /// <summary>
        /// File Details for the Scripted (Output) file.
        /// </summary>
        protected IFileValue ScriptedFile;

        /// <summary>
        /// Returns the File Value information for the Scripted File.
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public Boolean TryGetScriptedFile([NotNullWhen(true)] out IFileValue? file)
        {
            file = ScriptedFile;
            return file is not null;
        }

        /// <summary>
        /// The file content for the Scripted File.
        /// </summary>
        /// <remarks>Flattened structure for DataBinding.</remarks>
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
        #endregion

        /// <inheritdoc/>
        public DocumentValue() : base()
        {
            pathValue = NewPathValue();
            StructuredFile = InitStructuredFile();
            TransformFile = InitTransformFile();
            ScriptedFile = InitScriptedFile();
        }

        /// <inheritdoc cref="DocumentItem.DocumentItem(ITemplateKey)"/>
        public DocumentValue(ITemplateIndex template) : base(template)
        {
            pathValue = NewPathValue();
            StructuredFile = InitStructuredFile();
            TransformFile = InitTransformFile();
            ScriptedFile = InitScriptedFile();
        }

        #region Init
        PathValue NewPathValue()
        {
            return new PathValue(this)
            {
                GetIndex = () => new DocumentIndex(this),
                GetPath = () => new PathItem(PathItem.Parse(ScriptedFileName).ToArray()),
                GetScope = () => Scope,
                GetTitle = () => DocumentTitle ?? Scope.GetEnumeration().Name,
                IsPathChanged = (e) => e.PropertyName is nameof(DocumentTitle),
                IsTitleChanged = (e) => e.PropertyName is nameof(DocumentTitle)
            };
        }
        #endregion

        /// <summary>
        /// Tries to perform an XML Transform. If successful, the Scripted file content is updated.
        /// </summary>
        /// <param name="exception"></param>
        /// <returns></returns>
        public Boolean TryTransform([NotNullWhen(false)] out Exception? exception)
        {
            exception = null;

            try
            {
                // Setup the XML Transform
                XslCompiledTransform xslt = new XslCompiledTransform();
                using (StringReader xsltReader = new StringReader(TransformFile.FileContent))
                using (XmlReader xmlReader = XmlReader.Create(xsltReader))
                { xslt.Load(xmlReader); }

                // Execute the XML Transform
                using (StringReader xmlInputReader = new StringReader(StructuredFile.FileContent))
                using (XmlReader xmlReader = XmlReader.Create(xmlInputReader))
                using (StringWriter stringWriter = new StringWriter())
                {
                    xslt.Transform(xmlReader, null, stringWriter);
                    ScriptedFile.FileContent = stringWriter.ToString();
                }
            }
            catch (Exception ex)
            {
                ex.Data.Add(nameof(StructuredFileName), StructuredFileName);
                ex.Data.Add(nameof(TransformFileName), TransformFileName);
                ex.Data.Add(nameof(ScriptedFileName), ScriptedFileName);
                exception = ex;
            }

            return exception is null;
        }

        #region Dependency Injection
        // This is being used to support WinForms Binding.
        // The same thing could be done using a more complex Formatting solution within the Form.
        // This makes it easer to follow and deals with the problem that multiple object needs to be evaluated to get these values.

        #endregion

    }
}
