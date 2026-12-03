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

        /// <summary>
        /// This performs Dependency Injection of the <see cref="SchemaDefinitionValue"/> Directory.
        /// </summary>
        protected internal Func<ISchemaDefinitionIndex, IDirectoryValue?> GetSchemaDirectory { protected get; set; } = (key) => null;

        /// <summary>
        /// This performs Dependency Injection of the <see cref="TransformValue"/> Directory.
        /// </summary>
        protected internal Func<ITransformIndex, IDirectoryValue?> GetTransformDirectory { protected get; set; } = (key) => null;

        /// <summary>
        /// This performs Dependency Injection of the <see cref="TransformValue"/> File.
        /// </summary>
        protected internal Func<ITransformIndex, IFileValue?> GetTransformFile { protected get; set; } = (key) => null;

        IPathValue pathValue; // Backing field for IPathValue

        /// <inheritdoc/>
        PathItem IPathIndex.Path { get { return pathValue.Path; } }

        /// <inheritdoc/>
        DataIndex IDataValue.Index { get { return pathValue.Index; } }

        /// <inheritdoc/>
        String IDataValue.Title { get { return pathValue.Title; } }

        /// <inheritdoc/>
        public ScopeType Scope { get { return ScopeType.ScriptingDocument; } }

        /// <summary>
        /// File Details for the Structured data (Input) file.
        /// </summary>
        public IFileValue StructuredFile { get; }

        /// <summary>
        /// File Details for the Transform (Process) file.
        /// </summary>
        public IFileValue TransformFile { get; }

        /// <summary>
        /// File Details for the Scripted (Output) file.
        /// </summary>
        public IFileValue ScriptedFile { get; }

        /// <summary>
        /// List of File Extension used by the Structured Files (Input).
        /// </summary>
        public static IEnumerable<FileFormatType> StructuredFileFormats { get; } = new List<FileFormatType>() { FileFormatType.XMLData };

        /// <summary>
        /// List of File Extension used by the Transform Files (Process).
        /// </summary>
        public static IEnumerable<FileFormatType> TransformFileFormats { get; } = new List<FileFormatType>() { FileFormatType.XSLTransform };

        /// <summary>
        /// List of File Extension used by Scripted Files (Output).
        /// </summary>
        public static IEnumerable<FileFormatType> ScriptedFileFormats { get; } = Enum.GetValues<FileFormatType>().
                        Except(new List<FileFormatType>() { FileFormatType.Other, FileFormatType.XSLTransform });

        /// <inheritdoc/>
        public DocumentValue() : base()
        {
            pathValue = NewPathValue();
            StructuredFile = NewStructuredFile();
            TransformFile = NewTransformFile();
            ScriptedFile = NewScriptedFile();
        }

        /// <inheritdoc cref="DocumentItem.DocumentItem(ITemplateKey)"/>
        public DocumentValue(ITemplateIndex template) : base(template)
        {
            pathValue = NewPathValue();
            StructuredFile = NewStructuredFile();
            TransformFile = NewTransformFile();
            ScriptedFile = NewScriptedFile();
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

        FileValue NewStructuredFile()
        {
            return new FileValue()
            {
                GetFileName = () => StructuredFileName ?? String.Empty,
                SetFileName = (value) => StructuredFileName = value,
                FileFormats = StructuredFileFormats
            };
        }

        FileValue NewTransformFile()
        {   // The Transform may be part of the Document (TransformId is empty) or it is in the Transform data of the Template.
            // This code allows the switching between the two.
            String transformContent = String.Empty;

            return new FileValue()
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
        }

        FileValue NewScriptedFile()
        {
            return new FileValue()
            {
                GetFileName = () => ScriptedFileName ?? String.Empty,
                SetFileName = (value) => ScriptedFileName = value,
                FileFormats = ScriptedFileFormats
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

        readonly IDirectoryValue emptyDirectory = new DirectoryValue();

        /// <summary>
        /// The name of the Initial Directory of the Structured File
        /// </summary>
        /// <remarks><see cref="INotifyPropertyChanged"/> not supported.</remarks>
        public IDirectoryValue StructuredDirectory
        {
            get
            {
                if (GetSchemaDirectory(this) is IDirectoryValue schema)
                { return schema; }
                else if (GetTemplateDirectory(this) is IDirectoryValue template)
                { return template; }
                else { return emptyDirectory; }
            }
        }

        /// <summary>
        /// The Name of the Structured File (without directory information).
        /// </summary>
        /// <remarks><see cref="INotifyPropertyChanged"/> not supported.</remarks>
        public String StructuredName
        {   // Used by DataGridView because it does not support PropertyNames of child classes.
            get
            {
                if (!String.IsNullOrEmpty(StructuredFileName))
                { return Path.GetFileName(StructuredFileName); }
                else { return String.Empty; }
            }
        }

        /// <summary>
        /// The name of the Initial Directory of the Transform File
        /// </summary>
        /// <remarks><see cref="INotifyPropertyChanged"/> not supported.</remarks>
        public IDirectoryValue TransformDirectory
        {
            get
            {
                if (GetTemplateDirectory(this) is IDirectoryValue template)
                { return template; }
                else { return emptyDirectory; }
            }
        }

        /// <summary>
        /// The name of the Initial Directory of the Scripted File
        /// </summary>
        /// <remarks><see cref="INotifyPropertyChanged"/> not supported.</remarks>
        public IDirectoryValue ScriptedDirectory
        {
            get
            {
                if (GetTransformDirectory(this) is IDirectoryValue transform)
                { return transform; }
                else if (GetTemplateDirectory(this) is IDirectoryValue template)
                { return template; }
                else { return emptyDirectory; }
            }
        }
        #endregion

    }
}
