namespace B_Hunter_Lab3
{
    partial class AllStats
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AllStats));
            this.btnExit = new System.Windows.Forms.Button();
            this.lblHeading = new System.Windows.Forms.Label();
            this.pbxHome = new System.Windows.Forms.PictureBox();
            this.pbxRestart = new System.Windows.Forms.PictureBox();
            this.lblFilter = new System.Windows.Forms.Label();
            this.cbxFilter = new System.Windows.Forms.ComboBox();
            this.cbxSort = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pbxSeeStats = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnSort = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.statesDbDataSet = new B_Hunter_Lab3.statesDbDataSet();
            this.sheet1_BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.sheet1_TableAdapter = new B_Hunter_Lab3.statesDbDataSetTableAdapters.Sheet1_TableAdapter();
            this.tableAdapterManager = new B_Hunter_Lab3.statesDbDataSetTableAdapters.TableAdapterManager();
            this.sheet1_BindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.sheet1_BindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.sheet1_DataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pbxHome)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxRestart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxSeeStats)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.statesDbDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sheet1_BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sheet1_BindingNavigator)).BeginInit();
            this.sheet1_BindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sheet1_DataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.IndianRed;
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.Font = new System.Drawing.Font("Perpetua Titling MT", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(1804, 83);
            this.btnExit.Margin = new System.Windows.Forms.Padding(4);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(156, 54);
            this.btnExit.TabIndex = 30;
            this.btnExit.Text = "E&xit";
            this.toolTip.SetToolTip(this.btnExit, "Click here to exit");
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.BackColor = System.Drawing.Color.Transparent;
            this.lblHeading.Font = new System.Drawing.Font("PMingLiU-ExtB", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.IndianRed;
            this.lblHeading.Location = new System.Drawing.Point(806, 73);
            this.lblHeading.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(399, 64);
            this.lblHeading.TabIndex = 32;
            this.lblHeading.Text = "State Statistics";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pbxHome
            // 
            this.pbxHome.BackColor = System.Drawing.Color.Transparent;
            this.pbxHome.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pbxHome.BackgroundImage")));
            this.pbxHome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbxHome.Location = new System.Drawing.Point(-90, 891);
            this.pbxHome.Margin = new System.Windows.Forms.Padding(4);
            this.pbxHome.Name = "pbxHome";
            this.pbxHome.Size = new System.Drawing.Size(338, 393);
            this.pbxHome.TabIndex = 33;
            this.pbxHome.TabStop = false;
            this.toolTip.SetToolTip(this.pbxHome, "Click here to go back to the home screen");
            this.pbxHome.Click += new System.EventHandler(this.pbxHome_Click);
            // 
            // pbxRestart
            // 
            this.pbxRestart.BackColor = System.Drawing.Color.Transparent;
            this.pbxRestart.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pbxRestart.BackgroundImage")));
            this.pbxRestart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbxRestart.Location = new System.Drawing.Point(1875, 891);
            this.pbxRestart.Margin = new System.Windows.Forms.Padding(4);
            this.pbxRestart.Name = "pbxRestart";
            this.pbxRestart.Size = new System.Drawing.Size(338, 393);
            this.pbxRestart.TabIndex = 34;
            this.pbxRestart.TabStop = false;
            this.toolTip.SetToolTip(this.pbxRestart, "Click here to reset the table to its orginal state");
            this.pbxRestart.Click += new System.EventHandler(this.pbxRestart_Click);
            // 
            // lblFilter
            // 
            this.lblFilter.AutoSize = true;
            this.lblFilter.BackColor = System.Drawing.Color.Transparent;
            this.lblFilter.Font = new System.Drawing.Font("PMingLiU-ExtB", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFilter.ForeColor = System.Drawing.Color.IndianRed;
            this.lblFilter.Location = new System.Drawing.Point(790, 202);
            this.lblFilter.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(110, 32);
            this.lblFilter.TabIndex = 36;
            this.lblFilter.Text = "Search:";
            this.lblFilter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbxFilter
            // 
            this.cbxFilter.BackColor = System.Drawing.Color.CornflowerBlue;
            this.cbxFilter.Font = new System.Drawing.Font("PMingLiU-ExtB", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxFilter.ForeColor = System.Drawing.Color.White;
            this.cbxFilter.FormattingEnabled = true;
            this.cbxFilter.Items.AddRange(new object[] {
            "Capital",
            "Population",
            "State Flag Description",
            "Flower",
            "Bird",
            "Colors",
            "Largest Cities",
            "Income",
            "Tech Jobs"});
            this.cbxFilter.Location = new System.Drawing.Point(332, 195);
            this.cbxFilter.Margin = new System.Windows.Forms.Padding(6);
            this.cbxFilter.Name = "cbxFilter";
            this.cbxFilter.Size = new System.Drawing.Size(330, 46);
            this.cbxFilter.TabIndex = 37;
            this.toolTip.SetToolTip(this.cbxFilter, "Select a criteria to filter by then click the filter button");
            // 
            // cbxSort
            // 
            this.cbxSort.BackColor = System.Drawing.Color.CornflowerBlue;
            this.cbxSort.Font = new System.Drawing.Font("PMingLiU-ExtB", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxSort.ForeColor = System.Drawing.Color.White;
            this.cbxSort.FormattingEnabled = true;
            this.cbxSort.Items.AddRange(new object[] {
            "Name (A-Z)",
            "Name (Z-A)",
            "Capital (A-Z)",
            "Capital (Z-A)",
            "Population (Ascending)",
            "Population (Descending)",
            "Income (Ascending)",
            "Income (Descending)",
            "Tech Jobs (Ascending)",
            "Tech Jobs (Descending)"});
            this.cbxSort.Location = new System.Drawing.Point(1453, 195);
            this.cbxSort.Margin = new System.Windows.Forms.Padding(6);
            this.cbxSort.Name = "cbxSort";
            this.cbxSort.Size = new System.Drawing.Size(421, 46);
            this.cbxSort.TabIndex = 39;
            this.toolTip.SetToolTip(this.cbxSort, "Select a criteria to sort by then click the sort button");
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.CornflowerBlue;
            this.txtSearch.Font = new System.Drawing.Font("PMingLiU-ExtB", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.ForeColor = System.Drawing.Color.White;
            this.txtSearch.Location = new System.Drawing.Point(922, 194);
            this.txtSearch.Multiline = true;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(271, 49);
            this.txtSearch.TabIndex = 41;
            this.toolTip.SetToolTip(this.txtSearch, "Begin to type the state you would like to view to see its records");
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // pbxSeeStats
            // 
            this.pbxSeeStats.BackColor = System.Drawing.Color.Transparent;
            this.pbxSeeStats.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pbxSeeStats.BackgroundImage")));
            this.pbxSeeStats.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbxSeeStats.Location = new System.Drawing.Point(671, 162);
            this.pbxSeeStats.Margin = new System.Windows.Forms.Padding(6);
            this.pbxSeeStats.Name = "pbxSeeStats";
            this.pbxSeeStats.Size = new System.Drawing.Size(112, 103);
            this.pbxSeeStats.TabIndex = 42;
            this.pbxSeeStats.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(1202, 162);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(6);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(112, 103);
            this.pictureBox1.TabIndex = 43;
            this.pictureBox1.TabStop = false;
            // 
            // btnSort
            // 
            this.btnSort.BackColor = System.Drawing.Color.IndianRed;
            this.btnSort.Font = new System.Drawing.Font("PMingLiU-ExtB", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSort.ForeColor = System.Drawing.Color.White;
            this.btnSort.Location = new System.Drawing.Point(1324, 191);
            this.btnSort.Margin = new System.Windows.Forms.Padding(4);
            this.btnSort.Name = "btnSort";
            this.btnSort.Size = new System.Drawing.Size(128, 54);
            this.btnSort.TabIndex = 44;
            this.btnSort.Text = "&Sort";
            this.toolTip.SetToolTip(this.btnSort, "Select a criteria to sort by then click the sort button");
            this.btnSort.UseVisualStyleBackColor = false;
            this.btnSort.Click += new System.EventHandler(this.btnSort_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.IndianRed;
            this.button1.Font = new System.Drawing.Font("PMingLiU-ExtB", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(195, 191);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(128, 54);
            this.button1.TabIndex = 45;
            this.button1.Text = "&Filter";
            this.toolTip.SetToolTip(this.button1, "Select a criteria to filter by then click the filter button");
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.IndianRed;
            this.btnSearch.Font = new System.Drawing.Font("PMingLiU-ExtB", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(790, 191);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(128, 54);
            this.btnSearch.TabIndex = 46;
            this.btnSearch.Text = "S&earch";
            this.toolTip.SetToolTip(this.btnSearch, "Begin to type the state you would like to view to see its records");
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // statesDbDataSet
            // 
            this.statesDbDataSet.DataSetName = "statesDbDataSet";
            this.statesDbDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // sheet1_BindingSource
            // 
            this.sheet1_BindingSource.DataMember = "Sheet1$";
            this.sheet1_BindingSource.DataSource = this.statesDbDataSet;
            // 
            // sheet1_TableAdapter
            // 
            this.sheet1_TableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.Sheet1_TableAdapter = this.sheet1_TableAdapter;
            this.tableAdapterManager.UpdateOrder = B_Hunter_Lab3.statesDbDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // sheet1_BindingNavigator
            // 
            this.sheet1_BindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.sheet1_BindingNavigator.BackColor = System.Drawing.Color.AliceBlue;
            this.sheet1_BindingNavigator.BindingSource = this.sheet1_BindingSource;
            this.sheet1_BindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.sheet1_BindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.sheet1_BindingNavigator.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.sheet1_BindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.sheet1_BindingNavigatorSaveItem});
            this.sheet1_BindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.sheet1_BindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.sheet1_BindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.sheet1_BindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.sheet1_BindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.sheet1_BindingNavigator.Name = "sheet1_BindingNavigator";
            this.sheet1_BindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.sheet1_BindingNavigator.Size = new System.Drawing.Size(2011, 50);
            this.sheet1_BindingNavigator.TabIndex = 47;
            this.sheet1_BindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(46, 44);
            this.bindingNavigatorAddNewItem.Text = "Add new";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(70, 44);
            this.bindingNavigatorCountItem.Text = "of {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Total number of items";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(46, 44);
            this.bindingNavigatorDeleteItem.Text = "Delete";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(46, 44);
            this.bindingNavigatorMoveFirstItem.Text = "Move first";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(46, 44);
            this.bindingNavigatorMovePreviousItem.Text = "Move previous";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 50);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Position";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 39);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Current position";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 50);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(46, 44);
            this.bindingNavigatorMoveNextItem.Text = "Move next";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(46, 44);
            this.bindingNavigatorMoveLastItem.Text = "Move last";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 50);
            // 
            // sheet1_BindingNavigatorSaveItem
            // 
            this.sheet1_BindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.sheet1_BindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("sheet1_BindingNavigatorSaveItem.Image")));
            this.sheet1_BindingNavigatorSaveItem.Name = "sheet1_BindingNavigatorSaveItem";
            this.sheet1_BindingNavigatorSaveItem.Size = new System.Drawing.Size(46, 44);
            this.sheet1_BindingNavigatorSaveItem.Text = "Save Data";
            this.sheet1_BindingNavigatorSaveItem.Click += new System.EventHandler(this.sheet1_BindingNavigatorSaveItem_Click_1);
            // 
            // sheet1_DataGridView
            // 
            this.sheet1_DataGridView.AutoGenerateColumns = false;
            this.sheet1_DataGridView.BackgroundColor = System.Drawing.Color.AliceBlue;
            this.sheet1_DataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.sheet1_DataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn9,
            this.dataGridViewTextBoxColumn10});
            this.sheet1_DataGridView.DataSource = this.sheet1_BindingSource;
            this.sheet1_DataGridView.Location = new System.Drawing.Point(105, 308);
            this.sheet1_DataGridView.Name = "sheet1_DataGridView";
            this.sheet1_DataGridView.RowHeadersWidth = 82;
            this.sheet1_DataGridView.RowTemplate.Height = 33;
            this.sheet1_DataGridView.Size = new System.Drawing.Size(1894, 703);
            this.sheet1_DataGridView.TabIndex = 47;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "State";
            this.dataGridViewTextBoxColumn1.HeaderText = "State";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 10;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.Width = 200;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Capital";
            this.dataGridViewTextBoxColumn2.HeaderText = "Capital";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 10;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.Width = 200;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Population";
            this.dataGridViewTextBoxColumn3.HeaderText = "Population";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 10;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.Width = 200;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "State Flag Description";
            this.dataGridViewTextBoxColumn4.HeaderText = "State Flag Description";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 10;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.Width = 200;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "State Flower";
            this.dataGridViewTextBoxColumn5.HeaderText = "State Flower";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 10;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.Width = 200;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "State Bird";
            this.dataGridViewTextBoxColumn6.HeaderText = "State Bird";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 10;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.Width = 200;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "State Colors";
            this.dataGridViewTextBoxColumn7.HeaderText = "State Colors";
            this.dataGridViewTextBoxColumn7.MinimumWidth = 10;
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.Width = 200;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "Largest Cities";
            this.dataGridViewTextBoxColumn8.HeaderText = "Largest Cities";
            this.dataGridViewTextBoxColumn8.MinimumWidth = 10;
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.Width = 200;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.DataPropertyName = "Median Income";
            this.dataGridViewTextBoxColumn9.HeaderText = "Median Income";
            this.dataGridViewTextBoxColumn9.MinimumWidth = 10;
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.Width = 200;
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.DataPropertyName = "Tech Jobs";
            this.dataGridViewTextBoxColumn10.HeaderText = "Tech Jobs";
            this.dataGridViewTextBoxColumn10.MinimumWidth = 10;
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.Width = 200;
            // 
            // AllStats
            // 
            this.AcceptButton = this.btnSearch;
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.CancelButton = this.btnExit;
            this.ClientSize = new System.Drawing.Size(2011, 1198);
            this.Controls.Add(this.sheet1_DataGridView);
            this.Controls.Add(this.sheet1_BindingNavigator);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnSort);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.pbxSeeStats);
            this.Controls.Add(this.cbxSort);
            this.Controls.Add(this.cbxFilter);
            this.Controls.Add(this.lblFilter);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.pbxHome);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.pbxRestart);
            this.Name = "AllStats";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AllStats";
            this.Load += new System.EventHandler(this.AllStats_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbxHome)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxRestart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxSeeStats)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.statesDbDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sheet1_BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sheet1_BindingNavigator)).EndInit();
            this.sheet1_BindingNavigator.ResumeLayout(false);
            this.sheet1_BindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sheet1_DataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.PictureBox pbxHome;
        private System.Windows.Forms.PictureBox pbxRestart;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cbxFilter;
        private System.Windows.Forms.ComboBox cbxSort;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.PictureBox pbxSeeStats;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnSort;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnSearch;
        private statesDbDataSet statesDbDataSet;
        private System.Windows.Forms.BindingSource sheet1_BindingSource;
        private statesDbDataSetTableAdapters.Sheet1_TableAdapter sheet1_TableAdapter;
        private statesDbDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator sheet1_BindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton sheet1_BindingNavigatorSaveItem;
        private System.Windows.Forms.DataGridView sheet1_DataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.ToolTip toolTip;
    }
}