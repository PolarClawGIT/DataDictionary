using DataDictionary.DataLayer.AppScript;
using DataDictionary.Resource;

namespace DataDictionary.BusinessLayer.AppScripting
{
    /// <inheritdoc/>
    [Obsolete("Remove", true)]
    public interface ISchemaDocumentIndex : ISchemaDocumentKeyName
    { }

    /// <inheritdoc/>
    [Obsolete("Remove", true)]
    public class SchemaDocumentIndex : SchemaDocumentKeyName, ISchemaDocumentIndex,
        IKeyEquality<ISchemaDocumentIndex>, IKeyEquality<SchemaDocumentIndex>
    {
        /// <inheritdoc cref="SchemaDocumentKeyName"/>
        public SchemaDocumentIndex() : base() { }

        /// <inheritdoc cref="SchemaDocumentKeyName"/>
        public SchemaDocumentIndex(ISchemaDocumentIndex source) : base(source) { }

        /// <inheritdoc/>
        public Boolean Equals(ISchemaDocumentIndex? other)
        { return other is IDocumentKey key && Equals(new DocumentKey(key)); }

        /// <inheritdoc/>
        public Boolean Equals(SchemaDocumentIndex? other)
        { return other is IDocumentKey key && Equals(new DocumentKey(key)); }
    }
}
