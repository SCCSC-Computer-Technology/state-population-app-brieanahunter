namespace B_Hunter_Lab3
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnExit = new System.Windows.Forms.Button();
            this.pbxHome = new System.Windows.Forms.PictureBox();
            this.pbxRestart = new System.Windows.Forms.PictureBox();
            this.statesDbDataSet = new B_Hunter_Lab3.statesDbDataSet();
            this.sheet1_BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.sheet1_TableAdapter = new B_Hunter_Lab3.statesDbDataSetTableAdapters.Sheet1_TableAdapter();
            this.tableAdapterManager = new B_Hunter_Lab3.statesDbDataSetTableAdapters.TableAdapterManager();
            this.label1 = new System.Windows.Forms.Label();
            this.lblDirections = new System.Windows.Forms.Label();
            this.lblHeading = new System.Windows.Forms.Label();
            this.cbxStates = new System.Windows.Forms.ComboBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pbxSeeStats = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnSeeStats = new System.Windows.Forms.Button();
            this.btnSeeAll = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pbxHome)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxRestart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.statesDbDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sheet1_BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxSeeStats)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.IndianRed;
            this.btnExit.Font = new System.Drawing.Font("Perpetua Titling MT", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(1836, 67);
            this.btnExit.Margin = new System.Windows.Forms.Padding(4);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(156, 54);
            this.btnExit.TabIndex = 0;
            this.btnExit.Text = "E&xit";
            this.toolTip1.SetToolTip(this.btnExit, "Click here to exit");
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // pbxHome
            // 
            this.pbxHome.BackColor = System.Drawing.Color.Transparent;
            this.pbxHome.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pbxHome.BackgroundImage")));
            this.pbxHome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbxHome.Location = new System.Drawing.Point(-90, 900);
            this.pbxHome.Margin = new System.Windows.Forms.Padding(4);
            this.pbxHome.Name = "pbxHome";
            this.pbxHome.Size = new System.Drawing.Size(372, 408);
            this.pbxHome.TabIndex = 1;
            this.pbxHome.TabStop = false;
            // 
            // pbxRestart
            // 
            this.pbxRestart.BackColor = System.Drawing.Color.Transparent;
            this.pbxRestart.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pbxRestart.BackgroundImage")));
            this.pbxRestart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbxRestart.Location = new System.Drawing.Point(1850, 900);
            this.pbxRestart.Margin = new System.Windows.Forms.Padding(4);
            this.pbxRestart.Name = "pbxRestart";
            this.pbxRestart.Size = new System.Drawing.Size(372, 408);
            this.pbxRestart.TabIndex = 2;
            this.pbxRestart.TabStop = false;
            this.toolTip1.SetToolTip(this.pbxRestart, "Click here to reset the selection");
            this.pbxRestart.Click += new System.EventHandler(this.pbxRestart_Click);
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
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1336, 556);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 25);
            this.label1.TabIndex = 4;
            // 
            // lblDirections
            // 
            this.lblDirections.BackColor = System.Drawing.Color.Transparent;
            this.lblDirections.Font = new System.Drawing.Font("PMingLiU-ExtB", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDirections.ForeColor = System.Drawing.Color.IndianRed;
            this.lblDirections.Location = new System.Drawing.Point(1220, 317);
            this.lblDirections.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDirections.Name = "lblDirections";
            this.lblDirections.Size = new System.Drawing.Size(640, 183);
            this.lblDirections.TabIndex = 5;
            this.lblDirections.Text = "Select a state from the dropdown menu below to view its stats.";
            this.lblDirections.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.BackColor = System.Drawing.Color.Transparent;
            this.lblHeading.Font = new System.Drawing.Font("PMingLiU-ExtB", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.IndianRed;
            this.lblHeading.Location = new System.Drawing.Point(838, 88);
            this.lblHeading.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(399, 64);
            this.lblHeading.TabIndex = 6;
            this.lblHeading.Text = "State Statistics";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbxStates
            // 
            this.cbxStates.BackColor = System.Drawing.Color.CornflowerBlue;
            this.cbxStates.Font = new System.Drawing.Font("PMingLiU-ExtB", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxStates.ForeColor = System.Drawing.Color.White;
            this.cbxStates.FormattingEnabled = true;
            this.cbxStates.Location = new System.Drawing.Point(1272, 510);
            this.cbxStates.Margin = new System.Windows.Forms.Padding(6);
            this.cbxStates.Name = "cbxStates";
            this.cbxStates.Size = new System.Drawing.Size(538, 46);
            this.cbxStates.TabIndex = 7;
            this.toolTip1.SetToolTip(this.cbxStates, "Select a state from the dropdown menu");
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(-46, -88);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(6);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(200, 96);
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // pbxSeeStats
            // 
            this.pbxSeeStats.BackColor = System.Drawing.Color.Transparent;
            this.pbxSeeStats.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pbxSeeStats.BackgroundImage")));
            this.pbxSeeStats.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbxSeeStats.Location = new System.Drawing.Point(1036, 287);
            this.pbxSeeStats.Margin = new System.Windows.Forms.Padding(6);
            this.pbxSeeStats.Name = "pbxSeeStats";
            this.pbxSeeStats.Size = new System.Drawing.Size(224, 246);
            this.pbxSeeStats.TabIndex = 9;
            this.pbxSeeStats.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox2.BackgroundImage")));
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox2.Location = new System.Drawing.Point(1826, 287);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(6);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(224, 246);
            this.pictureBox2.TabIndex = 10;
            this.pictureBox2.TabStop = false;
            // 
            // btnSeeStats
            // 
            this.btnSeeStats.BackColor = System.Drawing.Color.IndianRed;
            this.btnSeeStats.Font = new System.Drawing.Font("PMingLiU-ExtB", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSeeStats.ForeColor = System.Drawing.Color.White;
            this.btnSeeStats.Location = new System.Drawing.Point(1495, 674);
            this.btnSeeStats.Margin = new System.Windows.Forms.Padding(6);
            this.btnSeeStats.Name = "btnSeeStats";
            this.btnSeeStats.Size = new System.Drawing.Size(444, 88);
            this.btnSeeStats.TabIndex = 11;
            this.btnSeeStats.Text = "See Statistics for State";
            this.toolTip1.SetToolTip(this.btnSeeStats, "Click here after selecting state from the dropdown menu to see its statistics");
            this.btnSeeStats.UseVisualStyleBackColor = false;
            this.btnSeeStats.Click += new System.EventHandler(this.btnSeeStats_Click);
            // 
            // btnSeeAll
            // 
            this.btnSeeAll.BackColor = System.Drawing.Color.IndianRed;
            this.btnSeeAll.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnSeeAll.Font = new System.Drawing.Font("PMingLiU-ExtB", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSeeAll.ForeColor = System.Drawing.Color.White;
            this.btnSeeAll.Location = new System.Drawing.Point(1024, 674);
            this.btnSeeAll.Margin = new System.Windows.Forms.Padding(6);
            this.btnSeeAll.Name = "btnSeeAll";
            this.btnSeeAll.Size = new System.Drawing.Size(421, 88);
            this.btnSeeAll.TabIndex = 12;
            this.btnSeeAll.Text = "See All Statistics";
            this.toolTip1.SetToolTip(this.btnSeeAll, "Click here to see all state statistics");
            this.btnSeeAll.UseVisualStyleBackColor = false;
            this.btnSeeAll.Click += new System.EventHandler(this.btnSeeAll_Click);
            // 
            // Form1
            // 
            this.AcceptButton = this.btnExit;
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.CancelButton = this.btnSeeAll;
            this.ClientSize = new System.Drawing.Size(2084, 1156);
            this.Controls.Add(this.btnSeeAll);
            this.Controls.Add(this.btnSeeStats);
            this.Controls.Add(this.lblDirections);
            this.Controls.Add(this.cbxStates);
            this.Controls.Add(this.pbxSeeStats);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pbxRestart);
            this.Controls.Add(this.pbxHome);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.pictureBox2);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbxHome)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxRestart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.statesDbDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sheet1_BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxSeeStats)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.PictureBox pbxHome;
        private System.Windows.Forms.PictureBox pbxRestart;
        private statesDbDataSet statesDbDataSet;
        private System.Windows.Forms.BindingSource sheet1_BindingSource;
        private statesDbDataSetTableAdapters.Sheet1_TableAdapter sheet1_TableAdapter;
        private statesDbDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblDirections;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.ComboBox cbxStates;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pbxSeeStats;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button btnSeeStats;
        private System.Windows.Forms.Button btnSeeAll;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}

