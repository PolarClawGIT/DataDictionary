using DataDictionary.BusinessLayer.AppScripting;
using DataDictionary.BusinessLayer.ToolSet;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;
using Toolbox.BindingTable;
using Toolbox.Threading;

namespace DataDictionary.Main.Forms.Scripting
{
    partial class Document
    {
        // Allows the DataBinding.TryGetCurrent function to be passed in.
        delegate Boolean TryGetCurrent<TOut>([NotNullWhen(true)] out TOut? outputValue);

        class FormBinding : PresenterData<DocumentIndex>
        {
            public Func<ITemplateData> GetData { get; set; } = () => BusinessData.Templates;
            public DataBinding<TemplateValue> TemplateData { get; }
            public DataBinding<SchemaDefinitionValue> SchemaData { get; }
            public DataBinding<TransformValue> TransformData { get; }
            public DataBinding<DocumentValue> DocumentData { get; }
            public DataBinding<DocumentSubjectValue> SubjectData { get; }

            public FormBinding(
                BindingSource templateBinding,
                BindingSource schemaBinding,
                BindingSource transformBinding,
                BindingSource documentBinding,
                BindingSource subjectBinding) : base()
            {
                TemplateData = new DataBinding<TemplateValue>(templateBinding, GetData);
                SchemaData = new DataBinding<SchemaDefinitionValue>(schemaBinding, () => GetData().Schemata);
                TransformData = new DataBinding<TransformValue>(transformBinding, () => GetData().Transforms);
                DocumentData = new DataBinding<DocumentValue>(documentBinding, () => GetData().Documents);
                SubjectData = new DataBinding<DocumentSubjectValue>(subjectBinding, () => GetData().DocumentSubjects);

                GetLocked = TemplateData.GetLocked;
                GetAuthorization = () => TemplateData.GetAuthorization(BusinessData.Authorization);
            }

            public override void LoadValue(DocumentIndex key)
            {
                DocumentData.LoadBinding(w => key.Equals(w));
                SubjectData.LoadBinding(w => key.Equals(w));

                if (DocumentData.TryGetSingle(out DocumentValue? document))
                {
                    TemplateIndex templateKey = new TemplateIndex(document);

                    TemplateData.LoadBinding(w => templateKey.Equals(w));
                    SchemaData.LoadBinding(w => templateKey.Equals(w));
                    TransformData.LoadBinding(w => templateKey.Equals(w));
                }
            }

            public Boolean TryCreate(
                TemplateIndex template,
                ref DocumentIndex document,
                [NotNullWhen(false)] out Exception? exception)
            {
                if (GetData().TryCreate(template, out DocumentValue? value, out exception))
                { document = new DocumentIndex(value); }

                return exception is null;
            }

            public void BuildFileContent()
            {
                if (DocumentData.TryGetCurrent(out DocumentValue? value)
                    && SchemaData.TryGetCurrent(out SchemaDefinitionValue? schema))
                {
                    XDocument document = new XDocument(new XDeclaration("1.0", "utf-8", null));
                    XElement root = new XElement("Root");
                    var subjectValues = SubjectData.Where(w => w.BuildSubject).ToList();

                    XmlBuilderData nodeValues = new XmlBuilderData();
                    nodeValues.Load(new SchemaDefinitionIndex(schema), GetData().SchemataNodes);

                    foreach (DocumentSubjectValue item in subjectValues)
                    {
                        var builder = BusinessData.Model.GetBuilder(item);

                        if (builder is not null)
                        {
                            if (subjectValues.Count == 1)
                            { root = builder(nodeValues); }
                            else { root.Add(builder(nodeValues)); }
                        }
                    }

                    document.Add(root);
                    value.StructuredFileContent = document.Format();
                }
            }


            public IReadOnlyList<WorkItem> OpenFiles()
            {
                List<WorkItem> work = new List<WorkItem>();

                if (DocumentData.TryGetCurrent(out DocumentValue? document))
                {
                    work.AddRange(document.OpenStructured());
                    work.AddRange(document.OpenTransform());
                    work.AddRange(document.OpenScripted());
                }

                return work;
            }

            // TODO: Add other functions that are dependent on if a value is selected.
            // DO NOT trust TryGetCurrent to return a correct value when nothing is selected.
            // Must check the current document value has a Key before executing function.
        }
    }
}
