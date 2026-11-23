using DataDictionary.BusinessLayer.ToolSet;
using DataDictionary.DataLayer.AppScript;
using DataDictionary.Resource.Enumerations;

namespace DataDictionary.BusinessLayer.AppScripting
{
    /// <inheritdoc/>
    public interface IDocumentSubjectValue : IDocumentSubjectItem,
        IDocumentIndex, IDocumentSubjectIndex,
        IScopeType
    { }

    /// <inheritdoc/>
    public class DocumentSubjectValue : DocumentObjectItem, IDocumentSubjectValue
    {
        /// <inheritdoc/>
        public ScopeType Scope { get { return ScopeType.ScriptingObject; } }

        /// <inheritdoc cref="DocumentObjectItem.SubjectPath"/>
        public new PathItem SubjectPath
        {
            get
            {
                // Changing the property in the base class is not always caught by the OnPropertyChanged.
                // Extra code is needed to check if the data has changed and update the backing field.  
                if (!subjectPathValue.MemberFullPath.Equals(base.SubjectPath))
                { subjectPathValue = new PathItem(PathItem.Parse(base.SubjectPath).ToArray()); }

                return subjectPathValue;
            }
            set
            {
                base.SubjectPath = value.MemberFullPath;
                subjectPathValue.Set(value);
                OnPropertyChanged(nameof(base.SubjectPath));
            }
        }
        PathItem subjectPathValue = new PathItem();

        /// <inheritdoc/>
        public DocumentSubjectValue() : base()
        { }

        /// <inheritdoc cref="DocumentObjectItem.DocumentObjectItem(IDocumentItem)"/>
        public DocumentSubjectValue(IDocumentValue document) : base(document)
        { }
    }
}
