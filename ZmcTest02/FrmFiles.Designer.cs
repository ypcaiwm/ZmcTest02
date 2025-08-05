namespace ZmcTest02
{
    partial class FrmFiles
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
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnAddFile = new System.Windows.Forms.Button();
            this.btnEditFile = new System.Windows.Forms.Button();
            this.btnDeleteFile = new System.Windows.Forms.Button();
            this.btnSaveFiles = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dgvFileList = new System.Windows.Forms.DataGridView();
            this.FileName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CreateTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ModifyTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PathCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MarkType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RelatedFile = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFileList)).BeginInit();
            this.SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.btnRefresh);
            this.flowLayoutPanel1.Controls.Add(this.btnAddFile);
            this.flowLayoutPanel1.Controls.Add(this.btnEditFile);
            this.flowLayoutPanel1.Controls.Add(this.btnDeleteFile);
            this.flowLayoutPanel1.Controls.Add(this.btnSaveFiles);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(22, 21);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(1206, 60);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(6, 5);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(138, 35);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "刷新";
            this.btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnAddFile
            // 
            this.btnAddFile.Location = new System.Drawing.Point(156, 5);
            this.btnAddFile.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.btnAddFile.Name = "btnAddFile";
            this.btnAddFile.Size = new System.Drawing.Size(138, 35);
            this.btnAddFile.TabIndex = 2;
            this.btnAddFile.Text = "添加";
            this.btnAddFile.UseVisualStyleBackColor = true;
            this.btnAddFile.Click += new System.EventHandler(this.btnAddFile_Click);
            // 
            // btnEditFile
            // 
            this.btnEditFile.Location = new System.Drawing.Point(306, 5);
            this.btnEditFile.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.btnEditFile.Name = "btnEditFile";
            this.btnEditFile.Size = new System.Drawing.Size(138, 35);
            this.btnEditFile.TabIndex = 3;
            this.btnEditFile.Text = "编辑";
            this.btnEditFile.UseVisualStyleBackColor = true;
            // 
            // btnDeleteFile
            // 
            this.btnDeleteFile.Location = new System.Drawing.Point(456, 5);
            this.btnDeleteFile.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.btnDeleteFile.Name = "btnDeleteFile";
            this.btnDeleteFile.Size = new System.Drawing.Size(138, 35);
            this.btnDeleteFile.TabIndex = 4;
            this.btnDeleteFile.Text = "删除";
            this.btnDeleteFile.UseVisualStyleBackColor = true;
            // 
            // btnSaveFiles
            // 
            this.btnSaveFiles.Location = new System.Drawing.Point(606, 5);
            this.btnSaveFiles.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.btnSaveFiles.Name = "btnSaveFiles";
            this.btnSaveFiles.Size = new System.Drawing.Size(138, 35);
            this.btnSaveFiles.TabIndex = 5;
            this.btnSaveFiles.Text = "保存";
            this.btnSaveFiles.UseVisualStyleBackColor = true;
            this.btnSaveFiles.Click += new System.EventHandler(this.btnSaveFiles_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(22, 94);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 28);
            this.label1.TabIndex = 2;
            this.label1.Text = "查找：";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(114, 91);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(180, 31);
            this.txtSearch.TabIndex = 3;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(308, 91);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(138, 35);
            this.btnSearch.TabIndex = 9;
            this.btnSearch.Text = "搜索";
            this.btnSearch.UseVisualStyleBackColor = true;
            // 
            // dgvFileList
            // 
            this.dgvFileList.AllowUserToAddRows = false;
            this.dgvFileList.AllowUserToDeleteRows = false;
            this.dgvFileList.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvFileList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFileList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.FileName,
            this.CreateTime,
            this.ModifyTime,
            this.PathCount,
            this.MarkType,
            this.RelatedFile});
            this.dgvFileList.Location = new System.Drawing.Point(22, 144);
            this.dgvFileList.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.dgvFileList.Name = "dgvFileList";
            this.dgvFileList.ReadOnly = true;
            this.dgvFileList.RowHeadersWidth = 72;
            this.dgvFileList.RowTemplate.Height = 23;
            this.dgvFileList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFileList.Size = new System.Drawing.Size(1342, 686);
            this.dgvFileList.TabIndex = 10;
            this.dgvFileList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFileList_CellClick);
            // 
            // FileName
            // 
            this.FileName.HeaderText = "文件名";
            this.FileName.MinimumWidth = 9;
            this.FileName.Name = "FileName";
            this.FileName.ReadOnly = true;
            this.FileName.Width = 175;
            // 
            // CreateTime
            // 
            this.CreateTime.HeaderText = "创建时间";
            this.CreateTime.MinimumWidth = 9;
            this.CreateTime.Name = "CreateTime";
            this.CreateTime.ReadOnly = true;
            this.CreateTime.Width = 175;
            // 
            // ModifyTime
            // 
            this.ModifyTime.HeaderText = "修改时间";
            this.ModifyTime.MinimumWidth = 9;
            this.ModifyTime.Name = "ModifyTime";
            this.ModifyTime.ReadOnly = true;
            this.ModifyTime.Width = 175;
            // 
            // PathCount
            // 
            this.PathCount.HeaderText = "路径数";
            this.PathCount.MinimumWidth = 9;
            this.PathCount.Name = "PathCount";
            this.PathCount.ReadOnly = true;
            this.PathCount.Width = 175;
            // 
            // MarkType
            // 
            this.MarkType.HeaderText = "Mark点类型";
            this.MarkType.MinimumWidth = 9;
            this.MarkType.Name = "MarkType";
            this.MarkType.ReadOnly = true;
            this.MarkType.Width = 175;
            // 
            // RelatedFile
            // 
            this.RelatedFile.HeaderText = "关联文件";
            this.RelatedFile.MinimumWidth = 9;
            this.RelatedFile.Name = "RelatedFile";
            this.RelatedFile.ReadOnly = true;
            this.RelatedFile.Width = 175;
            // 
            // FrmFiles
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1386, 850);
            this.Controls.Add(this.dgvFileList);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.btnSearch);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmFiles";
            this.Tag = "FrmFiles";
            this.Text = "FrmFiles";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmFiles_Load);
            this.flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFileList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

       public System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
       public System.Windows.Forms.Button btnRefresh;
       public System.Windows.Forms.Button btnAddFile;
       public System.Windows.Forms.Button btnEditFile;
       public System.Windows.Forms.Button btnDeleteFile;
       public System.Windows.Forms.Label label1;
       public System.Windows.Forms.TextBox txtSearch;
       public System.Windows.Forms.Button btnSearch;
       public System.Windows.Forms.DataGridView dgvFileList;
       public System.Windows.Forms.DataGridViewTextBoxColumn FileName;
       public System.Windows.Forms.DataGridViewTextBoxColumn CreateTime;
       public System.Windows.Forms.DataGridViewTextBoxColumn ModifyTime;
       public System.Windows.Forms.DataGridViewTextBoxColumn PathCount;
       public System.Windows.Forms.DataGridViewTextBoxColumn MarkType;
       public System.Windows.Forms.DataGridViewTextBoxColumn RelatedFile;
       public System.Windows.Forms.Button btnSaveFiles;
    }
}