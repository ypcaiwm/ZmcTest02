namespace ZmcTest02
{
    partial class FrmProgram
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabControl_Main = new System.Windows.Forms.TabControl();
            this.tabPage_Locate = new System.Windows.Forms.TabPage();
            this.comboBox_ZAxis = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_NextPoint = new System.Windows.Forms.Button();
            this.btn_CurrentPoint = new System.Windows.Forms.Button();
            this.btn_PreviousPoint = new System.Windows.Forms.Button();
            this.btn_FirstPoint = new System.Windows.Forms.Button();
            this.tabPage_Offset = new System.Windows.Forms.TabPage();
            this.chkNegativeDirection = new System.Windows.Forms.CheckBox();
            this.rdoAxisZ = new System.Windows.Forms.RadioButton();
            this.rdoAxisY = new System.Windows.Forms.RadioButton();
            this.rdoAxisX = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.txtSingleOffset = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvMotionCommands = new System.Windows.Forms.DataGridView();
            this.RowNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Command = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CoordinateX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CoordinateY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CoordinateZ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ParameterT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SpeedV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ExtraInfo0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnAddFile = new System.Windows.Forms.Button();
            this.btnEditFile = new System.Windows.Forms.Button();
            this.btnDeleteFile = new System.Windows.Forms.Button();
            this.btn_SetDispenseParam = new System.Windows.Forms.Button();
            this.btnrefreshprm = new System.Windows.Forms.Button();
            this.tabControl_Main.SuspendLayout();
            this.tabPage_Locate.SuspendLayout();
            this.tabPage_Offset.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMotionCommands)).BeginInit();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl_Main
            // 
            this.tabControl_Main.Controls.Add(this.tabPage_Locate);
            this.tabControl_Main.Controls.Add(this.tabPage_Offset);
            this.tabControl_Main.Location = new System.Drawing.Point(22, 21);
            this.tabControl_Main.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.tabControl_Main.Name = "tabControl_Main";
            this.tabControl_Main.SelectedIndex = 0;
            this.tabControl_Main.Size = new System.Drawing.Size(719, 189);
            this.tabControl_Main.TabIndex = 0;
            // 
            // tabPage_Locate
            // 
            this.tabPage_Locate.Controls.Add(this.comboBox_ZAxis);
            this.tabPage_Locate.Controls.Add(this.label1);
            this.tabPage_Locate.Controls.Add(this.btn_NextPoint);
            this.tabPage_Locate.Controls.Add(this.btn_CurrentPoint);
            this.tabPage_Locate.Controls.Add(this.btn_PreviousPoint);
            this.tabPage_Locate.Controls.Add(this.btn_FirstPoint);
            this.tabPage_Locate.Location = new System.Drawing.Point(4, 31);
            this.tabPage_Locate.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.tabPage_Locate.Name = "tabPage_Locate";
            this.tabPage_Locate.Padding = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.tabPage_Locate.Size = new System.Drawing.Size(711, 154);
            this.tabPage_Locate.TabIndex = 0;
            this.tabPage_Locate.Text = "定位";
            this.tabPage_Locate.UseVisualStyleBackColor = true;
            // 
            // comboBox_ZAxis
            // 
            this.comboBox_ZAxis.FormattingEnabled = true;
            this.comboBox_ZAxis.Items.AddRange(new object[] {
            "不启用",
            "直接",
            "间接"});
            this.comboBox_ZAxis.Location = new System.Drawing.Point(446, 21);
            this.comboBox_ZAxis.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.comboBox_ZAxis.Name = "comboBox_ZAxis";
            this.comboBox_ZAxis.Size = new System.Drawing.Size(158, 29);
            this.comboBox_ZAxis.TabIndex = 10;
            this.comboBox_ZAxis.Text = "不启用";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(339, 28);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 21);
            this.label1.TabIndex = 9;
            this.label1.Text = "Z 轴定位";
            // 
            // btn_NextPoint
            // 
            this.btn_NextPoint.Location = new System.Drawing.Point(178, 84);
            this.btn_NextPoint.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.btn_NextPoint.Name = "btn_NextPoint";
            this.btn_NextPoint.Size = new System.Drawing.Size(114, 42);
            this.btn_NextPoint.TabIndex = 8;
            this.btn_NextPoint.Text = "下一点";
            this.btn_NextPoint.UseVisualStyleBackColor = true;
            // 
            // btn_CurrentPoint
            // 
            this.btn_CurrentPoint.Location = new System.Drawing.Point(29, 84);
            this.btn_CurrentPoint.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.btn_CurrentPoint.Name = "btn_CurrentPoint";
            this.btn_CurrentPoint.Size = new System.Drawing.Size(114, 42);
            this.btn_CurrentPoint.TabIndex = 7;
            this.btn_CurrentPoint.Text = "当前点";
            this.btn_CurrentPoint.UseVisualStyleBackColor = true;
            // 
            // btn_PreviousPoint
            // 
            this.btn_PreviousPoint.Location = new System.Drawing.Point(178, 18);
            this.btn_PreviousPoint.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.btn_PreviousPoint.Name = "btn_PreviousPoint";
            this.btn_PreviousPoint.Size = new System.Drawing.Size(114, 42);
            this.btn_PreviousPoint.TabIndex = 6;
            this.btn_PreviousPoint.Text = "上一点";
            this.btn_PreviousPoint.UseVisualStyleBackColor = true;
            // 
            // btn_FirstPoint
            // 
            this.btn_FirstPoint.Location = new System.Drawing.Point(29, 18);
            this.btn_FirstPoint.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.btn_FirstPoint.Name = "btn_FirstPoint";
            this.btn_FirstPoint.Size = new System.Drawing.Size(114, 42);
            this.btn_FirstPoint.TabIndex = 5;
            this.btn_FirstPoint.Text = "第一点";
            this.btn_FirstPoint.UseVisualStyleBackColor = true;
            // 
            // tabPage_Offset
            // 
            this.tabPage_Offset.Controls.Add(this.chkNegativeDirection);
            this.tabPage_Offset.Controls.Add(this.rdoAxisZ);
            this.tabPage_Offset.Controls.Add(this.rdoAxisY);
            this.tabPage_Offset.Controls.Add(this.rdoAxisX);
            this.tabPage_Offset.Controls.Add(this.label3);
            this.tabPage_Offset.Controls.Add(this.txtSingleOffset);
            this.tabPage_Offset.Controls.Add(this.label2);
            this.tabPage_Offset.Location = new System.Drawing.Point(4, 31);
            this.tabPage_Offset.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.tabPage_Offset.Name = "tabPage_Offset";
            this.tabPage_Offset.Padding = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.tabPage_Offset.Size = new System.Drawing.Size(711, 154);
            this.tabPage_Offset.TabIndex = 1;
            this.tabPage_Offset.Text = "偏移";
            this.tabPage_Offset.UseVisualStyleBackColor = true;
            // 
            // chkNegativeDirection
            // 
            this.chkNegativeDirection.AutoSize = true;
            this.chkNegativeDirection.Location = new System.Drawing.Point(436, 91);
            this.chkNegativeDirection.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.chkNegativeDirection.Name = "chkNegativeDirection";
            this.chkNegativeDirection.Size = new System.Drawing.Size(162, 25);
            this.chkNegativeDirection.TabIndex = 6;
            this.chkNegativeDirection.Text = "勾选为负方向";
            this.chkNegativeDirection.UseVisualStyleBackColor = true;
            // 
            // rdoAxisZ
            // 
            this.rdoAxisZ.AutoSize = true;
            this.rdoAxisZ.Location = new System.Drawing.Point(238, 30);
            this.rdoAxisZ.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.rdoAxisZ.Name = "rdoAxisZ";
            this.rdoAxisZ.Size = new System.Drawing.Size(46, 25);
            this.rdoAxisZ.TabIndex = 5;
            this.rdoAxisZ.TabStop = true;
            this.rdoAxisZ.Text = "Z";
            this.rdoAxisZ.UseVisualStyleBackColor = true;
            // 
            // rdoAxisY
            // 
            this.rdoAxisY.AutoSize = true;
            this.rdoAxisY.Location = new System.Drawing.Point(143, 30);
            this.rdoAxisY.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.rdoAxisY.Name = "rdoAxisY";
            this.rdoAxisY.Size = new System.Drawing.Size(46, 25);
            this.rdoAxisY.TabIndex = 4;
            this.rdoAxisY.TabStop = true;
            this.rdoAxisY.Text = "Y";
            this.rdoAxisY.UseVisualStyleBackColor = true;
            // 
            // rdoAxisX
            // 
            this.rdoAxisX.AutoSize = true;
            this.rdoAxisX.Location = new System.Drawing.Point(48, 30);
            this.rdoAxisX.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.rdoAxisX.Name = "rdoAxisX";
            this.rdoAxisX.Size = new System.Drawing.Size(46, 25);
            this.rdoAxisX.TabIndex = 3;
            this.rdoAxisX.TabStop = true;
            this.rdoAxisX.Text = "X";
            this.rdoAxisX.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(302, 94);
            this.label3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 21);
            this.label3.TabIndex = 2;
            this.label3.Text = "（mm）";
            // 
            // txtSingleOffset
            // 
            this.txtSingleOffset.Location = new System.Drawing.Point(174, 88);
            this.txtSingleOffset.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.txtSingleOffset.Name = "txtSingleOffset";
            this.txtSingleOffset.Size = new System.Drawing.Size(114, 31);
            this.txtSingleOffset.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(44, 94);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(115, 21);
            this.label2.TabIndex = 0;
            this.label2.Text = "单次偏移量";
            // 
            // dgvMotionCommands
            // 
            this.dgvMotionCommands.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMotionCommands.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.RowNumber,
            this.Command,
            this.CoordinateX,
            this.CoordinateY,
            this.CoordinateZ,
            this.ParameterT,
            this.SpeedV,
            this.ExtraInfo0});
            this.dgvMotionCommands.Location = new System.Drawing.Point(29, 284);
            this.dgvMotionCommands.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.dgvMotionCommands.Name = "dgvMotionCommands";
            this.dgvMotionCommands.RowHeadersWidth = 72;
            this.dgvMotionCommands.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dgvMotionCommands.RowTemplate.Height = 23;
            this.dgvMotionCommands.Size = new System.Drawing.Size(1438, 665);
            this.dgvMotionCommands.TabIndex = 1;
            // 
            // RowNumber
            // 
            this.RowNumber.HeaderText = "行号";
            this.RowNumber.MinimumWidth = 9;
            this.RowNumber.Name = "RowNumber";
            this.RowNumber.Width = 40;
            // 
            // Command
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Command.DefaultCellStyle = dataGridViewCellStyle1;
            this.Command.HeaderText = "命令";
            this.Command.MinimumWidth = 9;
            this.Command.Name = "Command";
            this.Command.Width = 80;
            // 
            // CoordinateX
            // 
            this.CoordinateX.HeaderText = "坐标X";
            this.CoordinateX.MinimumWidth = 9;
            this.CoordinateX.Name = "CoordinateX";
            this.CoordinateX.Width = 70;
            // 
            // CoordinateY
            // 
            this.CoordinateY.HeaderText = "坐标Y";
            this.CoordinateY.MinimumWidth = 9;
            this.CoordinateY.Name = "CoordinateY";
            this.CoordinateY.Width = 70;
            // 
            // CoordinateZ
            // 
            this.CoordinateZ.HeaderText = "坐标Z";
            this.CoordinateZ.MinimumWidth = 9;
            this.CoordinateZ.Name = "CoordinateZ";
            this.CoordinateZ.Width = 70;
            // 
            // ParameterT
            // 
            this.ParameterT.HeaderText = "参数T";
            this.ParameterT.MinimumWidth = 9;
            this.ParameterT.Name = "ParameterT";
            this.ParameterT.Width = 80;
            // 
            // SpeedV
            // 
            this.SpeedV.HeaderText = "速度V";
            this.SpeedV.MinimumWidth = 9;
            this.SpeedV.Name = "SpeedV";
            this.SpeedV.Width = 80;
            // 
            // ExtraInfo0
            // 
            this.ExtraInfo0.HeaderText = "其它0";
            this.ExtraInfo0.MinimumWidth = 9;
            this.ExtraInfo0.Name = "ExtraInfo0";
            this.ExtraInfo0.Width = 80;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.btnRefresh);
            this.flowLayoutPanel1.Controls.Add(this.btnAddFile);
            this.flowLayoutPanel1.Controls.Add(this.btnEditFile);
            this.flowLayoutPanel1.Controls.Add(this.btnDeleteFile);
            this.flowLayoutPanel1.Controls.Add(this.btnrefreshprm);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(29, 220);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(1226, 49);
            this.flowLayoutPanel1.TabIndex = 2;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(6, 5);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(138, 35);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "保存";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnSaveCommands_Click);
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
            this.btnAddFile.Click += new System.EventHandler(this.btnAddCommand_Click);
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
            this.btnDeleteFile.Click += new System.EventHandler(this.btnDeleteCommand_Click);
            // 
            // btn_SetDispenseParam
            // 
            this.btn_SetDispenseParam.BackColor = System.Drawing.Color.PaleGreen;
            this.btn_SetDispenseParam.Location = new System.Drawing.Point(744, 60);
            this.btn_SetDispenseParam.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.btn_SetDispenseParam.Name = "btn_SetDispenseParam";
            this.btn_SetDispenseParam.Size = new System.Drawing.Size(90, 144);
            this.btn_SetDispenseParam.TabIndex = 5;
            this.btn_SetDispenseParam.Text = "设置点胶参数";
            this.btn_SetDispenseParam.UseVisualStyleBackColor = false;
            this.btn_SetDispenseParam.Click += new System.EventHandler(this.btn_SetDispenseParam_Click);
            // 
            // btnrefreshprm
            // 
            this.btnrefreshprm.Location = new System.Drawing.Point(606, 5);
            this.btnrefreshprm.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.btnrefreshprm.Name = "btnrefreshprm";
            this.btnrefreshprm.Size = new System.Drawing.Size(138, 35);
            this.btnrefreshprm.TabIndex = 5;
            this.btnrefreshprm.Text = "刷新";
            this.btnrefreshprm.UseVisualStyleBackColor = true;
            this.btnrefreshprm.Click += new System.EventHandler(this.btnrefreshprm_Click);
            // 
            // FrmProgram
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1613, 1026);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.dgvMotionCommands);
            this.Controls.Add(this.tabControl_Main);
            this.Controls.Add(this.btn_SetDispenseParam);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmProgram";
            this.Tag = "FrmProgram";
            this.Text = "FrmProgram";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmProgram_Load);
            this.tabControl_Main.ResumeLayout(false);
            this.tabPage_Locate.ResumeLayout(false);
            this.tabPage_Locate.PerformLayout();
            this.tabPage_Offset.ResumeLayout(false);
            this.tabPage_Offset.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMotionCommands)).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.TabControl tabControl_Main;
        public System.Windows.Forms.TabPage tabPage_Locate;
        public System.Windows.Forms.TabPage tabPage_Offset;
        public System.Windows.Forms.DataGridView dgvMotionCommands;
        public System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        public System.Windows.Forms.Button btnRefresh;
        public System.Windows.Forms.Button btnAddFile;
        public System.Windows.Forms.Button btnEditFile;
        public System.Windows.Forms.Button btnDeleteFile;
        public System.Windows.Forms.Button btn_SetDispenseParam;
        public System.Windows.Forms.ComboBox comboBox_ZAxis;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Button btn_NextPoint;
        public System.Windows.Forms.Button btn_CurrentPoint;
        public System.Windows.Forms.Button btn_PreviousPoint;
        public System.Windows.Forms.Button btn_FirstPoint;
        public System.Windows.Forms.CheckBox chkNegativeDirection;
        public System.Windows.Forms.RadioButton rdoAxisZ;
        public System.Windows.Forms.RadioButton rdoAxisY;
        public System.Windows.Forms.RadioButton rdoAxisX;
        public System.Windows.Forms.Label label3;
        public System.Windows.Forms.TextBox txtSingleOffset;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.DataGridViewTextBoxColumn RowNumber;
        public System.Windows.Forms.DataGridViewTextBoxColumn Command;
        public System.Windows.Forms.DataGridViewTextBoxColumn CoordinateX;
        public System.Windows.Forms.DataGridViewTextBoxColumn CoordinateY;
        public System.Windows.Forms.DataGridViewTextBoxColumn CoordinateZ;
        public System.Windows.Forms.DataGridViewTextBoxColumn ParameterT;
        public System.Windows.Forms.DataGridViewTextBoxColumn SpeedV;
        public System.Windows.Forms.DataGridViewTextBoxColumn ExtraInfo0;
        public System.Windows.Forms.Button btnrefreshprm;
    }
}