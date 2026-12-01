using DataDictionary.BusinessLayer.AppModel;
using DataDictionary.BusinessLayer.ToolSet;
using DataDictionary.Resource.Enumerations;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Linq;

namespace DataDictionary.BusinessLayer.AppScripting
{
    /// <summary>
    /// Builder Extension class containing factory method for executing the XML Builders to produce XElement.
    /// </summary>
    /// <remarks>
    /// These could me moved into several different classes.
    /// </remarks>
    public static class XmlBuilderXElement
    {   // TODO: Probably move to the specific data classes

        /// <summary>
        /// Place holder class used for the Root Value.
        /// </summary>
        class RootValue : IScopeType
        { public ScopeType Scope { get; init; } }

        /// <summary>
        /// Searches the Model for Attributes that match the path.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="path"></param>
        /// <param name="values"></param>
        /// <returns></returns>
        static Boolean TryGetValues(this IModel model, IPathIndex path, out IReadOnlyList<AttributeValue> values)
        {
            PathIndex key = new PathIndex(path);

            List<AttributeValue> attributes = model.Attribute.Attributes.
                Join(model.Attribute.SubjectArea,
                    attribute => new AttributeIndex(attribute),
                    subject => new AttributeIndex(subject),
                    (Attribute, Subject) => new { Attribute, Subject }).
                Join(model.SubjectAreas,
                    subjectKey => new SubjectAreaIndex(subjectKey.Subject),
                    subject => new SubjectAreaIndex(subject),
                    (attributeSubject, subject) => new { Path = new PathIndex(subject, attributeSubject.Attribute), attributeSubject.Attribute }).
                Union(model.Attribute.Attributes.Select(s => new { Path = new PathIndex(s), Attribute = s })).
                Where(w => key.Equals(w.Path)).
                Select(s => s.Attribute).
                ToList();

            values = attributes.AsReadOnly();
            return values.Count > 0;
        }

        /// <summary>
        /// Searches the Model for Entities that match the path.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="path"></param>
        /// <param name="values"></param>
        /// <returns></returns>
        static Boolean TryGetValues(this IModel model, IPathIndex path, out IReadOnlyList<EntityValue> values)
        {
            PathIndex key = new PathIndex(path);

            List<EntityValue> entities = model.Entity.Entities.
                    Join(model.Entity.SubjectArea,
                        entity => new EntityIndex(entity),
                        subject => new EntityIndex(subject),
                        (Entity, Subject) => new { Entity, Subject }).
                    Join(model.SubjectAreas,
                        subjectKey => new SubjectAreaIndex(subjectKey.Subject),
                        subject => new SubjectAreaIndex(subject),
                        (entitySubject, subject) => new { Path = new PathIndex(subject, entitySubject.Entity), entitySubject.Entity }).
                    Union(model.Entity.Entities.Select(s => new { Path = new PathIndex(s), Entity = s })).
                    Where(w => key.Equals(w.Path)).
                    Select(s => s.Entity).
                    ToList();

            values = entities.AsReadOnly();
            return values.Count > 0;
        }

        /// <summary>
        /// Searches the Model for Processes that match the path.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="path"></param>
        /// <param name="values"></param>
        /// <returns></returns>
        static Boolean TryGetValues(this IModel model, IPathIndex path, out IReadOnlyList<ProcessValue> values)
        {
            PathIndex key = new PathIndex(path);

            List<ProcessValue> processes = model.Process.Processes.
                    Join(model.Process.SubjectArea,
                        process => new ProcessIndex(process),
                        subject => new ProcessIndex(subject),
                        (Process, Subject) => new { Process, Subject }).
                    Join(model.SubjectAreas,
                        subjectKey => new SubjectAreaIndex(subjectKey.Subject),
                        subject => new SubjectAreaIndex(subject),
                        (processSubject, subject) => new { Path = new PathIndex(subject, processSubject.Process), processSubject.Process }).
                    Union(model.Process.Processes.Select(s => new { Path = new PathIndex(s), Process = s })).
                    Where(w => key.Equals(w.Path)).
                    Select(s => s.Process).
                    ToList();

            values = processes.AsReadOnly();
            return values.Count > 0;
        }

        /// <summary>
        /// Test to see if the given Template Object is within the Model.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="targetObject"></param>
        /// <returns></returns>
        public static Boolean IsInModel (this IModel model, IDocumentSubjectIndex targetObject)
        {
            PathIndex key = new PathIndex(new DocumentSubjectIndex(targetObject));

            return model.TryGetValues(key, out IReadOnlyList<AttributeValue> _)
                || model.TryGetValues(key, out IReadOnlyList<EntityValue> _)
                || model.TryGetValues(key, out IReadOnlyList<ProcessValue> _);
        }

        /// <summary>
        /// Try/Get the correct XElement Build method for a given object.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="targetObject"></param>
        /// <param name="build"></param>
        /// <returns></returns>
        public static Boolean TryGetBuilder(this IModel model, IDocumentSubjectIndex targetObject, [NotNullWhen(true)] out Func<IEnumerable<XmlBuilder>, XElement>? build)
        {   // Think this is the factory pattern.

            build = null;
            PathIndex key = new PathIndex(new DocumentSubjectIndex(targetObject));

            if (model.TryGetValues(key,out IReadOnlyList<AttributeValue> attributes))
            {
                build = (builders) => Build(builders, attributes, model.Attribute.Properties);
                return true;
            }

            if (model.TryGetValues(key, out IReadOnlyList<EntityValue> entities))
            {
                throw new NotImplementedException();
                //build = (builders) => Build(builders, entities, model.Entity.Properties);
                //return true;
            }

            if (model.TryGetValues(key, out IReadOnlyList<ProcessValue> processes))
            {
                throw new NotImplementedException();
                //build = (builders) => Build(builders, processes, model.Process.Properties);
                //return true;
            }

            return false;
        }

        /// <summary>
        /// Used to find the correct XElement Build method for a given object.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="targetObject"></param>
        /// <returns></returns>
        public static Func<IEnumerable<XmlBuilder>, XElement>? GetBuilder(this IModel model, IDocumentSubjectIndex targetObject)
        {
            if(model.TryGetBuilder(targetObject, out Func<IEnumerable<XmlBuilder>, XElement>? builders))
            { return builders; }
            else { return null; }
        }

        static XElement Build<TRoot>(
                IEnumerable<XmlBuilder> builders,
                IEnumerable<TRoot> rootMembers,
                params IEnumerable<Func<TRoot, IEnumerable<IScopeType>>> getChildren)
            where TRoot : class, IScopeType
        {
            XElement? rootNode = null;

            var elementKeys = rootMembers.
                Select(s => new XmlBuilderIndex(s.Scope)).
                Distinct().
                OrderBy(o => o).
                ToList();

            foreach (var elementKey in elementKeys)
            {
                var rootItems = rootMembers.
                    Where(w => elementKey.Equals(new XmlBuilderIndex(w.Scope))).
                    ToList();

                foreach (var rootItem in rootItems)
                {
                    XElement? elementRoot = null;

                    var elementBuilders = builders.
                        Where(w => rootItem.Scope == w.ObjectScope).
                        OrderBy(o => o.BuilderPath.ParentPath).
                        ThenBy(o => o.RenderOrder).
                        ThenBy(o => o.NodeName).
                        ToList();

                    foreach (var builder in elementBuilders)
                    {
                        XObject? elementNode = builder.Build(rootItem);

                        // The first builder is expected to be the root.
                        if (elementRoot is null && elementNode is XElement rootElement)
                        { elementRoot = new XElement(rootElement); }
                        else if (elementRoot is null)
                        {
                            elementRoot = new XElement(builder.BuilderPath.Member);
                            elementRoot.Add(elementNode);
                        }
                        else // All the child builders.
                        { elementRoot.Add(elementNode); }
                    }

                    foreach (var getChild in getChildren)
                    {
                        var childValues = getChild(rootItem).
                            ToList();

                        var childKeys = childValues.
                            Select(s => new XmlBuilderIndex(s.Scope)).
                            Distinct().
                            OrderBy(o => o).
                            ToList();

                        foreach (var childKey in childKeys)
                        {
                            XElement? childRoot = null;

                            var childItems = childValues.
                                Where(w => childKey.Equals(new XmlBuilderIndex(w.Scope))).
                                ToList();

                            var childBuilders = builders.
                                 Where(w => w.ObjectScope.Equals(childKey.ObjectScope)).
                                 OrderBy(o => o.BuilderPath.ParentPath).
                                 ThenBy(o => o.RenderOrder).
                                 ThenBy(o => o.NodeName).
                                 ToList();

                            foreach (var childBuilder in childBuilders)
                            {
                                if (childRoot is null)
                                {   // The first builder is expected to be the root.
                                    XObject? childNode = childBuilder.Build(new RootValue() { Scope = childKey.ObjectScope });

                                    if (childNode is XElement childElement)
                                    { childRoot = childElement; }
                                    else
                                    {
                                        childRoot = new XElement(childKey.Member);
                                        childRoot.Add(childNode);
                                    }
                                }
                                else
                                {
                                    foreach (var childItem in childItems)
                                    {
                                        XObject? childNode = childBuilder.Build(childItem);
                                        if (childNode is not null)
                                        { childRoot.Add(childNode); }
                                    }
                                }
                            }


                            if (elementRoot is not null)
                            { elementRoot.Add(childRoot); }
                        }
                    }

                    if (rootNode is null && rootItems.Count == 1)
                    { rootNode = elementRoot; }
                    else if (rootNode is null)
                    {
                        rootNode = new XElement("root");
                        rootNode.Add(elementRoot);
                    }

                }
            }

            if (rootNode is null)
            { return new XElement("root"); }
            else { return rootNode; }
        }

        /// <summary>
        /// XElement builder for AttributeValue
        /// </summary>
        /// <param name="builders"></param>
        /// <param name="attributes"></param>
        /// <param name="properties"></param>
        /// <returns></returns>
        public static XElement Build(this IEnumerable<XmlBuilder> builders,
                IEnumerable<AttributeValue> attributes,
                IEnumerable<AttributePropertyValue> properties)
        {
            XElement result = Build<AttributeValue>(
                builders,
                attributes,
                (parent) => properties.Where(w => new AttributeIndex(parent).Equals(w))
                );
            return result;
        }
    }
}
