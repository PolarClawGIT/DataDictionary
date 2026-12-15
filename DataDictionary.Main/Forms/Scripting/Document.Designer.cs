namespace DataDictionary.Main.Forms.Scripting
{
    partial class Document
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            TableLayoutPanel documentLayout;
            TabControl documentTabs;
            TableLayoutPanel objectLayout;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Document));
            TableLayoutPanel objectOptionLayout;
            TableLayoutPanel schemaTabLayout;
            TableLayoutPanel transformLayout;
            templateTitleData = new DataDictionary.Main.Controls.TextBoxData();
            documentTitleData = new DataDictionary.Main.Controls.TextBoxData();
            subjectTab = new TabPage();
            subjectScopeData = new DataDictionary.Main.Controls.ComboBoxData();
            subjectToolStrip = new ToolStrip();
            subjectAddCommand = new ToolStripButton();
            subjectSelectCommand = new ToolStripButton();
            subjectDeleteCommand = new ToolStripButton();
            subjectData = new DataGridView();
            subjectScopeColumn = new DataGridViewComboBoxColumn();
            subjectPathColumn = new DataGridViewTextBoxColumn();
            isInModelData = new CheckBox();
            buildSubjectData = new CheckBox();
            subjectPathData = new DataDictionary.Main.Controls.TextBoxData();
            schemaTab = new TabPage();
            schemaIdData = new DataDictionary.Main.Controls.ComboBoxData();
            schemaToolStrip = new ToolStrip();
            structuredFileOpenCommand = new ToolStripButton();
            structuredFileBuildCommand = new ToolStripButton();
            structuredFileSaveCommand = new ToolStripButton();
            structuredFileNameData = new DataDictionary.Main.Controls.TextBoxData();
            structuredFileContentData = new DataDictionary.Main.Controls.TextBoxData();
            structuredFileLocationData = new DataDictionary.Main.Controls.TextBoxData();
            transformTab = new TabPage();
            transformFileNameData = new DataDictionary.Main.Controls.TextBoxData();
            transformIdData = new DataDictionary.Main.Controls.ComboBoxData();
            transformToolStrip = new ToolStrip();
            transformOpenCommand = new ToolStripButton();
            transformSaveCommand = new ToolStripButton();
            transformFileContentData = new DataDictionary.Main.Controls.TextBoxData();
            transformFileLocationData = new DataDictionary.Main.Controls.TextBoxData();
            scriptTab = new TabPage();
            scriptedLayout = new TableLayoutPanel();
            scriptedToolStrip = new ToolStrip();
            scriptedOpenCommand = new ToolStripButton();
            scriptedBuildCommand = new ToolStripButton();
            scriptedSaveCommand = new ToolStripButton();
            scriptedFileNameData = new DataDictionary.Main.Controls.TextBoxData();
            scriptedFileContentData = new DataDictionary.Main.Controls.TextBoxData();
            scriptedFileLocationData = new DataDictionary.Main.Controls.TextBoxData();
            bindingTemplate = new BindingSource(components);
            bindingSchema = new BindingSource(components);
            bindingTransform = new BindingSource(components);
            bindingDocument = new BindingSource(components);
            errorProvider = new ErrorProvider(components);
            saveFileDialog = new SaveFileDialog();
            openFileDialog = new OpenFileDialog();
            bindingSubject = new BindingSource(components);
            documentLayout = new TableLayoutPanel();
            documentTabs = new TabControl();
            objectLayout = new TableLayoutPanel();
            objectOptionLayout = new TableLayoutPanel();
            schemaTabLayout = new TableLayoutPanel();
            transformLayout = new TableLayoutPanel();
            documentLayout.SuspendLayout();
            documentTabs.SuspendLayout();
            subjectTab.SuspendLayout();
            objectLayout.SuspendLayout();
            subjectToolStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)subjectData).BeginInit();
            objectOptionLayout.SuspendLayout();
            schemaTab.SuspendLayout();
            schemaTabLayout.SuspendLayout();
            schemaToolStrip.SuspendLayout();
            transformTab.SuspendLayout();
            transformLayout.SuspendLayout();
            transformToolStrip.SuspendLayout();
            scriptTab.SuspendLayout();
            scriptedLayout.SuspendLayout();
            scriptedToolStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bindingTemplate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSchema).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingTransform).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingDocument).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSubject).BeginInit();
            SuspendLayout();
            // 
            // documentLayout
            // 
            documentLayout.ColumnCount = 1;
            documentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            documentLayout.Controls.Add(templateTitleData, 0, 0);
            documentLayout.Controls.Add(documentTitleData, 0, 1);
            documentLayout.Controls.Add(documentTabs, 0, 2);
            documentLayout.Dock = DockStyle.Fill;
            documentLayout.Location = new Point(0, 25);
            documentLayout.Name = "documentLayout";
            documentLayout.RowCount = 3;
            documentLayout.RowStyles.Add(new RowStyle());
            documentLayout.RowStyles.Add(new RowStyle());
            documentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            documentLayout.Size = new Size(542, 665);
            documentLayout.TabIndex = 4;
            // 
            // templateTitleData
            // 
            templateTitleData.AutoSize = true;
            templateTitleData.Dock = DockStyle.Fill;
            templateTitleData.HeaderText = "Template";
            templateTitleData.Location = new Point(3, 3);
            templateTitleData.Multiline = false;
            templateTitleData.Name = "templateTitleData";
            templateTitleData.ReadOnly = true;
            templateTitleData.Size = new Size(536, 44);
            templateTitleData.TabIndex = 0;
            templateTitleData.WordWrap = true;
            // 
            // documentTitleData
            // 
            documentTitleData.AutoSize = true;
            documentTitleData.Dock = DockStyle.Fill;
            documentTitleData.HeaderText = "DocumentTitle";
            documentTitleData.Location = new Point(3, 53);
            documentTitleData.Multiline = false;
            documentTitleData.Name = "documentTitleData";
            documentTitleData.ReadOnly = false;
            documentTitleData.Size = new Size(536, 44);
            documentTitleData.TabIndex = 1;
            documentTitleData.WordWrap = true;
            documentTitleData.Validated += DocumentTitleData_Validated;
            // 
            // documentTabs
            // 
            documentTabs.Controls.Add(subjectTab);
            documentTabs.Controls.Add(schemaTab);
            documentTabs.Controls.Add(transformTab);
            documentTabs.Controls.Add(scriptTab);
            documentTabs.Dock = DockStyle.Fill;
            documentTabs.Location = new Point(3, 103);
            documentTabs.Name = "documentTabs";
            documentTabs.SelectedIndex = 0;
            documentTabs.Size = new Size(536, 559);
            documentTabs.TabIndex = 2;
            // 
            // subjectTab
            // 
            subjectTab.BackColor = SystemColors.Control;
            subjectTab.Controls.Add(objectLayout);
            subjectTab.Location = new Point(4, 24);
            subjectTab.Name = "subjectTab";
            subjectTab.Padding = new Padding(3);
            subjectTab.Size = new Size(528, 531);
            subjectTab.TabIndex = 3;
            subjectTab.Text = "Subject (input)";
            // 
            // objectLayout
            // 
            objectLayout.ColumnCount = 2;
            objectLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            objectLayout.ColumnStyles.Add(new ColumnStyle());
            objectLayout.Controls.Add(subjectScopeData, 0, 2);
            objectLayout.Controls.Add(subjectToolStrip, 0, 0);
            objectLayout.Controls.Add(subjectData, 0, 1);
            objectLayout.Controls.Add(objectOptionLayout, 1, 2);
            objectLayout.Controls.Add(subjectPathData, 0, 3);
            objectLayout.Dock = DockStyle.Fill;
            objectLayout.Location = new Point(3, 3);
            objectLayout.Name = "objectLayout";
            objectLayout.RowCount = 4;
            objectLayout.RowStyles.Add(new RowStyle());
            objectLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            objectLayout.RowStyles.Add(new RowStyle());
            objectLayout.RowStyles.Add(new RowStyle());
            objectLayout.Size = new Size(522, 525);
            objectLayout.TabIndex = 0;
            // 
            // subjectScopeData
            // 
            subjectScopeData.AutoSize = true;
            subjectScopeData.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            subjectScopeData.Dock = DockStyle.Fill;
            subjectScopeData.DropDownStyle = ComboBoxStyle.DropDownList;
            subjectScopeData.HeaderText = "Subject Scope";
            subjectScopeData.Location = new Point(3, 422);
            subjectScopeData.Name = "subjectScopeData";
            subjectScopeData.ReadOnly = false;
            subjectScopeData.Size = new Size(396, 50);
            subjectScopeData.TabIndex = 2;
            // 
            // subjectToolStrip
            // 
            objectLayout.SetColumnSpan(subjectToolStrip, 2);
            subjectToolStrip.Items.AddRange(new ToolStripItem[] { subjectAddCommand, subjectSelectCommand, subjectDeleteCommand });
            subjectToolStrip.Location = new Point(0, 0);
            subjectToolStrip.Name = "subjectToolStrip";
            subjectToolStrip.Size = new Size(522, 25);
            subjectToolStrip.TabIndex = 0;
            subjectToolStrip.Text = "Open Tools";
            // 
            // subjectAddCommand
            // 
            subjectAddCommand.DisplayStyle = ToolStripItemDisplayStyle.Image;
            subjectAddCommand.Image = (Image)resources.GetObject("subjectAddCommand.Image");
            subjectAddCommand.ImageTransparentColor = Color.Magenta;
            subjectAddCommand.Name = "subjectAddCommand";
            subjectAddCommand.Size = new Size(23, 22);
            subjectAddCommand.Text = "Add Subject";
            subjectAddCommand.Click += SubjectAddCommand_Click;
            // 
            // subjectSelectCommand
            // 
            subjectSelectCommand.DisplayStyle = ToolStripItemDisplayStyle.Image;
            subjectSelectCommand.Image = (Image)resources.GetObject("subjectSelectCommand.Image");
            subjectSelectCommand.ImageTransparentColor = Color.Magenta;
            subjectSelectCommand.Name = "subjectSelectCommand";
            subjectSelectCommand.Size = new Size(23, 22);
            subjectSelectCommand.Text = "Subject Select";
            subjectSelectCommand.Click += SubjectSelectCommand_Click;
            // 
            // subjectDeleteCommand
            // 
            subjectDeleteCommand.DisplayStyle = ToolStripItemDisplayStyle.Image;
            subjectDeleteCommand.Image = (Image)resources.GetObject("subjectDeleteCommand.Image");
            subjectDeleteCommand.ImageTransparentColor = Color.Magenta;
            subjectDeleteCommand.Name = "subjectDeleteCommand";
            subjectDeleteCommand.Size = new Size(23, 22);
            subjectDeleteCommand.Text = "Delete Subject";
            subjectDeleteCommand.Click += SubjectDeleteCommand_Click;
            // 
            // subjectData
            // 
            subjectData.AllowUserToAddRows = false;
            subjectData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            subjectData.Columns.AddRange(new DataGridViewColumn[] { subjectScopeColumn, subjectPathColumn });
            objectLayout.SetColumnSpan(subjectData, 2);
            subjectData.Dock = DockStyle.Fill;
            subjectData.Location = new Point(3, 28);
            subjectData.Name = "subjectData";
            subjectData.ReadOnly = true;
            subjectData.Size = new Size(516, 388);
            subjectData.TabIndex = 1;
            subjectData.Validated += SubjectData_Validated;
            // 
            // subjectScopeColumn
            // 
            subjectScopeColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            subjectScopeColumn.DataPropertyName = "SubjectScope";
            subjectScopeColumn.FillWeight = 70F;
            subjectScopeColumn.HeaderText = "Subject Scope";
            subjectScopeColumn.Name = "subjectScopeColumn";
            subjectScopeColumn.ReadOnly = true;
            subjectScopeColumn.Resizable = DataGridViewTriState.True;
            subjectScopeColumn.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // subjectPathColumn
            // 
            subjectPathColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            subjectPathColumn.DataPropertyName = "SubjectPath";
            subjectPathColumn.HeaderText = "Subject Path";
            subjectPathColumn.Name = "subjectPathColumn";
            subjectPathColumn.ReadOnly = true;
            // 
            // objectOptionLayout
            // 
            objectOptionLayout.AutoSize = true;
            objectOptionLayout.ColumnCount = 1;
            objectOptionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            objectOptionLayout.Controls.Add(isInModelData, 0, 0);
            objectOptionLayout.Controls.Add(buildSubjectData, 0, 1);
            objectOptionLayout.Dock = DockStyle.Fill;
            objectOptionLayout.Location = new Point(405, 422);
            objectOptionLayout.Name = "objectOptionLayout";
            objectOptionLayout.RowCount = 2;
            objectOptionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            objectOptionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            objectOptionLayout.Size = new Size(114, 50);
            objectOptionLayout.TabIndex = 10;
            // 
            // isInModelData
            // 
            isInModelData.AutoSize = true;
            isInModelData.Enabled = false;
            isInModelData.Location = new Point(3, 3);
            isInModelData.Name = "isInModelData";
            isInModelData.Size = new Size(73, 19);
            isInModelData.TabIndex = 8;
            isInModelData.Text = "In Model";
            isInModelData.UseVisualStyleBackColor = true;
            isInModelData.Validated += IsInModelData_Validated;
            // 
            // buildSubjectData
            // 
            buildSubjectData.AutoSize = true;
            buildSubjectData.Location = new Point(3, 28);
            buildSubjectData.Name = "buildSubjectData";
            buildSubjectData.Size = new Size(108, 19);
            buildSubjectData.TabIndex = 9;
            buildSubjectData.Text = "Include in Build";
            buildSubjectData.UseVisualStyleBackColor = true;
            // 
            // subjectPathData
            // 
            subjectPathData.AutoSize = true;
            objectLayout.SetColumnSpan(subjectPathData, 2);
            subjectPathData.Dock = DockStyle.Fill;
            subjectPathData.HeaderText = "Subject Path";
            subjectPathData.Location = new Point(3, 478);
            subjectPathData.Multiline = false;
            subjectPathData.Name = "subjectPathData";
            subjectPathData.ReadOnly = false;
            subjectPathData.Size = new Size(516, 44);
            subjectPathData.TabIndex = 11;
            subjectPathData.WordWrap = true;
            subjectPathData.Validated += SubjectPathData_Validated;
            // 
            // schemaTab
            // 
            schemaTab.BackColor = SystemColors.Control;
            schemaTab.Controls.Add(schemaTabLayout);
            schemaTab.Location = new Point(4, 24);
            schemaTab.Name = "schemaTab";
            schemaTab.Padding = new Padding(3);
            schemaTab.Size = new Size(192, 72);
            schemaTab.TabIndex = 0;
            schemaTab.Text = "Build File (input/process)";
            // 
            // schemaTabLayout
            // 
            schemaTabLayout.ColumnCount = 2;
            schemaTabLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            schemaTabLayout.ColumnStyles.Add(new ColumnStyle());
            schemaTabLayout.Controls.Add(schemaIdData, 0, 1);
            schemaTabLayout.Controls.Add(schemaToolStrip, 0, 0);
            schemaTabLayout.Controls.Add(structuredFileNameData, 0, 3);
            schemaTabLayout.Controls.Add(structuredFileContentData, 0, 4);
            schemaTabLayout.Controls.Add(structuredFileLocationData, 0, 2);
            schemaTabLayout.Dock = DockStyle.Fill;
            schemaTabLayout.Location = new Point(3, 3);
            schemaTabLayout.Name = "schemaTabLayout";
            schemaTabLayout.RowCount = 5;
            schemaTabLayout.RowStyles.Add(new RowStyle());
            schemaTabLayout.RowStyles.Add(new RowStyle());
            schemaTabLayout.RowStyles.Add(new RowStyle());
            schemaTabLayout.RowStyles.Add(new RowStyle());
            schemaTabLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            schemaTabLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            schemaTabLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            schemaTabLayout.Size = new Size(186, 66);
            schemaTabLayout.TabIndex = 0;
            // 
            // schemaIdData
            // 
            schemaIdData.AutoSize = true;
            schemaIdData.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            schemaTabLayout.SetColumnSpan(schemaIdData, 2);
            schemaIdData.Dock = DockStyle.Fill;
            schemaIdData.DropDownStyle = ComboBoxStyle.DropDownList;
            schemaIdData.HeaderText = "Schema";
            schemaIdData.Location = new Point(3, 28);
            schemaIdData.Name = "schemaIdData";
            schemaIdData.ReadOnly = false;
            schemaIdData.Size = new Size(180, 46);
            schemaIdData.TabIndex = 0;
            schemaIdData.Validated += SchemaIdData_Validated;
            // 
            // schemaToolStrip
            // 
            schemaTabLayout.SetColumnSpan(schemaToolStrip, 2);
            schemaToolStrip.Items.AddRange(new ToolStripItem[] { structuredFileOpenCommand, structuredFileBuildCommand, structuredFileSaveCommand });
            schemaToolStrip.Location = new Point(0, 0);
            schemaToolStrip.Name = "schemaToolStrip";
            schemaToolStrip.Size = new Size(186, 25);
            schemaToolStrip.TabIndex = 3;
            schemaToolStrip.Text = "Schema ToolStrip";
            // 
            // structuredFileOpenCommand
            // 
            structuredFileOpenCommand.DisplayStyle = ToolStripItemDisplayStyle.Image;
            structuredFileOpenCommand.Image = (Image)resources.GetObject("structuredFileOpenCommand.Image");
            structuredFileOpenCommand.ImageTransparentColor = Color.Magenta;
            structuredFileOpenCommand.Name = "structuredFileOpenCommand";
            structuredFileOpenCommand.Size = new Size(23, 22);
            structuredFileOpenCommand.Text = "Open source file";
            structuredFileOpenCommand.Click += StructuredFileOpenCommand_Click;
            // 
            // structuredFileBuildCommand
            // 
            structuredFileBuildCommand.DisplayStyle = ToolStripItemDisplayStyle.Image;
            structuredFileBuildCommand.Image = (Image)resources.GetObject("structuredFileBuildCommand.Image");
            structuredFileBuildCommand.ImageTransparentColor = Color.Magenta;
            structuredFileBuildCommand.Name = "structuredFileBuildCommand";
            structuredFileBuildCommand.Size = new Size(23, 22);
            structuredFileBuildCommand.Text = "Build source file";
            structuredFileBuildCommand.Click += StructuredFileBuildCommand_Click;
            // 
            // structuredFileSaveCommand
            // 
            structuredFileSaveCommand.DisplayStyle = ToolStripItemDisplayStyle.Image;
            structuredFileSaveCommand.Image = (Image)resources.GetObject("structuredFileSaveCommand.Image");
            structuredFileSaveCommand.ImageTransparentColor = Color.Magenta;
            structuredFileSaveCommand.Name = "structuredFileSaveCommand";
            structuredFileSaveCommand.Size = new Size(23, 22);
            structuredFileSaveCommand.Text = "Save source file";
            structuredFileSaveCommand.Click += StructuredFileSaveCommand_Click;
            // 
            // structuredFileNameData
            // 
            structuredFileNameData.AutoSize = true;
            schemaTabLayout.SetColumnSpan(structuredFileNameData, 2);
            structuredFileNameData.Dock = DockStyle.Fill;
            structuredFileNameData.HeaderText = "File Name";
            structuredFileNameData.Location = new Point(3, 130);
            structuredFileNameData.Multiline = false;
            structuredFileNameData.Name = "structuredFileNameData";
            structuredFileNameData.ReadOnly = false;
            structuredFileNameData.Size = new Size(180, 44);
            structuredFileNameData.TabIndex = 4;
            structuredFileNameData.WordWrap = true;
            structuredFileNameData.Validated += StructuredFileNameData_Validated;
            // 
            // structuredFileContentData
            // 
            structuredFileContentData.AutoSize = true;
            schemaTabLayout.SetColumnSpan(structuredFileContentData, 2);
            structuredFileContentData.Dock = DockStyle.Fill;
            structuredFileContentData.HeaderText = "File Content";
            structuredFileContentData.Location = new Point(3, 180);
            structuredFileContentData.Multiline = true;
            structuredFileContentData.Name = "structuredFileContentData";
            structuredFileContentData.ReadOnly = false;
            structuredFileContentData.Size = new Size(180, 1);
            structuredFileContentData.TabIndex = 5;
            structuredFileContentData.WordWrap = true;
            structuredFileContentData.Validated += StructuredFileContentData_Validated;
            // 
            // structuredFileLocationData
            // 
            structuredFileLocationData.AutoSize = true;
            schemaTabLayout.SetColumnSpan(structuredFileLocationData, 2);
            structuredFileLocationData.Dock = DockStyle.Fill;
            structuredFileLocationData.HeaderText = "File Location";
            structuredFileLocationData.Location = new Point(3, 80);
            structuredFileLocationData.Multiline = false;
            structuredFileLocationData.Name = "structuredFileLocationData";
            structuredFileLocationData.ReadOnly = true;
            structuredFileLocationData.Size = new Size(180, 44);
            structuredFileLocationData.TabIndex = 6;
            structuredFileLocationData.WordWrap = true;
            structuredFileLocationData.Validated += StructuredFileLocationData_Validated;
            // 
            // transformTab
            // 
            transformTab.BackColor = SystemColors.Control;
            transformTab.Controls.Add(transformLayout);
            transformTab.Location = new Point(4, 24);
            transformTab.Name = "transformTab";
            transformTab.Padding = new Padding(3);
            transformTab.Size = new Size(192, 72);
            transformTab.TabIndex = 1;
            transformTab.Text = "Transform (process)";
            // 
            // transformLayout
            // 
            transformLayout.ColumnCount = 1;
            transformLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            transformLayout.Controls.Add(transformFileNameData, 0, 3);
            transformLayout.Controls.Add(transformIdData, 0, 1);
            transformLayout.Controls.Add(transformToolStrip, 0, 0);
            transformLayout.Controls.Add(transformFileContentData, 0, 4);
            transformLayout.Controls.Add(transformFileLocationData, 0, 2);
            transformLayout.Dock = DockStyle.Fill;
            transformLayout.Location = new Point(3, 3);
            transformLayout.Name = "transformLayout";
            transformLayout.RowCount = 5;
            transformLayout.RowStyles.Add(new RowStyle());
            transformLayout.RowStyles.Add(new RowStyle());
            transformLayout.RowStyles.Add(new RowStyle());
            transformLayout.RowStyles.Add(new RowStyle());
            transformLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            transformLayout.Size = new Size(186, 66);
            transformLayout.TabIndex = 0;
            // 
            // transformFileNameData
            // 
            transformFileNameData.AutoSize = true;
            transformFileNameData.Dock = DockStyle.Fill;
            transformFileNameData.HeaderText = "Transform File";
            transformFileNameData.Location = new Point(3, 130);
            transformFileNameData.Multiline = false;
            transformFileNameData.Name = "transformFileNameData";
            transformFileNameData.ReadOnly = false;
            transformFileNameData.Size = new Size(180, 44);
            transformFileNameData.TabIndex = 1;
            transformFileNameData.WordWrap = true;
            transformFileNameData.Validated += TransformFileNameData_Validated;
            // 
            // transformIdData
            // 
            transformIdData.AutoSize = true;
            transformIdData.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            transformIdData.Dock = DockStyle.Fill;
            transformIdData.DropDownStyle = ComboBoxStyle.DropDownList;
            transformIdData.HeaderText = "Transform";
            transformIdData.Location = new Point(3, 28);
            transformIdData.Name = "transformIdData";
            transformIdData.ReadOnly = false;
            transformIdData.Size = new Size(180, 46);
            transformIdData.TabIndex = 0;
            transformIdData.Validated += TransformIdData_Validated;
            // 
            // transformToolStrip
            // 
            transformToolStrip.Items.AddRange(new ToolStripItem[] { transformOpenCommand, transformSaveCommand });
            transformToolStrip.Location = new Point(0, 0);
            transformToolStrip.Name = "transformToolStrip";
            transformToolStrip.Size = new Size(186, 25);
            transformToolStrip.TabIndex = 2;
            transformToolStrip.Text = "toolStrip1";
            // 
            // transformOpenCommand
            // 
            transformOpenCommand.DisplayStyle = ToolStripItemDisplayStyle.Image;
            transformOpenCommand.Image = (Image)resources.GetObject("transformOpenCommand.Image");
            transformOpenCommand.ImageTransparentColor = Color.Magenta;
            transformOpenCommand.Name = "transformOpenCommand";
            transformOpenCommand.Size = new Size(23, 22);
            transformOpenCommand.Text = "Transform Open";
            transformOpenCommand.Click += TransformOpenCommand_Click;
            // 
            // transformSaveCommand
            // 
            transformSaveCommand.DisplayStyle = ToolStripItemDisplayStyle.Image;
            transformSaveCommand.Image = (Image)resources.GetObject("transformSaveCommand.Image");
            transformSaveCommand.ImageTransparentColor = Color.Magenta;
            transformSaveCommand.Name = "transformSaveCommand";
            transformSaveCommand.Size = new Size(23, 22);
            transformSaveCommand.Text = "Transform Save";
            transformSaveCommand.Click += TransformSaveCommand_Click;
            // 
            // transformFileContentData
            // 
            transformFileContentData.AutoSize = true;
            transformFileContentData.Dock = DockStyle.Fill;
            transformFileContentData.HeaderText = "Transform Content";
            transformFileContentData.Location = new Point(3, 180);
            transformFileContentData.Multiline = true;
            transformFileContentData.Name = "transformFileContentData";
            transformFileContentData.ReadOnly = false;
            transformFileContentData.Size = new Size(180, 1);
            transformFileContentData.TabIndex = 3;
            transformFileContentData.WordWrap = true;
            transformFileContentData.Validated += TransformFileContentData_Validated;
            // 
            // transformFileLocationData
            // 
            transformFileLocationData.AutoSize = true;
            transformFileLocationData.Dock = DockStyle.Fill;
            transformFileLocationData.HeaderText = "Transform Location";
            transformFileLocationData.Location = new Point(3, 80);
            transformFileLocationData.Multiline = false;
            transformFileLocationData.Name = "transformFileLocationData";
            transformFileLocationData.ReadOnly = true;
            transformFileLocationData.Size = new Size(180, 44);
            transformFileLocationData.TabIndex = 4;
            transformFileLocationData.WordWrap = true;
            transformFileLocationData.Validated += TransformFileLocationData_Validated;
            // 
            // scriptTab
            // 
            scriptTab.BackColor = SystemColors.Control;
            scriptTab.Controls.Add(scriptedLayout);
            scriptTab.Location = new Point(4, 24);
            scriptTab.Name = "scriptTab";
            scriptTab.Padding = new Padding(3);
            scriptTab.Size = new Size(528, 531);
            scriptTab.TabIndex = 2;
            scriptTab.Text = "Scripted (output)";
            // 
            // scriptedLayout
            // 
            scriptedLayout.ColumnCount = 1;
            scriptedLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            scriptedLayout.Controls.Add(scriptedToolStrip, 0, 0);
            scriptedLayout.Controls.Add(scriptedFileNameData, 0, 2);
            scriptedLayout.Controls.Add(scriptedFileContentData, 0, 3);
            scriptedLayout.Controls.Add(scriptedFileLocationData, 0, 1);
            scriptedLayout.Dock = DockStyle.Fill;
            scriptedLayout.Location = new Point(3, 3);
            scriptedLayout.Name = "scriptedLayout";
            scriptedLayout.RowCount = 4;
            scriptedLayout.RowStyles.Add(new RowStyle());
            scriptedLayout.RowStyles.Add(new RowStyle());
            scriptedLayout.RowStyles.Add(new RowStyle());
            scriptedLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            scriptedLayout.Size = new Size(522, 525);
            scriptedLayout.TabIndex = 0;
            // 
            // scriptedToolStrip
            // 
            scriptedToolStrip.Items.AddRange(new ToolStripItem[] { scriptedOpenCommand, scriptedBuildCommand, scriptedSaveCommand });
            scriptedToolStrip.Location = new Point(0, 0);
            scriptedToolStrip.Name = "scriptedToolStrip";
            scriptedToolStrip.Size = new Size(522, 25);
            scriptedToolStrip.TabIndex = 0;
            scriptedToolStrip.Text = "toolStrip1";
            // 
            // scriptedOpenCommand
            // 
            scriptedOpenCommand.DisplayStyle = ToolStripItemDisplayStyle.Image;
            scriptedOpenCommand.Image = (Image)resources.GetObject("scriptedOpenCommand.Image");
            scriptedOpenCommand.ImageTransparentColor = Color.Magenta;
            scriptedOpenCommand.Name = "scriptedOpenCommand";
            scriptedOpenCommand.Size = new Size(23, 22);
            scriptedOpenCommand.Text = "Open Scripted";
            scriptedOpenCommand.Click += ScriptedOpenCommand_Click;
            // 
            // scriptedBuildCommand
            // 
            scriptedBuildCommand.DisplayStyle = ToolStripItemDisplayStyle.Image;
            scriptedBuildCommand.Image = (Image)resources.GetObject("scriptedBuildCommand.Image");
            scriptedBuildCommand.ImageTransparentColor = Color.Magenta;
            scriptedBuildCommand.Name = "scriptedBuildCommand";
            scriptedBuildCommand.Size = new Size(23, 22);
            scriptedBuildCommand.Text = "Script File";
            scriptedBuildCommand.Click += ScriptedBuildCommand_Click;
            // 
            // scriptedSaveCommand
            // 
            scriptedSaveCommand.DisplayStyle = ToolStripItemDisplayStyle.Image;
            scriptedSaveCommand.Image = (Image)resources.GetObject("scriptedSaveCommand.Image");
            scriptedSaveCommand.ImageTransparentColor = Color.Magenta;
            scriptedSaveCommand.Name = "scriptedSaveCommand";
            scriptedSaveCommand.Size = new Size(23, 22);
            scriptedSaveCommand.Text = "Save Scripted";
            scriptedSaveCommand.Click += ScriptedSaveCommand_Click;
            // 
            // scriptedFileNameData
            // 
            scriptedFileNameData.AutoSize = true;
            scriptedFileNameData.Dock = DockStyle.Fill;
            scriptedFileNameData.HeaderText = "Scripted File Name";
            scriptedFileNameData.Location = new Point(3, 78);
            scriptedFileNameData.Multiline = false;
            scriptedFileNameData.Name = "scriptedFileNameData";
            scriptedFileNameData.ReadOnly = false;
            scriptedFileNameData.Size = new Size(516, 44);
            scriptedFileNameData.TabIndex = 1;
            scriptedFileNameData.WordWrap = true;
            scriptedFileNameData.Validated += ScriptedFileNameData_Validated;
            // 
            // scriptedFileContentData
            // 
            scriptedFileContentData.AutoSize = true;
            scriptedFileContentData.Dock = DockStyle.Fill;
            scriptedFileContentData.HeaderText = "Scripted File Content";
            scriptedFileContentData.Location = new Point(3, 128);
            scriptedFileContentData.Multiline = true;
            scriptedFileContentData.Name = "scriptedFileContentData";
            scriptedFileContentData.ReadOnly = false;
            scriptedFileContentData.Size = new Size(516, 394);
            scriptedFileContentData.TabIndex = 2;
            scriptedFileContentData.WordWrap = true;
            scriptedFileContentData.Validated += ScriptedFileContentData_Validated;
            // 
            // scriptedFileLocationData
            // 
            scriptedFileLocationData.AutoSize = true;
            scriptedFileLocationData.Dock = DockStyle.Fill;
            scriptedFileLocationData.HeaderText = "Scripted File Location";
            scriptedFileLocationData.Location = new Point(3, 28);
            scriptedFileLocationData.Multiline = false;
            scriptedFileLocationData.Name = "scriptedFileLocationData";
            scriptedFileLocationData.ReadOnly = true;
            scriptedFileLocationData.Size = new Size(516, 44);
            scriptedFileLocationData.TabIndex = 3;
            scriptedFileLocationData.WordWrap = true;
            scriptedFileLocationData.Validated += ScriptedFileLocationData_Validated;
            // 
            // bindingTemplate
            // 
            bindingTemplate.CurrentItemChanged += BindingTemplate_CurrentItemChanged;
            // 
            // bindingSchema
            // 
            bindingSchema.CurrentItemChanged += BindingSchema_CurrentItemChanged;
            // 
            // bindingTransform
            // 
            bindingTransform.CurrentItemChanged += BindingTransform_CurrentItemChanged;
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // bindingSubject
            // 
            bindingSubject.CurrentChanged += BindingSubject_CurrentChanged;
            // 
            // Document
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(542, 690);
            Controls.Add(documentLayout);
            Name = "Document";
            Text = "Document";
            Load += Document_Load;
            Controls.SetChildIndex(documentLayout, 0);
            documentLayout.ResumeLayout(false);
            documentLayout.PerformLayout();
            documentTabs.ResumeLayout(false);
            subjectTab.ResumeLayout(false);
            objectLayout.ResumeLayout(false);
            objectLayout.PerformLayout();
            subjectToolStrip.ResumeLayout(false);
            subjectToolStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)subjectData).EndInit();
            objectOptionLayout.ResumeLayout(false);
            objectOptionLayout.PerformLayout();
            schemaTab.ResumeLayout(false);
            schemaTabLayout.ResumeLayout(false);
            schemaTabLayout.PerformLayout();
            schemaToolStrip.ResumeLayout(false);
            schemaToolStrip.PerformLayout();
            transformTab.ResumeLayout(false);
            transformLayout.ResumeLayout(false);
            transformLayout.PerformLayout();
            transformToolStrip.ResumeLayout(false);
            transformToolStrip.PerformLayout();
            scriptTab.ResumeLayout(false);
            scriptedLayout.ResumeLayout(false);
            scriptedLayout.PerformLayout();
            scriptedToolStrip.ResumeLayout(false);
            scriptedToolStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)bindingTemplate).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSchema).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingTransform).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingDocument).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSubject).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel documentLayout;
        private Controls.TextBoxData templateTitleData;
        private BindingSource bindingTemplate;
        private TabPage sourceTab;
        private TableLayoutPanel tableLayoutPanel2;
        private TableLayoutPanel tableLayoutPanel3;
        private Controls.TextBoxData documentTitleData;
        private TabPage schemaTab;
        private TabPage transformTab;
        private TabPage scriptTab;
        private TableLayoutPanel schemaTabLayout;
        private Controls.ComboBoxData schemaIdData;
        private ToolStrip schemaToolStrip;
        private Controls.TextBoxData structuredFileNameData;
        private Controls.TextBoxData structuredFileContentData;
        private Controls.TextBoxData transformFileNameData;
        private Controls.ComboBoxData transformIdData;
        private ToolStrip transformToolStrip;
        private Controls.TextBoxData transformFileContentData;
        private TableLayoutPanel scriptedLayout;
        private ToolStrip scriptedToolStrip;
        private Controls.TextBoxData scriptedFileNameData;
        private Controls.TextBoxData scriptedFileContentData;
        private Controls.TextBoxData structuredFileLocationData;
        private Controls.TextBoxData transformFileLocationData;
        private Controls.TextBoxData scriptedFileLocationData;
        private ToolStripButton scriptedOpenCommand;
        private ToolStripButton scriptedBuildCommand;
        private ToolStripButton scriptedSaveCommand;
        private ToolStripButton transformOpenCommand;
        private ToolStripButton transformSaveCommand;
        private ToolStripButton structuredFileOpenCommand;
        private ToolStripButton structuredFileBuildCommand;
        private ToolStripButton structuredFileSaveCommand;
        private BindingSource bindingSchema;
        private BindingSource bindingTransform;
        private BindingSource bindingDocument;
        private ErrorProvider errorProvider;
        private SaveFileDialog saveFileDialog;
        private OpenFileDialog openFileDialog;
        private TabPage subjectTab;
        private ToolStrip subjectToolStrip;
        private DataGridView subjectData;
        private BindingSource bindingSubject;
        private CheckBox isInModelData;
        private Controls.ComboBoxData subjectScopeData;
        private ToolStripButton subjectAddCommand;
        private ToolStripButton subjectDeleteCommand;
        private CheckBox buildSubjectData;
        private DataGridViewComboBoxColumn subjectScopeColumn;
        private DataGridViewTextBoxColumn subjectPathColumn;
        private ToolStripButton subjectSelectCommand;
        private Controls.TextBoxData subjectPathData;
    }
}