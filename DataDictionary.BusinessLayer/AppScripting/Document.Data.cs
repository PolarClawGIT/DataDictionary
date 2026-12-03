using DataDictionary.BusinessLayer.AppModel;
using DataDictionary.BusinessLayer.DbWorkItem;
using DataDictionary.BusinessLayer.ToolSet;
using DataDictionary.DataLayer.AppModel;
using DataDictionary.DataLayer.AppScript;
using Toolbox.Threading;

namespace DataDictionary.BusinessLayer.AppScripting
{
    /// <summary>
    /// Interface component for the Scripting Document
    /// </summary>
    public interface IDocumentData :
        IBindingData<DocumentValue>,
        IGetTemporal<IModelIndex>, IGetTemporal<ITemplateIndex>,
        ILoadData, ILoadData<IModelIndex>, ISaveData<IModelIndex>,
        ILoadData<ITemplateIndex>, ISaveData<ITemplateIndex>,
        IDeleteData, IRemoveData<IDocumentIndex>
    { }

    class DocumentData : DocumentCollection<DocumentValue>, IDocumentData
    {
        /// <inheritdoc/>
        public IReadOnlyList<WorkItem> Load(IDatabaseWork factory)
        {
            List<WorkItem> work = new List<WorkItem>();
            work.Add(factory.CreateLoad(this));
            return work;
        }

        /// <inheritdoc/>
        public IReadOnlyList<WorkItem> Load(IDatabaseWork factory, IModelIndex dataKey)
        {
            List<WorkItem> work = new List<WorkItem>();
            work.Add(factory.CreateLoad(this, (IModelKey)dataKey));
            return work;
        }

        /// <inheritdoc/>
        public IReadOnlyList<WorkItem> Load(IDatabaseWork factory, IModelIndex dataKey, ITemporalIndex asOfUtcDate)
        {
            List<WorkItem> work = new List<WorkItem>();
            work.Add(factory.CreateLoad(this, (IModelKey)dataKey, asOfUtcDate));
            return work;
        }

        /// <inheritdoc/>
        public IReadOnlyList<WorkItem> Load(IDatabaseWork factory, ITemplateIndex dataKey)
        {
            List<WorkItem> work = new List<WorkItem>();
            work.Add(factory.CreateLoad(this, (ITemplateKey)dataKey));
            return work;
        }

        /// <inheritdoc/>
        public IReadOnlyList<WorkItem> Load(IDatabaseWork factory, ITemplateIndex dataKey, ITemporalIndex asOfUtcDate)
        {
            List<WorkItem> work = new List<WorkItem>();
            work.Add(factory.CreateLoad(this, (ITemplateKey)dataKey, asOfUtcDate));
            return work;
        }

        /// <inheritdoc/>
        public IReadOnlyList<WorkItem> Save(IDatabaseWork factory, ITemplateIndex dataKey)
        {
            List<WorkItem> work = new List<WorkItem>();
            work.Add(factory.CreateSave(this, (ITemplateKey)dataKey));
            return work;
        }

        /// <inheritdoc/>
        public IReadOnlyList<WorkItem> Save(IDatabaseWork factory, IModelIndex dataKey)
        {
            List<WorkItem> work = new List<WorkItem>();
            work.Add(factory.CreateSave(this, (IModelKey)dataKey));
            return work;
        }

        /// <inheritdoc/>
        public IReadOnlyList<WorkItem> Delete(ITemplateIndex dataKey)
        {
            List<WorkItem> work = new List<WorkItem>();
            work.Add(new WorkItem() { WorkName = "Remove Scripting Document", DoWork = () => { Remove(dataKey); } });
            return work;
        }

        /// <inheritdoc/>
        public IReadOnlyList<WorkItem> Delete()
        {
            List<WorkItem> work = new List<WorkItem>();
            work.Add(new WorkItem() { WorkName = "Remove Scripting Document", DoWork = () => { Clear(); } });
            return work;
        }

        /// <inheritdoc/>
        public IReadOnlyList<WorkItem> Delete(IModelIndex dataKey)
        { return Delete(); }

        /// <inheritdoc/>
        public void Remove(ITemplateIndex dataKey)
        { base.Remove(dataKey); }

        public void Remove(IDocumentIndex dataKey)
        { base.Remove(dataKey); }

        /// <inheritdoc/>
        public void Remove(IModelIndex dataKey)
        { Clear(); }

        /// <inheritdoc/>
        public ITemporalData GetTemporal(IModelIndex model)
        {
            return new TemporalData<TemplateData, TemplateValue>()
            { CreateLoad = (factory, data) => factory.CreateHistory(data, (IModelKey)model) };
        }

        /// <inheritdoc/>
        public ITemporalData GetTemporal(ITemplateIndex template)
        {
            return new TemporalData<TemplateData, TemplateValue>()
            { CreateLoad = (factory, data) => factory.CreateHistory(data, (ITemplateKey)template) };
        }

        #region Dependency Injection
        /// <summary>
        /// This performs Dependency Injection of the <see cref="TemplateValue"/> Directory.
        /// </summary>
        protected internal Func<ITemplateIndex, IDirectoryValue?> GetTemplateDirectory { protected get; init; } = (key) => null;

        /// <summary>
        /// This performs Dependency Injection of the <see cref="SchemaDefinitionValue"/> Directory.
        /// </summary>
        protected internal Func<ISchemaDefinitionIndex, IDirectoryValue?> GetSchemaDirectory { protected get; init; } = (key) => null;

        /// <summary>
        /// This performs Dependency Injection of the <see cref="TransformValue"/> Directory.
        /// </summary>
        protected internal Func<ITransformIndex, IDirectoryValue?> GetTransformDirectory { protected get; init; } = (key) => null;

        /// <summary>
        /// This performs Dependency Injection of the <see cref="TransformValue"/> File.
        /// </summary>
        protected internal Func<ITransformIndex, IFileValue?> GetTransformFile { protected get; set; } = (key) => null;

        /// <inheritdoc/>
        protected override void InsertItem(Int32 index, DocumentValue item)
        {
            // Add the Dependency Injection.
            item.GetSchemaDirectory = GetSchemaDirectory;
            item.GetTransformDirectory = GetTransformDirectory;
            item.GetTemplateDirectory = GetTemplateDirectory;
            item.GetTransformFile = GetTransformFile;

            base.InsertItem(index, item);
        }
        #endregion
    }
}
