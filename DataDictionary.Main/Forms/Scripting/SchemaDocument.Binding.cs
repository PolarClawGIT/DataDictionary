using DataDictionary.BusinessLayer.AppScripting;
using DataDictionary.BusinessLayer.ToolSet;
using System.Diagnostics.CodeAnalysis;
using Toolbox.BindingTable;

namespace DataDictionary.Main.Forms.Scripting
{
    partial class SchemaDocument
    {
        [Obsolete("Remove", true)]
        class FormBinding : PresenterData<DocumentIndex>
        {
            public Func<ITemplateData> GetData { get; set; } = () => BusinessData.Templates;
            public DataBinding<TemplateValue> TemplateData { get; }
            public DataBinding<SchemaDefinitionValue> SchemaData { get; }
            
            public DataBinding<SchemaDocumentValue> DocumentData { get; }

            public FormBinding(
                BindingSource templateBinding,
                BindingSource schemaBinding,
                BindingSource documentBinding) : base()
            {

                TemplateData = new DataBinding<TemplateValue>(templateBinding, GetData);
                SchemaData = new DataBinding<SchemaDefinitionValue>(schemaBinding, () => GetData().Schemata);
                DocumentData = new DataBinding<SchemaDocumentValue>(documentBinding, () => GetData().SchemaDocuments);

                GetLocked = TemplateData.GetLocked;
                GetAuthorization = () => TemplateData.GetAuthorization(BusinessData.Authorization);
            }

            public override void LoadValue(DocumentIndex key)
            {
                TemplateIndex templateKey = new TemplateIndex();
                SchemaDefinitionIndex schemaKey = new SchemaDefinitionIndex();

                DocumentData.LoadBinding(w => key.Equals(w));

                if (DocumentData.TryGetSingle(out SchemaDocumentValue? documentValue))
                {
                    templateKey = new TemplateIndex(documentValue);
                    schemaKey = new SchemaDefinitionIndex(documentValue);
                }

                TemplateData.LoadBinding(w => templateKey.Equals(w));
                SchemaData.LoadBinding(w => schemaKey.Equals(w));
            }

            public Boolean TryCreate(ISchemaDefinitionIndex schema, ref DocumentIndex document, [NotNullWhen(false)] out Exception? exception)
            {
                if (GetData().TryCreate(schema, out SchemaDocumentValue? value, out exception))
                { document = new DocumentIndex(value); }

                return exception is null;
            }

            /// <summary>
            /// Creates a SchemaDefinitionValue then loads it.
            /// </summary>
            /// <param name="schema"></param>
            /// <param name="key"></param>
            /// <exception cref="NotImplementedException"></exception>
            public void LoadValue(SchemaDefinitionIndex schema, out DocumentIndex key)
            {
                SchemaData.LoadBinding(w => schema.Equals(w));

                if (SchemaData.TryGetSingle(out SchemaDefinitionValue? definition))
                {
                    TemplateIndex templateIndex = new TemplateIndex(definition);
                    SchemaDefinitionIndex schemaIndex = new SchemaDefinitionIndex(definition);
                    SchemaDocumentValue document = new SchemaDocumentValue(templateIndex, schemaIndex);
                    document.DataFileName = Path.ChangeExtension(document.DataFileName, definition.FileExtension);
                    DocumentIndex documentIndex = new DocumentIndex(document);

                    GetData().SchemaDocuments.Add(document);
                    TemplateData.LoadBinding(w => templateIndex.Equals(w));
                    DocumentData.LoadBinding(w => documentIndex.Equals(w));

                    key = documentIndex;
                }
                else
                {
                    Exception ex = new ArgumentException("Could not locate value or duplicate exists");
                    ex.Data.Add(nameof(SchemaDefinitionValue), schema);
                    throw ex;
                }
            }

            public Boolean TryGetFile([NotNullWhen(true)] out IDirectoryValue? directory, [NotNullWhen(true)] out IFileValue? file)
            {
                directory = null;
                file = null;

                if (SchemaData.TryGetCurrent(out SchemaDefinitionValue? schema)
                    && DocumentData.TryGetCurrent(out SchemaDocumentValue? document))
                { directory = schema; file = document; return true; }
                else { return false; }
            }

            public void BuildFileContent()
            {
                if (DocumentData.TryGetCurrent(out SchemaDocumentValue? value))
                {
                    SchemaDefinitionIndex schemaKey = new SchemaDefinitionIndex(value);
                    XmlBuilderData nodeValues = new XmlBuilderData();
                    nodeValues.Load(schemaKey, GetData().SchemataNodes);

                    value.BuildContent(BusinessData.Model.GetBuilder, nodeValues);
                }
            }

            public Boolean IsInModel()
            { return DocumentData.TryGetCurrent(out SchemaDocumentValue? value) && BusinessData.Model.IsInModel(value); }
        }
    }
}
