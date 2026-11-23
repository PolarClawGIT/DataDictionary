using DataDictionary.DataLayer.AppScript;

namespace DataDictionary.DataLayer.Obsolete
{
    /// <summary>
    /// Interface for the Scripting TemplateObject
    /// </summary>
    [Obsolete("Merged to Schema Document")]
    public interface ITemplateObjectItem : ITemplateKey, IDocumentSubjectKey
    {
        /// <summary>
        /// Do not include the matching Object in the results.
        /// NOT filter.
        /// </summary>
        Boolean IsExcluded { get; }

        /// <summary>
        /// Keep Orphaned is an object that is not in the CURRENT model.
        /// This allows a Template to be used in multiple models that are not exactly alike.
        /// </summary>
        Boolean KeepOrphaned { get; }
    }
}
