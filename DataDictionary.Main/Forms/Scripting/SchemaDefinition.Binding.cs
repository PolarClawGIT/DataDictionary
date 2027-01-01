using DataDictionary.BusinessLayer.AppScripting;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Linq;
using Toolbox.BindingTable;

namespace DataDictionary.Main.Forms.Scripting
{
    partial class SchemaDefinition
    {
        class FormBinding : PresenterData<SchemaDefinitionIndex>
        {
            public Func<ITemplateData> GetData { get; private set; } = () => BusinessData.Templates;
            public Action<XmlBuilderNode> OnSchemaChanged { get; init; } = (value) => { return; };

            public DataBinding<TemplateValue> TemplateData { get; }
            public DataBinding<SchemaDefinitionValue> SchemaData { get; }
            public DataBinding<XmlBuilderNode> BuilderData { get; }
            BindingView<SchemaNodeValue> schemaNodes;
            XmlBuilderData nodeValues = new XmlBuilderData();

            public DataBinding<DocumentValue> DocumentData { get; }

            public FormBinding(
                BindingSource templateBinding,
                BindingSource schemaBinding,
                BindingSource nodeBinding,
                BindingSource documentBinding) : base()
            {

                TemplateData = new DataBinding<TemplateValue>(templateBinding, GetData);
                SchemaData = new DataBinding<SchemaDefinitionValue>(schemaBinding, () => GetData().Schemata);
                DocumentData = new DataBinding<DocumentValue>(documentBinding, () => GetData().Documents);
                schemaNodes = new BindingView<SchemaNodeValue>(GetData().SchemataNodes, w => 1 == 2);
                BuilderData = new DataBinding<XmlBuilderNode>(nodeBinding, () => nodeValues);

                GetLocked = TemplateData.GetLocked;
                GetAuthorization = () => TemplateData.GetAuthorization(BusinessData.Authorization);

                BuilderData.ListChanged += BuilderData_ListChanged;

                void BuilderData_ListChanged(Object? sender, ListChangedEventArgs e)
                {
                    if (e.ListChangedType is ListChangedType.ItemChanged
                        && e.PropertyDescriptor is PropertyDescriptor property
                        && property.Name is nameof(XmlBuilderNode.SchemaNode)
                        && e.NewIndex >= 0
                        && e.NewIndex < BuilderData.Count)
                    {
                        XmlBuilderNode value = BuilderData[e.NewIndex];
                        XmlBuilderIndex key = new XmlBuilderIndex(value);
                        SchemaNodeValue? item = schemaNodes.SingleOrDefault(w => key.Equals(w));

                        if (value.SchemaNode is null && item is not null)
                        { schemaNodes.Remove(item); }
                        else if (value.SchemaNode is not null && item is null)
                        { schemaNodes.Add(value.SchemaNode); }
                    }
                }
            }

            public override void LoadValue(SchemaDefinitionIndex key)
            {
                SchemaData.LoadBinding(w => key.Equals(w));
                DocumentData.LoadBinding(w => key.Equals(w));
                schemaNodes = new BindingView<SchemaNodeValue>(GetData().SchemataNodes, w => key.Equals(w));

                if (SchemaData.TryGetSingle(out SchemaDefinitionValue? schemaValue))
                { TemplateData.LoadBinding(w => new TemplateIndex(schemaValue).Equals(w)); }
                else
                {   // Should never occur.
                    Exception ex = new InvalidOperationException("Zero or many by key exists");
                    ex.Data.Add(nameof(key), key);
                    ex.Data.Add(nameof(SchemaData.Count), SchemaData.Count);
                    throw ex;
                }

                nodeValues.Load(key, GetData().SchemataNodes);
                BuilderData.LoadBinding();

                foreach (var item in schemaNodes)
                {
                    XmlBuilderIndex builderKey = new XmlBuilderIndex(item);
                    XmlBuilderNode builder = BuilderData.Single(w => builderKey.Equals(w));
                    builder.SchemaNode = item;
                }
            }

            public Boolean TryCreate(TemplateIndex templateIndex, ref SchemaDefinitionIndex schema, [NotNullWhen(false)] out Exception? exception)
            {
                if (GetData().TryCreate(templateIndex, out SchemaDefinitionValue? value, out exception))
                { schema = new SchemaDefinitionIndex(value); }

                return exception is null;
            }


            protected void RemoveValue(SchemaDefinitionIndex key)
            {
                GetData().Schemata.Remove(key);
                GetData().SchemataNodes.Remove(key);
                GetData().DocumentSubjects.Remove(key);
                throw new NotImplementedException();
            }

        }
    }
}
