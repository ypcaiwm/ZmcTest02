namespace ZmcTest02
{
    partial class FrmParameters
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.WorkParameters = new System.Windows.Forms.TabPage();
            this.btnSaveWorkParam = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chkStandbyZEnabled = new System.Windows.Forms.CheckBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnStandbyPosition = new System.Windows.Forms.Button();
            this.IoParam = new System.Windows.Forms.TabPage();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvInput = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvOutput = new System.Windows.Forms.DataGridView();
            this.btnSaveIoParam = new System.Windows.Forms.Button();
            this.MotorParams = new System.Windows.Forms.TabPage();
            this.btnConnZmotion = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.cbxIpAddr = new System.Windows.Forms.ComboBox();
            this.btnSaveAxisParameters = new System.Windows.Forms.Button();
            this.dgvAxisParameters = new System.Windows.Forms.DataGridView();
            this.ParamName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.XAxis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.YAxis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ZAxis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.MusashiControllerParams = new System.Windows.Forms.TabPage();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnUpload = new System.Windows.Forms.Button();
            this.btnDownload = new System.Windows.Forms.Button();
            this.btnDisconnect = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.cbxBaudRate = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cbxPort = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.input_name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.input_port = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.input_is_valid = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.input_mode = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.input_status = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.output_name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.output_port = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.output_is_valid = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.output_mode = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.output_status = new System.Windows.Forms.DataGridViewButtonColumn();
            this.tabControl1.SuspendLayout();
            this.WorkParameters.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.IoParam.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInput)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOutput)).BeginInit();
            this.MotorParams.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAxisParameters)).BeginInit();
            this.MusashiControllerParams.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.WorkParameters);
            this.tabControl1.Controls.Add(this.IoParam);
            this.tabControl1.Controls.Add(this.MotorParams);
            this.tabControl1.Controls.Add(this.MusashiControllerParams);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tabControl1.ItemSize = new System.Drawing.Size(100, 30);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1033, 534);
            this.tabControl1.TabIndex = 0;
            // 
            // WorkParameters
            // 
            this.WorkParameters.Controls.Add(this.btnSaveWorkParam);
            this.WorkParameters.Controls.Add(this.groupBox1);
            this.WorkParameters.Location = new System.Drawing.Point(4, 34);
            this.WorkParameters.Name = "WorkParameters";
            this.WorkParameters.Padding = new System.Windows.Forms.Padding(3);
            this.WorkParameters.Size = new System.Drawing.Size(1025, 496);
            this.WorkParameters.TabIndex = 3;
            this.WorkParameters.Text = "工作参数";
            this.WorkParameters.UseVisualStyleBackColor = true;
            // 
            // btnSaveWorkParam
            // 
            this.btnSaveWorkParam.Location = new System.Drawing.Point(279, 15);
            this.btnSaveWorkParam.Name = "btnSaveWorkParam";
            this.btnSaveWorkParam.Size = new System.Drawing.Size(75, 23);
            this.btnSaveWorkParam.TabIndex = 1;
            this.btnSaveWorkParam.Text = "保存本页";
            this.btnSaveWorkParam.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chkStandbyZEnabled);
            this.groupBox1.Controls.Add(this.textBox3);
            this.groupBox1.Controls.Add(this.textBox2);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.btnStandbyPosition);
            this.groupBox1.Location = new System.Drawing.Point(16, 95);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(265, 125);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "待机位";
            // 
            // chkStandbyZEnabled
            // 
            this.chkStandbyZEnabled.AutoSize = true;
            this.chkStandbyZEnabled.Location = new System.Drawing.Point(94, 87);
            this.chkStandbyZEnabled.Name = "chkStandbyZEnabled";
            this.chkStandbyZEnabled.Size = new System.Drawing.Size(15, 14);
            this.chkStandbyZEnabled.TabIndex = 7;
            this.chkStandbyZEnabled.UseVisualStyleBackColor = true;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(135, 83);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(100, 23);
            this.textBox3.TabIndex = 6;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(134, 53);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 23);
            this.textBox2.TabIndex = 5;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(135, 23);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 23);
            this.textBox1.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(115, 86);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(14, 14);
            this.label3.TabIndex = 3;
            this.label3.Text = "Z";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(115, 57);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(14, 14);
            this.label2.TabIndex = 2;
            this.label2.Text = "Y";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(115, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(14, 14);
            this.label1.TabIndex = 1;
            this.label1.Text = "X";
            // 
            // btnStandbyPosition
            // 
            this.btnStandbyPosition.Location = new System.Drawing.Point(6, 53);
            this.btnStandbyPosition.Name = "btnStandbyPosition";
            this.btnStandbyPosition.Size = new System.Drawing.Size(75, 23);
            this.btnStandbyPosition.TabIndex = 0;
            this.btnStandbyPosition.Text = "待机位置";
            this.btnStandbyPosition.UseVisualStyleBackColor = true;
            // 
            // IoParam
            // 
            this.IoParam.AutoScroll = true;
            this.IoParam.Controls.Add(this.tabControl2);
            this.IoParam.Controls.Add(this.btnSaveIoParam);
            this.IoParam.Location = new System.Drawing.Point(4, 34);
            this.IoParam.Name = "IoParam";
            this.IoParam.Padding = new System.Windows.Forms.Padding(3);
            this.IoParam.Size = new System.Drawing.Size(1025, 496);
            this.IoParam.TabIndex = 0;
            this.IoParam.Text = "IO参数";
            this.IoParam.UseVisualStyleBackColor = true;
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.tabPage1);
            this.tabControl2.Controls.Add(this.tabPage2);
            this.tabControl2.Location = new System.Drawing.Point(5, 55);
            this.tabControl2.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(638, 328);
            this.tabControl2.TabIndex = 2;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dgvInput);
            this.tabPage1.Location = new System.Drawing.Point(4, 24);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage1.Size = new System.Drawing.Size(630, 300);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "输入信号页面";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvInput
            // 
            this.dgvInput.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInput.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInput.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.input_name,
            this.input_port,
            this.input_is_valid,
            this.input_mode,
            this.input_status});
            this.dgvInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvInput.Location = new System.Drawing.Point(2, 2);
            this.dgvInput.Name = "dgvInput";
            this.dgvInput.RowHeadersWidth = 72;
            this.dgvInput.RowTemplate.Height = 23;
            this.dgvInput.Size = new System.Drawing.Size(626, 296);
            this.dgvInput.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgvOutput);
            this.tabPage2.Location = new System.Drawing.Point(4, 24);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage2.Size = new System.Drawing.Size(630, 300);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "输出信号页面";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvOutput
            // 
            this.dgvOutput.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOutput.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOutput.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.output_name,
            this.output_port,
            this.output_is_valid,
            this.output_mode,
            this.output_status});
            this.dgvOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOutput.Location = new System.Drawing.Point(2, 2);
            this.dgvOutput.Name = "dgvOutput";
            this.dgvOutput.RowHeadersWidth = 72;
            this.dgvOutput.Size = new System.Drawing.Size(626, 296);
            this.dgvOutput.TabIndex = 1;
            // 
            // btnSaveIoParam
            // 
            this.btnSaveIoParam.Location = new System.Drawing.Point(347, 7);
            this.btnSaveIoParam.Name = "btnSaveIoParam";
            this.btnSaveIoParam.Size = new System.Drawing.Size(75, 23);
            this.btnSaveIoParam.TabIndex = 0;
            this.btnSaveIoParam.Text = "保存本页";
            this.btnSaveIoParam.UseVisualStyleBackColor = true;
            this.btnSaveIoParam.Click += new System.EventHandler(this.btnSaveIoParam_Click);
            // 
            // MotorParams
            // 
            this.MotorParams.Controls.Add(this.btnConnZmotion);
            this.MotorParams.Controls.Add(this.label6);
            this.MotorParams.Controls.Add(this.cbxIpAddr);
            this.MotorParams.Controls.Add(this.btnSaveAxisParameters);
            this.MotorParams.Controls.Add(this.dgvAxisParameters);
            this.MotorParams.Location = new System.Drawing.Point(4, 34);
            this.MotorParams.Name = "MotorParams";
            this.MotorParams.Padding = new System.Windows.Forms.Padding(3);
            this.MotorParams.Size = new System.Drawing.Size(1025, 496);
            this.MotorParams.TabIndex = 1;
            this.MotorParams.Text = "马达参数";
            this.MotorParams.UseVisualStyleBackColor = true;
            // 
            // btnConnZmotion
            // 
            this.btnConnZmotion.Location = new System.Drawing.Point(176, 22);
            this.btnConnZmotion.Name = "btnConnZmotion";
            this.btnConnZmotion.Size = new System.Drawing.Size(75, 23);
            this.btnConnZmotion.TabIndex = 4;
            this.btnConnZmotion.Text = "连接";
            this.btnConnZmotion.UseVisualStyleBackColor = true;
            this.btnConnZmotion.Click += new System.EventHandler(this.btnConnZmotion_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 26);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(21, 14);
            this.label6.TabIndex = 3;
            this.label6.Text = "IP";
            // 
            // cbxIpAddr
            // 
            this.cbxIpAddr.FormattingEnabled = true;
            this.cbxIpAddr.Location = new System.Drawing.Point(39, 23);
            this.cbxIpAddr.Name = "cbxIpAddr";
            this.cbxIpAddr.Size = new System.Drawing.Size(131, 22);
            this.cbxIpAddr.TabIndex = 2;
            // 
            // btnSaveAxisParameters
            // 
            this.btnSaveAxisParameters.Location = new System.Drawing.Point(333, 6);
            this.btnSaveAxisParameters.Name = "btnSaveAxisParameters";
            this.btnSaveAxisParameters.Size = new System.Drawing.Size(75, 23);
            this.btnSaveAxisParameters.TabIndex = 1;
            this.btnSaveAxisParameters.Text = "保存本页";
            this.btnSaveAxisParameters.UseVisualStyleBackColor = true;
            this.btnSaveAxisParameters.Click += new System.EventHandler(this.btnSaveAxisParameters_Click);
            // 
            // dgvAxisParameters
            // 
            this.dgvAxisParameters.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAxisParameters.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ParamName,
            this.XAxis,
            this.YAxis,
            this.ZAxis});
            this.dgvAxisParameters.Location = new System.Drawing.Point(6, 62);
            this.dgvAxisParameters.Name = "dgvAxisParameters";
            this.dgvAxisParameters.RowHeadersWidth = 72;
            this.dgvAxisParameters.RowTemplate.Height = 23;
            this.dgvAxisParameters.Size = new System.Drawing.Size(736, 511);
            this.dgvAxisParameters.TabIndex = 0;
            // 
            // ParamName
            // 
            this.ParamName.HeaderText = "参数名称";
            this.ParamName.MinimumWidth = 9;
            this.ParamName.Name = "ParamName";
            this.ParamName.Width = 175;
            // 
            // XAxis
            // 
            this.XAxis.HeaderText = "X轴参数";
            this.XAxis.MinimumWidth = 9;
            this.XAxis.Name = "XAxis";
            this.XAxis.Width = 175;
            // 
            // YAxis
            // 
            this.YAxis.HeaderText = "Y轴参数";
            this.YAxis.MinimumWidth = 9;
            this.YAxis.Name = "YAxis";
            this.YAxis.Width = 175;
            // 
            // ZAxis
            // 
            this.ZAxis.HeaderText = "Z轴参数";
            this.ZAxis.MinimumWidth = 9;
            this.ZAxis.Name = "ZAxis";
            this.ZAxis.Width = 175;
            // 
            // MusashiControllerParams
            // 
            this.MusashiControllerParams.Controls.Add(this.groupBox2);
            this.MusashiControllerParams.Location = new System.Drawing.Point(4, 34);
            this.MusashiControllerParams.Name = "MusashiControllerParams";
            this.MusashiControllerParams.Padding = new System.Windows.Forms.Padding(3);
            this.MusashiControllerParams.Size = new System.Drawing.Size(1025, 496);
            this.MusashiControllerParams.TabIndex = 2;
            this.MusashiControllerParams.Text = "武藏控制器";
            this.MusashiControllerParams.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnUpload);
            this.groupBox2.Controls.Add(this.btnDownload);
            this.groupBox2.Controls.Add(this.btnDisconnect);
            this.groupBox2.Controls.Add(this.btnConnect);
            this.groupBox2.Controls.Add(this.cbxBaudRate);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.cbxPort);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Location = new System.Drawing.Point(10, 6);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1009, 132);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "串口设置";
            // 
            // btnUpload
            // 
            this.btnUpload.Location = new System.Drawing.Point(525, 94);
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.Size = new System.Drawing.Size(75, 23);
            this.btnUpload.TabIndex = 7;
            this.btnUpload.Text = "上载\t";
            this.btnUpload.UseVisualStyleBackColor = true;
            // 
            // btnDownload
            // 
            this.btnDownload.Location = new System.Drawing.Point(430, 94);
            this.btnDownload.Name = "btnDownload";
            this.btnDownload.Size = new System.Drawing.Size(75, 23);
            this.btnDownload.TabIndex = 6;
            this.btnDownload.Text = "下载";
            this.btnDownload.UseVisualStyleBackColor = true;
            // 
            // btnDisconnect
            // 
            this.btnDisconnect.Location = new System.Drawing.Point(525, 47);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new System.Drawing.Size(75, 23);
            this.btnDisconnect.TabIndex = 5;
            this.btnDisconnect.Text = "断开";
            this.btnDisconnect.UseVisualStyleBackColor = true;
            this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(430, 47);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(75, 23);
            this.btnConnect.TabIndex = 4;
            this.btnConnect.Text = "连接";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // cbxBaudRate
            // 
            this.cbxBaudRate.FormattingEnabled = true;
            this.cbxBaudRate.Items.AddRange(new object[] {
            "57600"});
            this.cbxBaudRate.Location = new System.Drawing.Point(278, 48);
            this.cbxBaudRate.Name = "cbxBaudRate";
            this.cbxBaudRate.Size = new System.Drawing.Size(121, 22);
            this.cbxBaudRate.TabIndex = 3;
            this.cbxBaudRate.Text = "57600";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(227, 52);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 14);
            this.label5.TabIndex = 2;
            this.label5.Text = "波特率";
            // 
            // cbxPort
            // 
            this.cbxPort.FormattingEnabled = true;
            this.cbxPort.Location = new System.Drawing.Point(81, 48);
            this.cbxPort.Name = "cbxPort";
            this.cbxPort.Size = new System.Drawing.Size(121, 22);
            this.cbxPort.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(27, 52);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 14);
            this.label4.TabIndex = 0;
            this.label4.Text = "串口号";
            // 
            // input_name
            // 
            this.input_name.HeaderText = "输入信号名称";
            this.input_name.MinimumWidth = 9;
            this.input_name.Name = "input_name";
            // 
            // input_port
            // 
            this.input_port.HeaderText = "端口\t";
            this.input_port.MinimumWidth = 9;
            this.input_port.Name = "input_port";
            this.input_port.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // input_is_valid
            // 
            this.input_is_valid.HeaderText = "有效";
            this.input_is_valid.MinimumWidth = 9;
            this.input_is_valid.Name = "input_is_valid";
            // 
            // input_mode
            // 
            this.input_mode.HeaderText = "模式";
            this.input_mode.MinimumWidth = 9;
            this.input_mode.Name = "input_mode";
            this.input_mode.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // input_status
            // 
            this.input_status.HeaderText = "状态";
            this.input_status.MinimumWidth = 9;
            this.input_status.Name = "input_status";
            this.input_status.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.input_status.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // output_name
            // 
            this.output_name.HeaderText = "输出信号名称";
            this.output_name.MinimumWidth = 9;
            this.output_name.Name = "output_name";
            // 
            // output_port
            // 
            this.output_port.HeaderText = "端口";
            this.output_port.MinimumWidth = 9;
            this.output_port.Name = "output_port";
            this.output_port.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // output_is_valid
            // 
            this.output_is_valid.HeaderText = "有效";
            this.output_is_valid.MinimumWidth = 9;
            this.output_is_valid.Name = "output_is_valid";
            this.output_is_valid.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.output_is_valid.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // output_mode
            // 
            this.output_mode.HeaderText = "模式";
            this.output_mode.MinimumWidth = 9;
            this.output_mode.Name = "output_mode";
            this.output_mode.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.output_mode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // output_status
            // 
            this.output_status.HeaderText = "状态";
            this.output_status.MinimumWidth = 9;
            this.output_status.Name = "output_status";
            this.output_status.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.output_status.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // FrmParameters
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1033, 534);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FrmParameters";
            this.Tag = "FrmParameters";
            this.Text = "FrmParameters";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmParameters_Load);
            this.tabControl1.ResumeLayout(false);
            this.WorkParameters.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.IoParam.ResumeLayout(false);
            this.tabControl2.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInput)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOutput)).EndInit();
            this.MotorParams.ResumeLayout(false);
            this.MotorParams.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAxisParameters)).EndInit();
            this.MusashiControllerParams.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.TabControl tabControl1;
        public System.Windows.Forms.TabPage IoParam;
        public System.Windows.Forms.TabPage MotorParams;
        public System.Windows.Forms.TabPage MusashiControllerParams;
        public System.Windows.Forms.TabPage WorkParameters;
        public System.Windows.Forms.GroupBox groupBox1;
        public System.Windows.Forms.TextBox textBox3;
        public System.Windows.Forms.TextBox textBox2;
        public System.Windows.Forms.TextBox textBox1;
        public System.Windows.Forms.Label label3;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Button btnStandbyPosition;
        public System.Windows.Forms.CheckBox chkStandbyZEnabled;
        public System.Windows.Forms.Button btnSaveIoParam;
        public System.Windows.Forms.DataGridView dgvInput;
        public System.Windows.Forms.DataGridView dgvOutput;
        public System.Windows.Forms.Button btnSaveAxisParameters;
        public System.Windows.Forms.DataGridView dgvAxisParameters;
        public System.Windows.Forms.DataGridViewTextBoxColumn ParamName;
        public System.Windows.Forms.DataGridViewTextBoxColumn XAxis;
        public System.Windows.Forms.DataGridViewTextBoxColumn YAxis;
        public System.Windows.Forms.DataGridViewTextBoxColumn ZAxis;
        public System.Windows.Forms.GroupBox groupBox2;
        public System.Windows.Forms.ComboBox cbxBaudRate;
        public System.Windows.Forms.Label label5;
        public System.Windows.Forms.ComboBox cbxPort;
        public System.Windows.Forms.Label label4;
        public System.Windows.Forms.Button btnDisconnect;
        public System.Windows.Forms.Button btnConnect;
        public System.Windows.Forms.Button btnUpload;
        public System.Windows.Forms.Button btnDownload;
        public System.Windows.Forms.Button btnConnZmotion;
        public System.Windows.Forms.Label label6;
        public System.Windows.Forms.ComboBox cbxIpAddr;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        public System.Windows.Forms.Button btnSaveWorkParam;
        private System.Windows.Forms.DataGridViewTextBoxColumn input_name;
        private System.Windows.Forms.DataGridViewTextBoxColumn input_port;
        private System.Windows.Forms.DataGridViewCheckBoxColumn input_is_valid;
        private System.Windows.Forms.DataGridViewComboBoxColumn input_mode;
        private System.Windows.Forms.DataGridViewCheckBoxColumn input_status;
        private System.Windows.Forms.DataGridViewTextBoxColumn output_name;
        private System.Windows.Forms.DataGridViewTextBoxColumn output_port;
        private System.Windows.Forms.DataGridViewCheckBoxColumn output_is_valid;
        private System.Windows.Forms.DataGridViewComboBoxColumn output_mode;
        private System.Windows.Forms.DataGridViewButtonColumn output_status;
    }
}