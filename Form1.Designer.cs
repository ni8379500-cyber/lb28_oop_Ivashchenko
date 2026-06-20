namespace lb28_oop_Ivashchenko
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabProperties = new System.Windows.Forms.TabPage();
            this.groupBoxInfo = new System.Windows.Forms.GroupBox();
            this.txtAttributes = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtModifiedDate = new System.Windows.Forms.TextBox();
            this.txtCreatedDate = new System.Windows.Forms.TextBox();
            this.txtFullPath = new System.Windows.Forms.TextBox();
            this.txtFileSize = new System.Windows.Forms.TextBox();
            this.txtFileType = new System.Windows.Forms.TextBox();
            this.txtFileName = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabImage = new System.Windows.Forms.TabPage();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.tabText = new System.Windows.Forms.TabPage();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.btnBack = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ddbFile = new System.Windows.Forms.ToolStripDropDownButton();
            this.сreateFileMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteFileMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.copyFileMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.moveFileMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.ddbFolder = new System.Windows.Forms.ToolStripDropDownButton();
            this.createFolderMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteFolderMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.copyFolderMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.moveFolderMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.ddbAttributes = new System.Windows.Forms.ToolStripDropDownButton();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.hideMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.readOnlyMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.lblFileFilter = new System.Windows.Forms.Label();
            this.lblFolderFilter = new System.Windows.Forms.Label();
            this.txtFileFilter = new System.Windows.Forms.TextBox();
            this.txtFolderFilter = new System.Windows.Forms.TextBox();
            this.btnFilter = new System.Windows.Forms.Button();
            this.ddbZip = new System.Windows.Forms.ToolStripDropDownButton();
            this.createZipMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.extractZipMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.btnSaveText = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabProperties.SuspendLayout();
            this.groupBoxInfo.SuspendLayout();
            this.tabImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tabText.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.treeView1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Size = new System.Drawing.Size(793, 450);
            this.splitContainer1.SplitterDistance = 213;
            this.splitContainer1.TabIndex = 0;
            // 
            // treeView1
            // 
            this.treeView1.Location = new System.Drawing.Point(0, 28);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(215, 422);
            this.treeView1.TabIndex = 0;
            this.treeView1.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterSelect);
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.listView1);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.tabControl1);
            this.splitContainer2.Size = new System.Drawing.Size(576, 450);
            this.splitContainer2.SplitterDistance = 201;
            this.splitContainer2.TabIndex = 0;
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3});
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(0, 28);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(570, 200);
            this.listView1.TabIndex = 0;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            this.listView1.DoubleClick += new System.EventHandler(this.listView1_DoubleClick);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Назва";
            this.columnHeader1.Width = 250;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Тип";
            this.columnHeader2.Width = 157;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Розмір";
            this.columnHeader3.Width = 158;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabProperties);
            this.tabControl1.Controls.Add(this.tabImage);
            this.tabControl1.Controls.Add(this.tabText);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(570, 244);
            this.tabControl1.TabIndex = 0;
            // 
            // tabProperties
            // 
            this.tabProperties.Controls.Add(this.groupBoxInfo);
            this.tabProperties.Location = new System.Drawing.Point(4, 22);
            this.tabProperties.Name = "tabProperties";
            this.tabProperties.Padding = new System.Windows.Forms.Padding(3);
            this.tabProperties.Size = new System.Drawing.Size(562, 218);
            this.tabProperties.TabIndex = 0;
            this.tabProperties.Text = "Властивості";
            this.tabProperties.UseVisualStyleBackColor = true;
            // 
            // groupBoxInfo
            // 
            this.groupBoxInfo.Controls.Add(this.btnFilter);
            this.groupBoxInfo.Controls.Add(this.txtFolderFilter);
            this.groupBoxInfo.Controls.Add(this.txtFileFilter);
            this.groupBoxInfo.Controls.Add(this.lblFolderFilter);
            this.groupBoxInfo.Controls.Add(this.lblFileFilter);
            this.groupBoxInfo.Controls.Add(this.txtAttributes);
            this.groupBoxInfo.Controls.Add(this.label7);
            this.groupBoxInfo.Controls.Add(this.txtModifiedDate);
            this.groupBoxInfo.Controls.Add(this.txtCreatedDate);
            this.groupBoxInfo.Controls.Add(this.txtFullPath);
            this.groupBoxInfo.Controls.Add(this.txtFileSize);
            this.groupBoxInfo.Controls.Add(this.txtFileType);
            this.groupBoxInfo.Controls.Add(this.txtFileName);
            this.groupBoxInfo.Controls.Add(this.label6);
            this.groupBoxInfo.Controls.Add(this.label5);
            this.groupBoxInfo.Controls.Add(this.label4);
            this.groupBoxInfo.Controls.Add(this.label3);
            this.groupBoxInfo.Controls.Add(this.label2);
            this.groupBoxInfo.Controls.Add(this.label1);
            this.groupBoxInfo.Location = new System.Drawing.Point(3, 3);
            this.groupBoxInfo.Name = "groupBoxInfo";
            this.groupBoxInfo.Size = new System.Drawing.Size(563, 219);
            this.groupBoxInfo.TabIndex = 0;
            this.groupBoxInfo.TabStop = false;
            this.groupBoxInfo.Text = "Властивості об\'єкта";
            this.groupBoxInfo.Enter += new System.EventHandler(this.groupBoxInfo_Enter);
            // 
            // txtAttributes
            // 
            this.txtAttributes.Location = new System.Drawing.Point(98, 191);
            this.txtAttributes.Name = "txtAttributes";
            this.txtAttributes.ReadOnly = true;
            this.txtAttributes.Size = new System.Drawing.Size(310, 20);
            this.txtAttributes.TabIndex = 13;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(10, 194);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(56, 13);
            this.label7.TabIndex = 12;
            this.label7.Text = "Атрибути:";
            // 
            // txtModifiedDate
            // 
            this.txtModifiedDate.Location = new System.Drawing.Point(98, 163);
            this.txtModifiedDate.Name = "txtModifiedDate";
            this.txtModifiedDate.ReadOnly = true;
            this.txtModifiedDate.Size = new System.Drawing.Size(310, 20);
            this.txtModifiedDate.TabIndex = 11;
            // 
            // txtCreatedDate
            // 
            this.txtCreatedDate.Location = new System.Drawing.Point(98, 137);
            this.txtCreatedDate.Name = "txtCreatedDate";
            this.txtCreatedDate.ReadOnly = true;
            this.txtCreatedDate.Size = new System.Drawing.Size(310, 20);
            this.txtCreatedDate.TabIndex = 10;
            // 
            // txtFullPath
            // 
            this.txtFullPath.Location = new System.Drawing.Point(98, 108);
            this.txtFullPath.Name = "txtFullPath";
            this.txtFullPath.ReadOnly = true;
            this.txtFullPath.Size = new System.Drawing.Size(310, 20);
            this.txtFullPath.TabIndex = 9;
            // 
            // txtFileSize
            // 
            this.txtFileSize.Location = new System.Drawing.Point(98, 81);
            this.txtFileSize.Name = "txtFileSize";
            this.txtFileSize.ReadOnly = true;
            this.txtFileSize.Size = new System.Drawing.Size(310, 20);
            this.txtFileSize.TabIndex = 8;
            // 
            // txtFileType
            // 
            this.txtFileType.Location = new System.Drawing.Point(98, 54);
            this.txtFileType.Name = "txtFileType";
            this.txtFileType.ReadOnly = true;
            this.txtFileType.Size = new System.Drawing.Size(310, 20);
            this.txtFileType.TabIndex = 7;
            // 
            // txtFileName
            // 
            this.txtFileName.Location = new System.Drawing.Point(98, 26);
            this.txtFileName.Name = "txtFileName";
            this.txtFileName.ReadOnly = true;
            this.txtFileName.Size = new System.Drawing.Size(310, 20);
            this.txtFileName.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(10, 164);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Дата зміни:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 137);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(92, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Дата створення:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 108);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Повний шлях:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 81);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Розмір файлу:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Тип файлу:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ім\'я файлу:";
            // 
            // tabImage
            // 
            this.tabImage.Controls.Add(this.pictureBox1);
            this.tabImage.Location = new System.Drawing.Point(4, 22);
            this.tabImage.Name = "tabImage";
            this.tabImage.Padding = new System.Windows.Forms.Padding(3);
            this.tabImage.Size = new System.Drawing.Size(562, 218);
            this.tabImage.TabIndex = 1;
            this.tabImage.Text = "Зображення";
            this.tabImage.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Location = new System.Drawing.Point(3, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(556, 212);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // tabText
            // 
            this.tabText.Controls.Add(this.richTextBox1);
            this.tabText.Location = new System.Drawing.Point(4, 22);
            this.tabText.Name = "tabText";
            this.tabText.Padding = new System.Windows.Forms.Padding(3);
            this.tabText.Size = new System.Drawing.Size(562, 218);
            this.tabText.TabIndex = 2;
            this.tabText.Text = "Текст";
            this.tabText.UseVisualStyleBackColor = true;
            // 
            // richTextBox1
            // 
            this.richTextBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.richTextBox1.Location = new System.Drawing.Point(3, 3);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(556, 212);
            this.richTextBox1.TabIndex = 0;
            this.richTextBox1.Text = "";
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripSeparator5,
            this.btnBack,
            this.toolStripSeparator1,
            this.ddbFile,
            this.toolStripSeparator6,
            this.ddbFolder,
            this.toolStripSeparator7,
            this.ddbAttributes,
            this.toolStripSeparator8,
            this.ddbZip,
            this.toolStripSeparator2,
            this.btnSaveText,
            this.toolStripSeparator3});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(793, 25);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(6, 25);
            // 
            // btnBack
            // 
            this.btnBack.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnBack.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(43, 22);
            this.btnBack.Text = "Назад";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // ddbFile
            // 
            this.ddbFile.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.ddbFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.сreateFileMenu,
            this.deleteFileMenu,
            this.copyFileMenu,
            this.moveFileMenu});
            this.ddbFile.Image = ((System.Drawing.Image)(resources.GetObject("ddbFile.Image")));
            this.ddbFile.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ddbFile.Name = "ddbFile";
            this.ddbFile.Size = new System.Drawing.Size(49, 22);
            this.ddbFile.Text = "Файл";
            // 
            // сreateFileMenu
            // 
            this.сreateFileMenu.Name = "сreateFileMenu";
            this.сreateFileMenu.Size = new System.Drawing.Size(180, 22);
            this.сreateFileMenu.Text = "Створити файл";
            this.сreateFileMenu.Click += new System.EventHandler(this.сreateFileMenu_Click);
            // 
            // deleteFileMenu
            // 
            this.deleteFileMenu.Name = "deleteFileMenu";
            this.deleteFileMenu.Size = new System.Drawing.Size(180, 22);
            this.deleteFileMenu.Text = "Видалити файл";
            this.deleteFileMenu.Click += new System.EventHandler(this.deleteFileMenu_Click);
            // 
            // copyFileMenu
            // 
            this.copyFileMenu.Name = "copyFileMenu";
            this.copyFileMenu.Size = new System.Drawing.Size(180, 22);
            this.copyFileMenu.Text = "Копіювати файл";
            this.copyFileMenu.Click += new System.EventHandler(this.copyFileMenu_Click);
            // 
            // moveFileMenu
            // 
            this.moveFileMenu.Name = "moveFileMenu";
            this.moveFileMenu.Size = new System.Drawing.Size(180, 22);
            this.moveFileMenu.Text = "Перемістити файл";
            this.moveFileMenu.Click += new System.EventHandler(this.moveFileMenu_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(6, 25);
            // 
            // ddbFolder
            // 
            this.ddbFolder.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.ddbFolder.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.createFolderMenu,
            this.deleteFolderMenu,
            this.copyFolderMenu,
            this.moveFolderMenu});
            this.ddbFolder.Image = ((System.Drawing.Image)(resources.GetObject("ddbFolder.Image")));
            this.ddbFolder.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ddbFolder.Name = "ddbFolder";
            this.ddbFolder.Size = new System.Drawing.Size(54, 22);
            this.ddbFolder.Text = "Папка";
            // 
            // createFolderMenu
            // 
            this.createFolderMenu.Name = "createFolderMenu";
            this.createFolderMenu.Size = new System.Drawing.Size(180, 22);
            this.createFolderMenu.Text = "Створити папку";
            this.createFolderMenu.Click += new System.EventHandler(this.createFolderMenu_Click);
            // 
            // deleteFolderMenu
            // 
            this.deleteFolderMenu.Name = "deleteFolderMenu";
            this.deleteFolderMenu.Size = new System.Drawing.Size(180, 22);
            this.deleteFolderMenu.Text = "Видалити папку";
            this.deleteFolderMenu.Click += new System.EventHandler(this.deleteFolderMenu_Click);
            // 
            // copyFolderMenu
            // 
            this.copyFolderMenu.Name = "copyFolderMenu";
            this.copyFolderMenu.Size = new System.Drawing.Size(180, 22);
            this.copyFolderMenu.Text = "Копіювати папку";
            this.copyFolderMenu.Click += new System.EventHandler(this.copyFolderMenu_Click);
            // 
            // moveFolderMenu
            // 
            this.moveFolderMenu.Name = "moveFolderMenu";
            this.moveFolderMenu.Size = new System.Drawing.Size(180, 22);
            this.moveFolderMenu.Text = "Перемістити папку";
            this.moveFolderMenu.Click += new System.EventHandler(this.moveFolderMenu_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(6, 25);
            // 
            // ddbAttributes
            // 
            this.ddbAttributes.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.ddbAttributes.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hideMenu,
            this.readOnlyMenu});
            this.ddbAttributes.Image = ((System.Drawing.Image)(resources.GetObject("ddbAttributes.Image")));
            this.ddbAttributes.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ddbAttributes.Name = "ddbAttributes";
            this.ddbAttributes.Size = new System.Drawing.Size(72, 22);
            this.ddbAttributes.Text = "Атрибути";
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(6, 25);
            // 
            // hideMenu
            // 
            this.hideMenu.CheckOnClick = true;
            this.hideMenu.Name = "hideMenu";
            this.hideMenu.Size = new System.Drawing.Size(180, 22);
            this.hideMenu.Text = "Приховати";
            this.hideMenu.Click += new System.EventHandler(this.приховатиToolStripMenuItem_Click);
            // 
            // readOnlyMenu
            // 
            this.readOnlyMenu.CheckOnClick = true;
            this.readOnlyMenu.Name = "readOnlyMenu";
            this.readOnlyMenu.Size = new System.Drawing.Size(180, 22);
            this.readOnlyMenu.Text = "Тільки читання";
            // 
            // lblFileFilter
            // 
            this.lblFileFilter.AutoSize = true;
            this.lblFileFilter.Location = new System.Drawing.Point(433, 29);
            this.lblFileFilter.Name = "lblFileFilter";
            this.lblFileFilter.Size = new System.Drawing.Size(83, 13);
            this.lblFileFilter.TabIndex = 14;
            this.lblFileFilter.Text = "Фільтр файлів:";
            // 
            // lblFolderFilter
            // 
            this.lblFolderFilter.AutoSize = true;
            this.lblFolderFilter.Location = new System.Drawing.Point(433, 81);
            this.lblFolderFilter.Name = "lblFolderFilter";
            this.lblFolderFilter.Size = new System.Drawing.Size(79, 13);
            this.lblFolderFilter.TabIndex = 15;
            this.lblFolderFilter.Text = "Фільтр папок:";
            // 
            // txtFileFilter
            // 
            this.txtFileFilter.Location = new System.Drawing.Point(433, 54);
            this.txtFileFilter.Name = "txtFileFilter";
            this.txtFileFilter.Size = new System.Drawing.Size(100, 20);
            this.txtFileFilter.TabIndex = 16;
            // 
            // txtFolderFilter
            // 
            this.txtFolderFilter.Location = new System.Drawing.Point(433, 107);
            this.txtFolderFilter.Name = "txtFolderFilter";
            this.txtFolderFilter.Size = new System.Drawing.Size(100, 20);
            this.txtFolderFilter.TabIndex = 17;
            // 
            // btnFilter
            // 
            this.btnFilter.Location = new System.Drawing.Point(433, 137);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(100, 23);
            this.btnFilter.TabIndex = 18;
            this.btnFilter.Text = "Застосувати ";
            this.btnFilter.UseVisualStyleBackColor = true;
            // 
            // ddbZip
            // 
            this.ddbZip.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.ddbZip.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.createZipMenu,
            this.extractZipMenu});
            this.ddbZip.Image = ((System.Drawing.Image)(resources.GetObject("ddbZip.Image")));
            this.ddbZip.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ddbZip.Name = "ddbZip";
            this.ddbZip.Size = new System.Drawing.Size(50, 22);
            this.ddbZip.Text = "Архів";
            // 
            // createZipMenu
            // 
            this.createZipMenu.Name = "createZipMenu";
            this.createZipMenu.Size = new System.Drawing.Size(180, 22);
            this.createZipMenu.Text = "Створити ZIP";
            this.createZipMenu.Click += new System.EventHandler(this.createZipMenu_Click);
            // 
            // extractZipMenu
            // 
            this.extractZipMenu.Name = "extractZipMenu";
            this.extractZipMenu.Size = new System.Drawing.Size(180, 22);
            this.extractZipMenu.Text = "Розпакувати ZIP";
            this.extractZipMenu.Click += new System.EventHandler(this.extractZipMenu_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // btnSaveText
            // 
            this.btnSaveText.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSaveText.Image = ((System.Drawing.Image)(resources.GetObject("btnSaveText.Image")));
            this.btnSaveText.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSaveText.Name = "btnSaveText";
            this.btnSaveText.Size = new System.Drawing.Size(61, 22);
            this.btnSaveText.Text = "Зберегти";
            this.btnSaveText.Click += new System.EventHandler(this.btnSaveText_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(793, 450);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.splitContainer1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabProperties.ResumeLayout(false);
            this.groupBoxInfo.ResumeLayout(false);
            this.groupBoxInfo.PerformLayout();
            this.tabImage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tabText.ResumeLayout(false);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabProperties;
        private System.Windows.Forms.TabPage tabImage;
        private System.Windows.Forms.TabPage tabText;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.GroupBox groupBoxInfo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtModifiedDate;
        private System.Windows.Forms.TextBox txtCreatedDate;
        private System.Windows.Forms.TextBox txtFullPath;
        private System.Windows.Forms.TextBox txtFileSize;
        private System.Windows.Forms.TextBox txtFileType;
        private System.Windows.Forms.TextBox txtFileName;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnBack;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtAttributes;
        private System.Windows.Forms.ToolStripDropDownButton ddbFile;
        private System.Windows.Forms.ToolStripMenuItem сreateFileMenu;
        private System.Windows.Forms.ToolStripMenuItem deleteFileMenu;
        private System.Windows.Forms.ToolStripMenuItem copyFileMenu;
        private System.Windows.Forms.ToolStripMenuItem moveFileMenu;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripDropDownButton ddbFolder;
        private System.Windows.Forms.ToolStripMenuItem createFolderMenu;
        private System.Windows.Forms.ToolStripMenuItem deleteFolderMenu;
        private System.Windows.Forms.ToolStripMenuItem copyFolderMenu;
        private System.Windows.Forms.ToolStripMenuItem moveFolderMenu;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripDropDownButton ddbAttributes;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripMenuItem hideMenu;
        private System.Windows.Forms.ToolStripMenuItem readOnlyMenu;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.TextBox txtFolderFilter;
        private System.Windows.Forms.TextBox txtFileFilter;
        private System.Windows.Forms.Label lblFolderFilter;
        private System.Windows.Forms.Label lblFileFilter;
        private System.Windows.Forms.ToolStripDropDownButton ddbZip;
        private System.Windows.Forms.ToolStripMenuItem createZipMenu;
        private System.Windows.Forms.ToolStripMenuItem extractZipMenu;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton btnSaveText;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
    }
}

