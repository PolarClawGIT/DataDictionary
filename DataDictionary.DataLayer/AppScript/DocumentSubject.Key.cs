using DataDictionary.Resource;
using DataDictionary.Resource.Enumerations;

namespace DataDictionary.DataLayer.AppScript
{
    /// <summary>
    /// Interface for the Scripting Document Subject Name Key
    /// </summary>
    public interface IDocumentSubjectKey: IKey
    {
        /// <summary>
        ///  Scope of the Subject (Model Object) being referenced.
        /// </summary>
        ScopeType SubjectScope { get; }

        /// <summary>
        /// The Name/Path of the Subject (Model Object) being referenced.
        /// </summary>
        String? SubjectPath { get; }
    }

    /// <summary>
    /// Implementation for the Scripting Document Subject Name Key
    /// </summary>
    public class DocumentSubjectKey : IDocumentSubjectKey,
            IKeyComparable<IDocumentSubjectKey>, IKeyComparable<DocumentSubjectKey>
    {
        /// <inheritdoc/>
        public ScopeType SubjectScope { get; init; } = ScopeType.Null;

        /// <inheritdoc/>
        public String SubjectPath { get; init; } = string.Empty;

        /// <inheritdoc/>
        public virtual Boolean HasValue { get { return SubjectScope is ScopeType.Null || !String.IsNullOrEmpty(SubjectPath); } }

        /// <summary>
        /// Constructor for Scripting TemplateObject Name Key
        /// </summary>
        protected DocumentSubjectKey() : base() { }

        /// <summary>
        /// Constructor for Scripting TemplateObject Name Key
        /// </summary>
        public DocumentSubjectKey(IDocumentSubjectKey source) : this()
        {
            SubjectScope = source.SubjectScope;
            SubjectPath = source.SubjectPath??String.Empty;
        }

        #region IEquatable, IComparable
        /// <inheritdoc/>
        public Boolean Equals(DocumentSubjectKey? other)
        {
            return
                other is DocumentSubjectKey &&
                !String.IsNullOrEmpty(SubjectPath) &&
                !String.IsNullOrEmpty(other.SubjectPath) &&
                SubjectScope.Equals(other.SubjectScope) &&
                SubjectPath.Equals(other.SubjectPath, KeyExtension.CompareString);
        }

        /// <inheritdoc/>
        public Boolean Equals(IDocumentSubjectKey? other)
        { return other is IDocumentSubjectKey value && Equals(new DocumentSubjectKey(value)); }

        /// <inheritdoc/>
        public override Boolean Equals(object? obj)
        { return obj is IDocumentSubjectKey value && Equals(new DocumentSubjectKey(value)); }

        /// <inheritdoc/>
        public Int32 CompareTo(DocumentSubjectKey? other)
        {
            if (other is null) { return 1; }
            else { return String.Compare(SubjectPath, other.SubjectPath, true); }
        }

        /// <inheritdoc/>
        public Int32 CompareTo(IDocumentSubjectKey? other)
        { if (other is IDocumentSubjectKey value) { return CompareTo(new DocumentSubjectKey(value)); } else { return 1; } }

        /// <inheritdoc/>
        public Int32 CompareTo(object? obj)
        { if (obj is IDocumentSubjectKey value) { return CompareTo(new DocumentSubjectKey(value)); } else { return 1; } }

        /// <inheritdoc/>
        public static Boolean operator ==(DocumentSubjectKey left, DocumentSubjectKey right)
        { return left.Equals(right); }

        /// <inheritdoc/>
        public static Boolean operator !=(DocumentSubjectKey left, DocumentSubjectKey right)
        { return !left.Equals(right); }

        /// <inheritdoc/>
        public static Boolean operator <(DocumentSubjectKey left, DocumentSubjectKey right)
        { return ReferenceEquals(left, null) ? !ReferenceEquals(right, null) : left.CompareTo(right) < 0; }

        /// <inheritdoc/>
        public static bool operator <=(DocumentSubjectKey left, DocumentSubjectKey right)
        { return ReferenceEquals(left, null) || left.CompareTo(right) <= 0; }

        /// <inheritdoc/>
        public static Boolean operator >(DocumentSubjectKey left, DocumentSubjectKey right)
        { return !ReferenceEquals(left, null) && left.CompareTo(right) > 0; }

        /// <inheritdoc/>
        public static Boolean operator >=(DocumentSubjectKey left, DocumentSubjectKey right)
        { return ReferenceEquals(left, null) ? ReferenceEquals(right, null) : left.CompareTo(right) >= 0; }

        /// <inheritdoc/>
        public override Int32 GetHashCode()
        { return HashCode.Combine(base.GetHashCode(), SubjectPath.GetHashCode(KeyExtension.CompareString)); }
        #endregion

        /// <inheritdoc/>
        public override String ToString()
        { return SubjectPath; }
    }
}
