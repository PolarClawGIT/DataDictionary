using DataDictionary.BusinessLayer.AppScripting;
using DataDictionary.BusinessLayer.ToolSet;
using System.Diagnostics.CodeAnalysis;
using Toolbox.BindingTable;
using Toolbox.Threading;

namespace DataDictionary.Main.Forms.Scripting
{
    partial class Transform
    {
        partial class FormBinding : PresenterData<TransformIndex>
        {
            public Func<ITemplateData> GetData { get; set; } = () => BusinessData.Templates;

            public DataBinding<TemplateValue> TemplateData { get; }
            public DataBinding<TransformValue> TransformData { get; }
            public DataBinding<DocumentValue> DocumentData { get; }

            //public required Action<IEnumerable<WorkItem>, Action<RunWorkerCompletedEventArgs>?> DoWork { get; init; }

            public FormBinding(
                BindingSource templateBinding,
                BindingSource transformBinding,
                BindingSource documentBinding) : base()
            {
                TemplateData = new DataBinding<TemplateValue>(templateBinding, GetData);
                TransformData = new DataBinding<TransformValue>(transformBinding, () => GetData().Transforms);
                DocumentData = new DataBinding<DocumentValue>(documentBinding, () => GetData().Documents);
                GetLocked = TemplateData.GetLocked;
                GetAuthorization = () => TemplateData.GetAuthorization(BusinessData.Authorization);
            }

            public override void LoadValue(TransformIndex key)
            {
                TransformData.LoadBinding(w => key.Equals(w));
                DocumentData.LoadBinding(w => key.Equals(w));

                if (TransformData.TryGetSingle(out TransformValue? transformValue))
                { TemplateData.LoadBinding(w => new TemplateIndex(transformValue).Equals(w)); }
                else
                {   // Should never occur.
                    Exception ex = new InvalidOperationException("Zero or many by key exists");
                    ex.Data.Add(nameof(key), key);
                    ex.Data.Add(nameof(TransformData.Count), TransformData.Count);
                    throw ex;
                }
            }

            public IReadOnlyList<WorkItem> OpenFiles()
            {
                List<WorkItem> work = new List<WorkItem>();

                if (TemplateData.TryGetCurrent(out TemplateValue? template)
                    && TransformData.TryGetCurrent(out TransformValue? transform)
                    && String.IsNullOrWhiteSpace(transform.FileContent))
                {
                    FileInfo fileInfo = new FileInfo(Path.Combine(template.InitialDirectory, transform.TransformFileName ?? String.Empty));
                    if (fileInfo.Exists)
                    { work.AddRange(transform.Open(fileInfo)); }
                }

                return work;
            }

            public Boolean TryCreate(ITemplateIndex templateIndex, ref TransformIndex transform, [NotNullWhen(false)] out Exception? exception)
            {
                if (GetData().TryCreate(templateIndex, out TransformValue? value, out exception))
                { transform = new TransformIndex(value); }

                return exception is null;
            }

            public Boolean TryGetFile([NotNullWhen(true)] out IDirectoryValue? directory, [NotNullWhen(true)] out IFileValue? file)
            {
                directory = null;
                file = null;

                if(TemplateData.TryGetCurrent(out TemplateValue? template))
                { directory = template; }

                if (TransformData.TryGetCurrent(out TransformValue? transform))
                { file = transform; }

                return directory is not null && file is not null;
            }
        }
    }
}
