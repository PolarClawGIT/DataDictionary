using DataDictionary.DataLayer.AppScript;
using DataDictionary.Resource;

namespace DataDictionary.BusinessLayer.AppScripting
{
    /// <inheritdoc/>
    public interface IDocumentSubjectIndex : IDocumentSubjectKey
    { }

    /// <inheritdoc/>
    public class DocumentSubjectIndex : DocumentSubjectKey, IDocumentSubjectIndex,
        IKeyEquality<DocumentSubjectIndex>,
        IKeyEquality<IDocumentSubjectIndex>
    {
        /// <inheritdoc cref="DocumentSubjectKey(IDocumentSubjectKey)"/>
        public DocumentSubjectIndex(IDocumentSubjectIndex source) : base(source) { }

        /// <inheritdoc/>
        public Boolean Equals(IDocumentSubjectIndex? other)
        { return other is IDocumentSubjectKey value && Equals(new DocumentSubjectKey(value)); }

        /// <inheritdoc/>
        public Boolean Equals(DocumentSubjectIndex? other)
        { return other is IDocumentSubjectKey value && Equals(new DocumentSubjectKey(value)); }
    }
}
