using DataDictionary.BusinessLayer.AppSecurity;
using DataDictionary.Main.Controls;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Reflection;
using Toolbox.BindingTable;

namespace DataDictionary.Main.Forms
{
    partial class ApplicationData
    {
        /// <summary>
        /// DataBinding Helper.<br/>
        /// Provides functionality for managing a set of Data used by DataBinding.
        /// </summary>
        /// <typeparam name="TRow"></typeparam>
        protected class DataBinding<TRow> : IBindingList<TRow>, IBindListChanged
            where TRow : class, IBindingPropertyChanged, IBindingRowState
        {
            /// <summary>
            /// Function called during Load to get the data.
            /// </summary>
            /// <remarks>Use LoadBinding to reset the data.</remarks>
            public Func<IBindingList<TRow>> GetData { get; set; }

            /// <summary>
            /// Backing field for the data.
            /// Initialized as an empty BindingView not associated with any external entity.
            /// </summary>
            protected BindingView<TRow> bindingValues = new BindingView<TRow>(new BindingList<TRow>());

            /// <summary>
            /// Constructor
            /// </summary>
            /// <param name="binding">Binding Source linked with this data.</param>
            /// <param name="getData">Functions used called to get data. Use "() => GetData()" syntax.</param>
            /// <remarks>
            /// The constructor creates pointers to the data but DOES NOT LOAD it.
            /// The getData called but filtered to no rows. Allows AddValue to work.
            /// A call to LoadBinding is required to prepare the instance for use.
            /// </remarks>
            /// <example><![CDATA[TemplateData = new DataBinding<TemplateValue>(templateBinding, () => GetData());]]></example>
            public DataBinding(BindingSource binding, Func<IBindingList<TRow>> getData) : base()
            {
                GetData = getData;
                bindingValues = new BindingView<TRow>(getData(), w => 1 == 2);

                BindingData = binding;
                BindingData.RaiseListChangedEvents = false; // No data so don't call change event during Init.
                BindingData.DataSource = bindingValues;

                LoadBindingStart += OnLoadBindingStart;
                LoadBindingComplete += OnLoadBindingComplete;
                binding.BindingComplete += Binding_BindingComplete;
                binding.DataError += Binding_DataError;
                binding.Disposed += Binding_Disposed;

                void Binding_Disposed(Object? sender, EventArgs e)
                {
                    LoadBindingStart -= OnLoadBindingStart;
                    LoadBindingComplete -= OnLoadBindingComplete;
                    binding.BindingComplete -= Binding_BindingComplete;
                    binding.DataError -= Binding_DataError;
                    binding.Disposed -= Binding_Disposed;
                }

                void Binding_DataError(Object? sender, BindingManagerDataErrorEventArgs e)
                {   // This does not always get called.
                    // Many exceptions are just buried and the action just does not occur.
                    // This makes debugging exceedingly difficult as the developer gets no useful information.

                    Exception ex = e.Exception;

                    if (sender is not null)
                    {
                        var senderData = sender.GetType();
                        ex.Data.Add(nameof(sender), senderData.Name);
                    }

                    if (sender is BindingSource source)
                    {
                        if (source.DataSource is not null)
                        { ex.Data.Add(nameof(source.DataSource), source.DataSource.GetType()); }

                        ex.Data.Add(nameof(source.Count), source.Count);
                        ex.Data.Add(nameof(source.Position), source.Position);

                        if (source.Current is not null)
                        {
                            List<PropertyInfo> properties = source.Current.GetType().GetProperties().ToList();

                            foreach (var item in properties)
                            { ex.Data.Add(item.Name, item.GetValue(source.Current)); }
                        }
                    }

                    throw ex;
                }

                void Binding_BindingComplete(Object? sender, BindingCompleteEventArgs e)
                {   // This does not always get called.
                    // Must be FormattingEnabled = true
                    // Must implement INotifyPropertyChanged 

                    if (e.Exception is not null || e.BindingCompleteState is not BindingCompleteState.Success)
                    {
                        Exception ex = e.Exception ?? new Exception("Binding Data Error occurred.");
                        ex.Data.Add(nameof(e.BindingCompleteState), e.BindingCompleteState);

                        if (sender is BindingSource source && source.Current is not null)
                        { ex.Data.Add(nameof(source.Current), source.Current.GetType().Name); }

                        if (e.Binding is not null)
                        {
                            List<String> controlPath = new List<String>();
                            Control? nestControl = e.Binding.Control;

                            while (nestControl is not null)
                            {
                                controlPath.Add(nestControl.Name);
                                nestControl = nestControl.Parent;
                            }

                            controlPath.Reverse();
                            ex.Data.Add(nameof(controlPath), String.Join('.', controlPath));

                            if (e.Binding.Control is not null)
                            {
                                ex.Data.Add(nameof(e.Binding.Control), e.Binding.Control.Name);

                                if (e.Binding.Control.Parent is not null)
                                { ex.Data.Add(nameof(e.Binding.Control.Parent), e.Binding.Control.Parent.Name); }
                            }

                            ex.Data.Add(nameof(e.Binding.PropertyName), e.Binding.PropertyName);
                            ex.Data.Add(nameof(e.Binding.BindingMemberInfo.BindingField), e.Binding.BindingMemberInfo.BindingField);
                            ex.Data.Add(nameof(e.Binding.BindingMemberInfo.BindingMember), e.Binding.BindingMemberInfo.BindingMember);
                            ex.Data.Add(nameof(e.Binding.BindingMemberInfo.BindingPath), e.Binding.BindingMemberInfo.BindingPath);
                        }

                        // Exception Dialog must be called directly as DataBinding does not return the exception.
                        using (Dialogs.ExceptionDialog dialog = new Dialogs.ExceptionDialog(ex))
                        { dialog.ShowDialog(); }

                        e.Cancel = true;
                    }
                }
            }

            #region BindingSource Support
            /// <summary>
            /// BindingSource used by this class
            /// </summary>
            protected BindingSource BindingData { get; private set; }

            /// <summary>
            /// Try/Get to find the Value that is the Current Value for the BindingSource.
            /// </summary>
            /// <param name="result"></param>
            /// <returns></returns>
            public virtual Boolean TryGetCurrent([NotNullWhen(true)] out TRow? result)
            {
                if (BindingData.Position >= 0
                    && BindingData.Current is TRow value)
                { result = value; return true; }
                else { result = null; return false; }
            }

            /// <summary>
            /// Try to set the Position of the current row matching the Condition past.
            /// </summary>
            /// <param name="condition"></param>
            /// <returns></returns>
            public virtual Boolean TrySetCurrent(Func<TRow, Boolean> condition)
            { return TrySetCurrent(condition, out _); }

            /// <summary>
            /// Try to set the Position of the current row to the value passed.
            /// </summary>
            /// <param name="value"></param>
            /// <returns></returns>
            public virtual Boolean TrySetCurrent(TRow value)
            {
                if (bindingValues.Contains(value))
                {
                    Int32 position = bindingValues.IndexOf(value);
                    if (position >= 0)
                    { BindingData.Position = position; return true; }
                    else { return false; }
                }
                else { return false; }
            }

            /// <summary>
            /// Try to set the Position of the current row matching the Condition past and return the item, if successful.
            /// </summary>
            /// <param name="condition"></param>
            /// <param name="result"></param>
            /// <returns></returns>
            public virtual Boolean TrySetCurrent(Func<TRow, Boolean> condition, [NotNullWhen(true)] out TRow? result)
            {
                result = null;

                if (this.TryGetSingle(condition, out result))
                {
                    Int32 position = bindingValues.IndexOf(result);

                    if (position < 0 || position >= BindingData.Count)
                    {   // This should never occur.
                        Exception ex = new IndexOutOfRangeException();
                        ex.Data.Add(nameof(BindingData.Count), BindingData.Count);
                        ex.Data.Add(nameof(position), position);
                        throw ex;
                    }
                    else { BindingData.Position = position; return true; }
                }
                else { BindingData.Position = -1; return false; }
            }

            /// <inheritdoc cref="BindingSource.ResetCurrentItem"/>
            public void ResetCurrent()
            { BindingData.ResetCurrentItem(); }

            /// <summary>
            /// Removes the Value that is the Current Value for the BindingSource.
            /// </summary>
            /// <returns></returns>
            public virtual Boolean Remove()
            {
                if (TryGetCurrent(out TRow? value))
                { return bindingValues.Remove(value); }
                else { return false; }
            }

            #endregion
            #region Security
            /// <summary>
            /// Get if the Current Value should be Locked (ReadOnly).
            /// </summary>
            /// <returns></returns>
            /// <remarks>Use with DataModel{TKey}.GetLocked</remarks>
            public virtual Boolean GetLocked()
            {
                if (TryGetCurrent(out TRow? value) && value is IBindingRowState rowState)
                { return value.RowState() is DataRowState.Detached or DataRowState.Deleted; }
                else { return true; }
            }

            /// <summary>
            /// Get the Authorization data for the Current Value.
            /// If the Current Value does not support IAuthorization, false is returned.
            /// </summary>
            /// <param name="authorizations"></param>
            /// <returns></returns>
            /// <remarks>Use with DataModel{TKey}.GetAuthorization</remarks>
            public virtual (Boolean IsAdmin, Boolean IsOwner, Boolean IsGrant) GetAuthorization(IAuthorizationData authorizations)
            {
                if (TryGetCurrent(out TRow? value) && value is IAuthorization authorization)
                { return authorization.GetAuthorization(authorizations); }
                else { return (false, false, false); }
            }
            #endregion
            #region Binding Helpers
            /// <summary>
            /// Event occurs as part of LoadBinding, before the Data is connected to the Binding Source.
            /// </summary>
            /// <remarks>Stops RaiseListChangedEvents</remarks>
            public event EventHandler LoadBindingStart;

            /// <summary>
            /// Event occurs as part of the LoadBinding, after the Data is connected.
            /// </summary>
            /// <remarks>Starts RaiseListChangedEvents</remarks>
            public event EventHandler LoadBindingComplete;

            /// <inheritdoc cref="BindingSource.ListChanged"/>
            public event ListChangedEventHandler ListChanged
            {
                add { BindingData.ListChanged += value; }
                remove { BindingData.ListChanged -= value; }
            }

            /// <inheritdoc cref="BindingSource.CurrentChanged"/>
            public event EventHandler CurrentChanged
            {
                add { BindingData.CurrentChanged += value; }
                remove { BindingData.CurrentChanged -= value; }
            }

            /// <inheritdoc/>
            public void ResetBindings()
            { BindingData.ResetBindings(false); }

            /// <inheritdoc/>
            public Boolean RaiseListChangedEvents
            {
                get { return BindingData.RaiseListChangedEvents; }
                set { BindingData.RaiseListChangedEvents = value; }
            }

            /// <summary>
            /// Part of the Load process linking to the data values and restarts binding.
            /// </summary>
            /// <remarks>Call StopBinding First.</remarks>
            public virtual void LoadBinding(Func<TRow, Boolean>? filter = null)
            {
                if (LoadBindingStart is EventHandler startHandler)
                { startHandler(this, new EventArgs()); }

                bindingValues = new BindingView<TRow>(GetData(), filter);
                BindingData.DataSource = bindingValues;

                if (bindingValues.Count > 0)
                { BindingData.Position = 0; }

                if (LoadBindingComplete is EventHandler completeHandler)
                { completeHandler(this, new EventArgs()); }
            }

            /// <summary>
            /// Called by LoadBinding as part of the LoadBindingStart event.
            /// </summary>
            /// <param name="sender"></param>
            /// <param name="e"></param>
            protected virtual void OnLoadBindingStart(Object? sender, EventArgs e)
            {
                BindingData.RaiseListChangedEvents = false;
                bindingValues.RaiseListChangedEvents = false;
            }

            /// <summary>
            /// Called by LoadBinding as part of the LoadBindingComplete event.
            /// </summary>
            /// <param name="sender"></param>
            /// <param name="e"></param>
            protected virtual void OnLoadBindingComplete(Object? sender, EventArgs e)
            {
                BindingData.RaiseListChangedEvents = true;
                bindingValues.RaiseListChangedEvents = true;

                BindingData.ResetBindings(false);
                BindingData.MoveFirst();
            }


            /// <summary>
            /// Helper Method to create the Binding class for a DataField
            /// </summary>
            /// <typeparam name="TProperty">Data Type of the property of the expression.</typeparam>
            /// <param name="controlField">Property of the Control that is too be bound.</param>
            /// <param name="expression">The Expression that is the name of the property that the control is bound to.</param>
            /// <param name="nullValue">Value that represents Null</param>
            /// <returns>Binding object</returns>
            /// <exception cref="ArgumentNullException">The DataSource of the BindingData is null. Assign a DataSource before calling this method.</exception>
            /// <exception cref="ArgumentException">Other issues with the data binding.</exception>
            /// <remarks>
            /// This method is called by the overloads of AddBinding methods.
            /// Each AddBinding method is wired to handle a specific Control type.
            /// This allows for specialized handling, as needed.
            /// </remarks>
            protected virtual Binding CreateBinding<TProperty>(String controlField, Expression<Func<TRow, TProperty>> expression, Object? nullValue = null)
            {
                IReadOnlyList<String> members = ParseExpression(expression);
                PropertyDescriptorCollection properties = BindingData.GetItemProperties(null);

                Boolean needsFormatting = false;

                // This logic is intended to handle issues that just do not throw exceptions.
                if (Find(properties, members) is PropertyDescriptor detail)
                {
                    //Nullable needs FormattingEnabled or the Set operator will NEVER be called and no exception occurs.
                    if (detail.PropertyType.IsGenericType && detail.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
                    { needsFormatting = true; }

                    // Strings are already assumed to be formatted.
                    if (detail.PropertyType == typeof(String))
                    {
                        needsFormatting = false;
                        nullValue = nullValue ?? String.Empty;
                    }
                }
                else
                {
                    Exception ex = new ArgumentException("The Property Name could not be resolved.");
                    ex.Data.Add(nameof(members), String.Join(".", members));
                    foreach (PropertyDescriptor item in properties)
                    { ex.Data.Add(item.Name, item.PropertyType.Name); }

                    throw ex;
                }

                return new Binding(controlField, BindingData, String.Join(".", members))
                {
                    DataSourceNullValue = nullValue,
                    FormattingEnabled = needsFormatting
                };


                PropertyDescriptor? Find(PropertyDescriptorCollection source, IEnumerable<String> target)
                {   // Data Binding allows for items nested inside child classes.
                    // The notation being a period separated list of property names.
                    // This works down each layer looking for the target name and returns it, if possible.
                    if (target.FirstOrDefault() is String value)
                    {
                        PropertyDescriptor? result = source.Find(value, false);

                        if (result is not null && target.Count() > 1)
                        { return Find(result.GetChildProperties(), target.Skip(1)); }
                        else { return result; }
                    }
                    return null;
                }
            }

            /// <summary>
            /// Parses a Expression Tree to return the list of Strings that represents the Path to the Property.
            /// </summary>
            /// <typeparam name="TProperty"></typeparam>
            /// <param name="bindingField"></param>
            /// <returns></returns>
            /// <remarks>
            /// The method parses an Expression tree to get the name of the property to be bound.
            /// This can cause performance issues but the results can be validated against the data.<br/>
            /// </remarks>
            protected virtual IReadOnlyList<String> ParseExpression<TProperty>(Expression<Func<TRow, TProperty>> bindingField)
            {
                // Base code was derived from Google AI search. The original source is unknown.
                //
                // public static class PathHelper
                // {
                //     public static string GetPath<T, TProperty>(Expression<Func<T, TProperty>> expression)
                //     {
                //         var members = new Stack<string>();
                //         var memberExpr = expression.Body as MemberExpression;
                // 
                //         while (memberExpr != null)
                //         {
                //             members.Push(memberExpr.Member.Name);
                //             memberExpr = memberExpr.Expression as MemberExpression;
                //         }
                // 
                //         return string.Join(".", members);
                //     }
                // }
                //
                // T: Becomes TRow as the base type is already known to this class.
                //    This makes the call simpler and reduces the chance that the wrong property is bound.


                List<String> members = new List<string>();
                MemberExpression? memberExpr = null;

                if (bindingField.Body is MemberExpression member) // Root class is PropertyExpression, but this is in a different namespace.
                { memberExpr = member; }
                // Expression could be defined as e => e.propertyName
                // But the propertyName is not nullable, the expression becomes e => Convert(propertyName, Nullable`1))
                // This is handled by UnaryExpression that must be further unwrapped.
                else if (bindingField.Body is UnaryExpression unary
                    && unary.Operand is MemberExpression)
                { memberExpr = unary.Operand as MemberExpression; }

                if (memberExpr is null)
                {
                    Exception ex = new InvalidOperationException("Unable to parse expression");
                    ex.Data.Add(nameof(bindingField), bindingField);
                    throw ex;
                }

                var properties = BindingData.GetItemProperties(null);

                // Parse the Expression to build the field name to be bound.
                while (memberExpr != null)
                {
                    members.Insert(0, memberExpr.Member.Name);
                    memberExpr = memberExpr.Expression as MemberExpression;
                }

                return members.AsReadOnly();
            }

            /// <summary>
            /// Validate the binding property against the object and return any exceptions if found.
            /// </summary>
            /// <typeparam name="TProperty"></typeparam>
            /// <param name="formControl"></param>
            /// <param name="expression"></param>
            /// <param name="exception"></param>
            /// <returns></returns>
            /// <remarks>
            /// This is intended to trap issues with the FindGoodRow method, before that method raises an error.<br/>
            /// The FindGoodRow method (Microsoft code: System.Windows.Forms.CurrencyManager) traps errors but returns very little useful information.
            /// This method catches common issues and throws exceptions during binding rather then when data is retrieved.<br/>
            /// </remarks>
            protected virtual Boolean ValidateProperty<TProperty>(Control formControl, Expression<Func<TRow, TProperty>> expression, [NotNullWhen(false)] out Exception? exception)
            {
                exception = null;

                IReadOnlyList<String> bindingProperty = ParseExpression(expression);
                PropertyDescriptorCollection properties = BindingData.GetItemProperties(null);
                String controlBinding = String.Join(".", bindingProperty);

                // BindingSource issues.
                if (BindingData.DataSource is null)
                { throw new ArgumentNullException(nameof(BindingData.DataSource), "DataSource is Null. Binding has not been loaded"); }

                Type dataSourceType = BindingData.DataSource.GetType();

                if (BindingData.DataSource is not IBindingList)
                {
                    exception = new InvalidOperationException("Not a IBindingList");
                    exception.Data.Add(nameof(dataSourceType.Name), dataSourceType.Name);
                }

                if (BindingData.DataSource is IEnumerable<Object> values
                    && values.Any(a => !(a is INotifyPropertyChanged)))
                {
                    exception = new InvalidOperationException("Not a INotifyPropertyChanged");
                    exception.Data.Add(nameof(dataSourceType.Name), dataSourceType.Name);
                }

                // Field Issues

                foreach (String fieldName in bindingProperty)
                {
                    // Property Name check
                    if (properties.Find(fieldName, false) is PropertyDescriptor property)
                    {
                        if (fieldName == bindingProperty.Last()) // Check the details on the child most property only.
                        {
                            // Property Type Check
                            if (bindingProperty.Count == 0 && property.PropertyType != typeof(TProperty))
                            {
                                exception = new ArgumentException("Type does not match what is expected", controlBinding);
                                exception.Data.Add(nameof(formControl), formControl.Name);
                                exception.Data.Add(nameof(controlBinding), controlBinding);
                                exception.Data.Add(nameof(TRow), typeof(TRow).ToString());
                                exception.Data.Add(nameof(TProperty), typeof(TProperty).ToString());
                                exception.Data.Add(nameof(property.PropertyType), property.PropertyType.ToString());
                            }

                            // If the field is ReadOnly and Set is called, nothing happens.
                            // This logic is attempting to catch this and tell the developer there is a mis-match.
                            //
                            // The Object Property is flagged as Read only. Private, Protected, or Internal will cause this.
                            // The Control is Enabled or the control has a ReadOnly property set to false. Makes the control Read/Write.
                            else if (property.IsReadOnly &&
                                !(!formControl.Enabled ||
                                    (formControl.GetType().GetProperty(nameof(TextBox.ReadOnly)) is PropertyInfo readOnlyProperty
                                    && readOnlyProperty.GetValue(formControl) is Boolean readOnlyValue
                                    && readOnlyValue)))
                            {
                                exception = new InvalidOperationException("value is ReadOnly but the control is read/write.");
                                exception.Data.Add(nameof(formControl), formControl.Name);
                                exception.Data.Add(nameof(controlBinding), controlBinding);
                            }

                            // CheckBox or RadioButton Type mismatch
                            else if (formControl is CheckBox or RadioButton
                                && typeof(TProperty) != typeof(Boolean))
                            {
                                exception = new ArgumentException("Checkbox and RadioButton TProperty needs to be of Type Boolean", controlBinding);
                                exception.Data.Add(nameof(formControl), formControl.Name);
                                exception.Data.Add(nameof(controlBinding), controlBinding);
                                exception.Data.Add(nameof(TRow), typeof(TRow).ToString());
                                exception.Data.Add(nameof(TProperty), typeof(TProperty).ToString());
                            }
                        }
                        else if (bindingProperty.Count != 1)
                        {   // In some cases, sub-object references do work.
                            // Also called "dot notation" (e => parentObject.childProperty).
                            // But it is inconsistent and can throw unexpected and misleading errors.
                            // Most likely error returned is: DataBinding cannot find a row in the list that is suitable for ALL bindings.
                            // This is traced to the inconsistent behavior with FindGoodRow and it being unable to traverse the property descriptors.
                            // The solution that works is to flatten the structure.
                            // Using Sub-DataSources can also work but the NotifyPropertyChanged gets difficult.
                            // No solid documentation could be found to address this issue.
                            exception = new ArgumentException("Sub-Objects references (dot-notation) cannot be reliable supported");
                            exception.Data.Add(nameof(formControl), formControl.Name);
                            exception.Data.Add(nameof(expression), expression.ToString());
                            exception.Data.Add(nameof(controlBinding), controlBinding);
                            exception.Data.Add("Recommendation", "Flatten the data structure directly or by using a wrapper class.");
                        }
                        else
                        {   // Should not occur
                            exception = new InvalidOperationException("unknown condition");
                            exception.Data.Add(nameof(formControl), formControl.Name);
                            exception.Data.Add(nameof(expression), expression.ToString());
                            exception.Data.Add(nameof(controlBinding), controlBinding);
                        }


                        properties = property.GetChildProperties(); //Loop to children
                    }
                    else
                    {
                        exception = new ArgumentException("Property Not Found", controlBinding);
                        exception.Data.Add(nameof(controlBinding), controlBinding);
                        exception.Data.Add(nameof(TRow), typeof(TRow).ToString());
                        exception.Data.Add(nameof(TProperty), typeof(TProperty).ToString());
                        foreach (PropertyDescriptor item in BindingData.GetItemProperties(null).OfType<PropertyDescriptor>())
                        { exception.Data.Add(item.Name, item.PropertyType); }
                    }
                }

                return exception is null;
            }

            /// <summary>
            /// Helper Method that binds a data field to a Control for use with simple binding (such as String).
            /// </summary>
            /// <typeparam name="TProperty">Data Type of the property of the expression.</typeparam>
            /// <param name="formControl">Control that is to be Bound</param>
            /// <param name="expression">The LINQ expression that is the name of the property.</param>
            /// <example><![CDATA[
            /// dataBinding.AddBinding(control, e => e.PropertyName);
            /// dataBinding.AddBinding(control, e => e.parentName.childName);
            /// ]]></example>
            /// <remarks>This checks the values before calling DataBindings. Many binding errors are caught.</remarks>
            public virtual void AddBinding<TProperty>(
                Control formControl,
                Expression<Func<TRow, TProperty>> expression)
            {   // Intended to trap issues when a control type does not have an overload.
                // These may not bind as expected.
                Exception ex = new NotSupportedException("Overload not defined");
                ex.Data.Add(nameof(formControl), formControl.Name);
                ex.Data.Add(nameof(GetType), formControl.GetType().Name);
                throw ex;
            }

            /// <summary>
            /// Helper Method that binds a data field to a Control for use with complex Binding (such as to an object).
            /// </summary>
            /// <typeparam name="TProperty">Data Type of the property of the expression.</typeparam>
            /// <typeparam name="TControl">Data Type of the Control Value. Usually String</typeparam>
            /// <param name="formControl"></param>
            /// <param name="expression"></param>
            /// <param name="toControlType">Function that converts the Object data into the Control Value (usually String).</param>
            /// <param name="toBaseType">Function that converts the Control Value (usually String) to Object data.</param>
            /// <example><![CDATA[
            /// dataBinding.AddBinding(control, e => e.PropertyName, (p) => propertyType.Formatter(p), (s) => propertyType.Parser(s));
            /// ]]></example>
            /// <remarks>This checks the values before calling DataBindings. Many binding errors are caught.</remarks>
            /// <seealso cref="Controls.BindingExtension.WithParse{TData, TControl}(Binding, Func{TData, TControl}, Func{TControl, TData})"/>
            public virtual void AddBinding<TProperty, TControl>(
                Control formControl,
                Expression<Func<TRow, TProperty>> expression,
                Func<TProperty, TControl> toControlType,
                Func<TControl, TProperty> toBaseType)
            {   // Intended to trap issues when a control type does not have an overload.
                // These may not bind as expected.
                Exception ex = new NotSupportedException("Overload not defined");
                ex.Data.Add(nameof(formControl), formControl.Name);
                ex.Data.Add(nameof(GetType), formControl.GetType().Name);
                throw ex;
            }


            /// <inheritdoc cref="AddBinding{TProperty}(Control, Expression{Func{TRow, TProperty}})"/>
            public virtual void AddBinding<TProperty>(
                Form formControl,
                Expression<Func<TRow, TProperty>> expression)
            {
                if (ValidateProperty(formControl, expression, out Exception? exception))
                { formControl.DataBindings.Add(CreateBinding(nameof(formControl.Text), expression)); }
                else { throw exception; }
            }

            /// <inheritdoc cref="AddBinding{TProperty}(Control, Expression{Func{TRow, TProperty}})"/>
            public virtual void AddBinding<TProperty>(
                TextBox formControl,
                Expression<Func<TRow, TProperty>> expression)
            {
                if (ValidateProperty(formControl, expression, out Exception? exception))
                { formControl.DataBindings.Add(CreateBinding(nameof(formControl.Text), expression)); }
                else { throw exception; }
            }

            /// <inheritdoc cref="AddBinding{TProperty}(Control, Expression{Func{TRow, TProperty}})"/>
            public virtual void AddBinding<TProperty>(
                TextBoxData formControl,
                Expression<Func<TRow, TProperty>> expression)
            {
                if (ValidateProperty(formControl, expression, out Exception? exception))
                { formControl.DataBindings.Add(CreateBinding(nameof(formControl.Text), expression)); }
                else { throw exception; }
            }

            /// <inheritdoc cref="AddBinding{TProperty, TControl}(Control, Expression{Func{TRow, TProperty}}, Func{TProperty, TControl}, Func{TControl,TProperty})"/>
            public virtual void AddBinding<TProperty, TControl>(
                TextBoxData formControl,
                Expression<Func<TRow, TProperty>> expression,
                Func<TProperty, TControl> toControlType,
                Func<TControl, TProperty> toBaseType)
            {
                if (ValidateProperty(formControl, expression, out Exception? exception))
                {
                    Binding binding = CreateBinding(nameof(formControl.Text), expression);
                    binding.WithParse(toControlType, toBaseType);
                    formControl.DataBindings.Add(binding);
                }
                else { throw exception; }
            }

            /// <inheritdoc cref="AddBinding{TProperty}(Control, Expression{Func{TRow, TProperty}})"/>
            public virtual void AddBinding<TProperty>(
                    SelectTextBoxData formControl,
                    Expression<Func<TRow, TProperty>> expression)
            {
                if (ValidateProperty(formControl, expression, out Exception? exception))
                { formControl.DataBindings.Add(CreateBinding(nameof(formControl.Text), expression)); }
                else { throw exception; }
            }

            /// <inheritdoc cref="AddBinding{TProperty, TControl}(Control, Expression{Func{TRow, TProperty}}, Func{TProperty, TControl}, Func{TControl,TProperty})"/>
            public virtual void AddBinding<TProperty, TControl>(
                SelectTextBoxData formControl,
                Expression<Func<TRow, TProperty>> expression,
                Func<TProperty, TControl> toControlType,
                Func<TControl, TProperty> toBaseType)
            {
                if (ValidateProperty(formControl, expression, out Exception? exception))
                {
                    Binding binding = CreateBinding(nameof(formControl.Text), expression);
                    binding.WithParse(toControlType, toBaseType);
                    formControl.DataBindings.Add(binding);
                }
                else { throw exception; }
            }

            /// <inheritdoc cref="AddBinding{TProperty}(Control, Expression{Func{TRow, TProperty}})"/>
            public virtual void AddBinding<TProperty>(
                ComboBox formControl,
                Expression<Func<TRow, TProperty>> expression,
                TProperty nullValue)
            {
                if (ValidateProperty(formControl, expression, out Exception? exception))
                {
                    formControl.DataBindings.Add(CreateBinding(nameof(formControl.SelectedValue), expression, nullValue));

                    // If this is an editable Dropdown with a simple value, the Text property also needs to be bound.
                    if (formControl.DropDownStyle is ComboBoxStyle.DropDown or ComboBoxStyle.Simple
                        && (formControl.DisplayMember == String.Empty || formControl.DisplayMember == formControl.ValueMember))
                    { formControl.DataBindings.Add(CreateBinding(nameof(formControl.Text), expression, nullValue)); }
                }
                else { throw exception; }
            }

            /// <inheritdoc cref="AddBinding{TProperty}(Control, Expression{Func{TRow, TProperty}})"/>
            public virtual void AddBinding<TProperty>(
                ToolStripComboBox formControl,
                Expression<Func<TRow, TProperty>> expression,
                TProperty nullValue)
            { AddBinding(formControl.ComboBox, expression, nullValue); }

            /// <inheritdoc cref="AddBinding{TProperty}(Control, Expression{Func{TRow, TProperty}})"/>
            public virtual void AddBinding<TProperty>(
                ComboBoxData formControl,
                Expression<Func<TRow, TProperty>> expression,
                TProperty nullValue)
            {   // ComboBox's are specifically difficult when doing data binding.

                if (ValidateProperty(formControl, expression, out Exception? exception))
                {
                    formControl.DataBindings.Add(CreateBinding(nameof(formControl.SelectedValue), expression, nullValue));

                    // If this is an editable Dropdown with a simple value, the Text property also needs to be bound.
                    if (formControl.DropDownStyle is ComboBoxStyle.DropDown or ComboBoxStyle.Simple
                        && (formControl.DisplayMember == String.Empty || formControl.DisplayMember == formControl.ValueMember))
                    { formControl.DataBindings.Add(CreateBinding(nameof(formControl.Text), expression, nullValue)); }

                    formControl.SelectedIndex = 0;
                }
                else { throw exception; }
            }

            /// <inheritdoc cref="AddBinding{TProperty}(Control, Expression{Func{TRow, TProperty}})"/>
            public virtual void AddBinding<TProperty>(
                CheckBox formControl,
                Expression<Func<TRow, TProperty>> expression)
            {
                Type propertyType = typeof(TProperty);

                if (ValidateProperty(formControl, expression, out Exception? exception))
                { formControl.DataBindings.Add(CreateBinding(nameof(formControl.Checked), expression)); }
                else { throw exception; }
            }

            /// <inheritdoc cref="AddBinding{TProperty}(Control, Expression{Func{TRow, TProperty}})"/>
            public virtual void AddBinding<TProperty>(
                RadioButton formControl,
                Expression<Func<TRow, TProperty>> expression)
            {
                Type propertyType = typeof(TProperty);

                if (ValidateProperty(formControl, expression, out Exception? exception))
                { formControl.DataBindings.Add(CreateBinding(nameof(formControl.Checked), expression)); }
                else { throw exception; }
            }

            /// <inheritdoc cref="AddBinding{TProperty}(Control, Expression{Func{TRow, TProperty}})"/>
            public virtual void AddBinding(DataGridView formControl)
            {
                PropertyDescriptorCollection properties = BindingData.GetItemProperties(null);

                foreach (DataGridViewColumn item in formControl.Columns)
                {
                    if (!String.IsNullOrWhiteSpace(item.DataPropertyName))
                    {
                        if (properties.Find(item.DataPropertyName, false) is PropertyDescriptor property)
                        {
                            //TODO: Property found, but is it what is expected?
                            //TODO: How does each type of control need to be checked?
                        }
                        else
                        {   // If the DataPropertyName is not in the dataset, the DataGridView just shows the column as blank.

                            var x = properties.OfType<PropertyDescriptor>().Select(s => s.Name);

                            Exception ex = new ArgumentException("Property not found in Dataset");
                            ex.Data.Add(nameof(formControl), formControl.Name);
                            ex.Data.Add(nameof(item.DataPropertyName), item.DataPropertyName);
                            throw ex;
                        }
                    }
                }

                // TODO: How to trigger CurrentChanged?
                // The issue is that if the datagridview has something in it, the code auto selects the first row without triggering the CurrentChanged.
                // Setting the datasource.Position to -1 as after the assignment it is the value before it was set.
                // Resetting the datagridview also does not work.
                // Basically every Google AI solution is wrong and the linked posts say so.
                // Best work around is to call the event method directly: BindingSchema_CurrentChanged(bindingSchema, new EventArgs());
                // The issue with this is that developer cannot insure that this is the only method that is wired up to the event or that it is event hooked up to an event.
                formControl.AutoGenerateColumns = false;
                formControl.DataSource = BindingData;
            }
            #endregion
            #region IBindingList, IList, ICollection, ...
            // Make Public only the methods necessary to help limit what can be done directly with this class.

            public void Add(TRow item)
            { bindingValues.Add(item); }

            public void Clear()
            { bindingValues.Clear(); }

            public Boolean Contains(TRow item)
            { return ((ICollection<TRow>)bindingValues).Contains(item); }

            void ICollection<TRow>.CopyTo(TRow[] array, Int32 arrayIndex)
            { ((ICollection<TRow>)bindingValues).CopyTo(array, arrayIndex); }

            public Boolean Remove(TRow item)
            { return ((ICollection<TRow>)bindingValues).Remove(item); }

            IEnumerator<TRow> IEnumerable<TRow>.GetEnumerator()
            { return ((IEnumerable<TRow>)bindingValues).GetEnumerator(); }

            IEnumerator IEnumerable.GetEnumerator()
            { return ((IEnumerable)bindingValues).GetEnumerator(); }

            void IBindingList.AddIndex(PropertyDescriptor property)
            { ((IBindingList)bindingValues).AddIndex(property); }

            Object? IBindingList.AddNew()
            { return ((IBindingList)bindingValues).AddNew(); }

            void IBindingList.ApplySort(PropertyDescriptor property, ListSortDirection direction)
            { ((IBindingList)bindingValues).ApplySort(property, direction); }

            Int32 IBindingList.Find(PropertyDescriptor property, Object key)
            { return ((IBindingList)bindingValues).Find(property, key); }

            void IBindingList.RemoveIndex(PropertyDescriptor property)
            { ((IBindingList)bindingValues).RemoveIndex(property); }

            void IBindingList.RemoveSort()
            { ((IBindingList)bindingValues).RemoveSort(); }

            Int32 IList.Add(Object? value)
            { return ((IList)bindingValues).Add(value); }

            Boolean IList.Contains(Object? value)
            { return ((IList)bindingValues).Contains(value); }

            Int32 IList.IndexOf(Object? value)
            { return ((IList)bindingValues).IndexOf(value); }

            void IList.Insert(Int32 index, Object? value)
            { ((IList)bindingValues).Insert(index, value); }

            void IList.Remove(Object? value)
            { ((IList)bindingValues).Remove(value); }

            public void RemoveAt(Int32 index)
            { ((IList)bindingValues).RemoveAt(index); }

            void ICollection.CopyTo(Array array, Int32 index)
            { ((ICollection)bindingValues).CopyTo(array, index); }

            Int32 IList<TRow>.IndexOf(TRow item)
            { return ((IList<TRow>)bindingValues).IndexOf(item); }

            void IList<TRow>.Insert(Int32 index, TRow item)
            { ((IList<TRow>)bindingValues).Insert(index, item); }

            void ICancelAddNew.CancelNew(Int32 itemIndex)
            { ((ICancelAddNew)bindingValues).CancelNew(itemIndex); }

            void ICancelAddNew.EndNew(Int32 itemIndex)
            { ((ICancelAddNew)bindingValues).EndNew(itemIndex); }

            public Int32 Count { get { return bindingValues.Count; } }

            Boolean IList.IsReadOnly => ((IList)bindingValues).IsReadOnly;

            Boolean ICollection<TRow>.IsReadOnly => ((ICollection<TRow>)bindingValues).IsReadOnly;

            Boolean IBindingList.AllowEdit => ((IBindingList)bindingValues).AllowEdit;

            Boolean IBindingList.AllowNew => ((IBindingList)bindingValues).AllowNew;

            Boolean IBindingList.AllowRemove => ((IBindingList)bindingValues).AllowRemove;

            Boolean IBindingList.IsSorted => ((IBindingList)bindingValues).IsSorted;

            ListSortDirection IBindingList.SortDirection => ((IBindingList)bindingValues).SortDirection;

            PropertyDescriptor? IBindingList.SortProperty => ((IBindingList)bindingValues).SortProperty;

            Boolean IBindingList.SupportsChangeNotification => ((IBindingList)bindingValues).SupportsChangeNotification;

            Boolean IBindingList.SupportsSearching => ((IBindingList)bindingValues).SupportsSearching;

            Boolean IBindingList.SupportsSorting => ((IBindingList)bindingValues).SupportsSorting;

            Boolean IList.IsFixedSize => ((IList)bindingValues).IsFixedSize;

            Boolean ICollection.IsSynchronized => ((ICollection)bindingValues).IsSynchronized;

            Object ICollection.SyncRoot => ((ICollection)bindingValues).SyncRoot;

            Boolean IRaiseItemChangedEvents.RaisesItemChangedEvents => ((IRaiseItemChangedEvents)bindingValues).RaisesItemChangedEvents;

            public TRow this[Int32 index] { get => ((IList<TRow>)bindingValues)[index]; set => ((IList<TRow>)bindingValues)[index] = value; }

            Object? IList.this[Int32 index] { get => ((IList)bindingValues)[index]; set => ((IList)bindingValues)[index] = value; }

            #endregion
        }

    }
}
