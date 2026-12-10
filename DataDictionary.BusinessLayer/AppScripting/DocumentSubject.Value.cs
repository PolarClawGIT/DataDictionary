using DataDictionary.BusinessLayer.ToolSet;
using DataDictionary.DataLayer.AppScript;
using DataDictionary.Resource.Enumerations;

namespace DataDictionary.BusinessLayer.AppScripting
{
    /// <inheritdoc/>
    public interface IDocumentSubjectValue : IDocumentSubjectItem,
        IDocumentIndex, IDocumentSubjectIndex,
        IScopeType
    {
        /// <summary>
        /// Is the Subject in the Model
        /// </summary>
        Boolean InModel { get; }
    }

    /// <inheritdoc/>
    public class DocumentSubjectValue : DocumentSubjectItem, IDocumentSubjectValue
    {
        /// <inheritdoc/>
        public ScopeType Scope { get { return ScopeType.ScriptingSubject; } }

        /// <summary>
        /// Include the Subject (Object) in the schema build process.
        /// </summary>
        /// <remarks>Currently not supported in the DB layer.</remarks>
        public Boolean BuildSubject { get; set { field = value; OnPropertyChanged(nameof(BuildSubject)); } } = true;

        /// <inheritdoc/>
        public override ScopeType SubjectScope
        {
            get { return base.SubjectScope; }
            set
            {
                base.SubjectScope = value;
                OnPropertyChanged(nameof(InModel));
            }
        }

        /// <inheritdoc cref="DocumentSubjectItem.SubjectPath"/>
        public new PathItem SubjectPath
        {
            get
            {
                // Changing the property in the base class is not always caught by the OnPropertyChanged.
                // Extra code is needed to check if the data has changed and update the backing field.  
                if (!field.MemberFullPath.Equals(base.SubjectPath))
                { field = new PathItem(PathItem.Parse(base.SubjectPath).ToArray()); }

                return field;
            }
            set
            {
                base.SubjectPath = value.MemberFullPath;
                field.Set(value);
                OnPropertyChanged(nameof(base.SubjectPath));
                OnPropertyChanged(nameof(InModel));
            }
        } = new PathItem();

        /// <summary>
        /// Dependency Injection of the function to test if a Subject is in the Model.
        /// </summary>
        protected internal Func<IDocumentSubjectIndex, Boolean> GetInModel { protected get; set; } = (subject) => false;

        /// <inheritdoc/>
        public Boolean InModel { get { return GetInModel(this); } }

        /// <inheritdoc/>
        public DocumentSubjectValue() : base()
        { }

        /// <inheritdoc cref="DocumentSubjectItem(IDocumentItem)"/>
        public DocumentSubjectValue(IDocumentValue document) : base(document)
        { }

        /// <summary>
        /// Constructor for a new Document Subject by Document and Path.
        /// </summary>
        /// <param name="document"></param>
        /// <param name="path"></param>
        public DocumentSubjectValue(IDocumentValue document, IPathIndex path) : base(document)
        {
            SubjectScope = path.Scope;
            SubjectPath = path.Path;
        }
    }
}
