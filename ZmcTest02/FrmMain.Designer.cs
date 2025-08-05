using System;

namespace ZmcTest02
{
    partial class FrmMain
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.btnOpenDis = new System.Windows.Forms.Button();
            this.listBoxLog = new System.Windows.Forms.ListBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btnZSub = new System.Windows.Forms.Button();
            this.btnZAdd = new System.Windows.Forms.Button();
            this.btnXAdd = new System.Windows.Forms.Button();
            this.btnXSub = new System.Windows.Forms.Button();
            this.btnYSub = new System.Windows.Forms.Button();
            this.btnYAdd = new System.Windows.Forms.Button();
            this.btnStandby = new System.Windows.Forms.Button();
            this.btnGoHome = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.labelUserCount = new System.Windows.Forms.Label();
            this.labelZStatu = new System.Windows.Forms.Label();
            this.labelYStatu = new System.Windows.Forms.Label();
            this.labelXStatu = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtConnStatus = new System.Windows.Forms.Label();
            this.btnReConn = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnFiles = new System.Windows.Forms.Button();
            this.btnProgram = new System.Windows.Forms.Button();
            this.btnParameters = new System.Windows.Forms.Button();
            this.btnImage = new System.Windows.Forms.Button();
            this.btnProduction = new System.Windows.Forms.Button();
            this.btnTest = new System.Windows.Forms.Button();
            this.btnCalibration = new System.Windows.Forms.Button();
            this.btnSystem = new System.Windows.Forms.Button();
            this.updateTimer = new System.Windows.Forms.Timer(this.components);
            this.musashiTimer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.btnOpenDis);
            this.splitContainer1.Panel1.Controls.Add(this.listBoxLog);
            this.splitContainer1.Panel1.Controls.Add(this.groupBox4);
            this.splitContainer1.Panel1.Controls.Add(this.btnStandby);
            this.splitContainer1.Panel1.Controls.Add(this.btnGoHome);
            this.splitContainer1.Panel1.Controls.Add(this.groupBox2);
            this.splitContainer1.Panel1.Controls.Add(this.groupBox1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.panel1);
            this.splitContainer1.Panel2.Controls.Add(this.flowLayoutPanel1);
            this.splitContainer1.Size = new System.Drawing.Size(1276, 713);
            this.splitContainer1.SplitterDistance = 350;
            this.splitContainer1.SplitterWidth = 3;
            this.splitContainer1.TabIndex = 0;
            // 
            // btnOpenDis
            // 
            this.btnOpenDis.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnOpenDis.Location = new System.Drawing.Point(263, 501);
            this.btnOpenDis.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnOpenDis.Name = "btnOpenDis";
            this.btnOpenDis.Size = new System.Drawing.Size(73, 29);
            this.btnOpenDis.TabIndex = 7;
            this.btnOpenDis.Text = "胶阀";
            this.btnOpenDis.UseVisualStyleBackColor = true;
            this.btnOpenDis.Click += new System.EventHandler(this.btnOpenDis_Click);
            // 
            // listBoxLog
            // 
            this.listBoxLog.FormattingEnabled = true;
            this.listBoxLog.ItemHeight = 17;
            this.listBoxLog.Location = new System.Drawing.Point(12, 80);
            this.listBoxLog.Name = "listBoxLog";
            this.listBoxLog.Size = new System.Drawing.Size(324, 276);
            this.listBoxLog.TabIndex = 6;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btnZSub);
            this.groupBox4.Controls.Add(this.btnZAdd);
            this.groupBox4.Controls.Add(this.btnXAdd);
            this.groupBox4.Controls.Add(this.btnXSub);
            this.groupBox4.Controls.Add(this.btnYSub);
            this.groupBox4.Controls.Add(this.btnYAdd);
            this.groupBox4.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox4.Location = new System.Drawing.Point(12, 559);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox4.Size = new System.Drawing.Size(325, 143);
            this.groupBox4.TabIndex = 4;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "坐标教导";
            // 
            // btnZSub
            // 
            this.btnZSub.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnZSub.Location = new System.Drawing.Point(234, 77);
            this.btnZSub.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnZSub.Name = "btnZSub";
            this.btnZSub.Size = new System.Drawing.Size(53, 53);
            this.btnZSub.TabIndex = 7;
            this.btnZSub.Tag = "2,-1";
            this.btnZSub.Text = "Z↓";
            this.btnZSub.UseVisualStyleBackColor = true;
            this.btnZSub.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Common_MouseDown);
            this.btnZSub.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Common_MouseUp);
            // 
            // btnZAdd
            // 
            this.btnZAdd.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnZAdd.Location = new System.Drawing.Point(234, 13);
            this.btnZAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnZAdd.Name = "btnZAdd";
            this.btnZAdd.Size = new System.Drawing.Size(53, 53);
            this.btnZAdd.TabIndex = 6;
            this.btnZAdd.Tag = "2,1";
            this.btnZAdd.Text = "Z↑";
            this.btnZAdd.UseVisualStyleBackColor = true;
            this.btnZAdd.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Common_MouseDown);
            this.btnZAdd.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Common_MouseUp);
            // 
            // btnXAdd
            // 
            this.btnXAdd.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnXAdd.Location = new System.Drawing.Point(169, 77);
            this.btnXAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnXAdd.Name = "btnXAdd";
            this.btnXAdd.Size = new System.Drawing.Size(53, 53);
            this.btnXAdd.TabIndex = 5;
            this.btnXAdd.Tag = "0,1";
            this.btnXAdd.Text = "X→";
            this.btnXAdd.UseVisualStyleBackColor = true;
            this.btnXAdd.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Common_MouseDown);
            this.btnXAdd.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Common_MouseUp);
            // 
            // btnXSub
            // 
            this.btnXSub.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnXSub.Location = new System.Drawing.Point(41, 77);
            this.btnXSub.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnXSub.Name = "btnXSub";
            this.btnXSub.Size = new System.Drawing.Size(53, 53);
            this.btnXSub.TabIndex = 4;
            this.btnXSub.Tag = "0,-1";
            this.btnXSub.Text = "←X";
            this.btnXSub.UseVisualStyleBackColor = true;
            this.btnXSub.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Common_MouseDown);
            this.btnXSub.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Common_MouseUp);
            // 
            // btnYSub
            // 
            this.btnYSub.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnYSub.Location = new System.Drawing.Point(105, 77);
            this.btnYSub.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnYSub.Name = "btnYSub";
            this.btnYSub.Size = new System.Drawing.Size(53, 53);
            this.btnYSub.TabIndex = 3;
            this.btnYSub.Tag = "1,-1";
            this.btnYSub.Text = "Y↓";
            this.btnYSub.UseVisualStyleBackColor = true;
            this.btnYSub.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Common_MouseDown);
            this.btnYSub.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Common_MouseUp);
            // 
            // btnYAdd
            // 
            this.btnYAdd.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnYAdd.Location = new System.Drawing.Point(105, 13);
            this.btnYAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnYAdd.Name = "btnYAdd";
            this.btnYAdd.Size = new System.Drawing.Size(53, 53);
            this.btnYAdd.TabIndex = 2;
            this.btnYAdd.Tag = "1,1";
            this.btnYAdd.Text = "Y↑";
            this.btnYAdd.UseVisualStyleBackColor = true;
            this.btnYAdd.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Common_MouseDown);
            this.btnYAdd.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Common_MouseUp);
            // 
            // btnStandby
            // 
            this.btnStandby.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnStandby.Location = new System.Drawing.Point(263, 415);
            this.btnStandby.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnStandby.Name = "btnStandby";
            this.btnStandby.Size = new System.Drawing.Size(73, 29);
            this.btnStandby.TabIndex = 5;
            this.btnStandby.Text = "待机位";
            this.btnStandby.UseVisualStyleBackColor = true;
            // 
            // btnGoHome
            // 
            this.btnGoHome.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnGoHome.Location = new System.Drawing.Point(12, 415);
            this.btnGoHome.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnGoHome.Name = "btnGoHome";
            this.btnGoHome.Size = new System.Drawing.Size(73, 29);
            this.btnGoHome.TabIndex = 2;
            this.btnGoHome.Text = "机器复位";
            this.btnGoHome.UseVisualStyleBackColor = true;
            this.btnGoHome.Click += new System.EventHandler(this.btnGoHome_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.labelUserCount);
            this.groupBox2.Controls.Add(this.labelZStatu);
            this.groupBox2.Controls.Add(this.labelYStatu);
            this.groupBox2.Controls.Add(this.labelXStatu);
            this.groupBox2.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox2.Location = new System.Drawing.Point(94, 409);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox2.Size = new System.Drawing.Size(157, 147);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "机器状态信息";
            // 
            // labelUserCount
            // 
            this.labelUserCount.AutoSize = true;
            this.labelUserCount.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelUserCount.ForeColor = System.Drawing.Color.Black;
            this.labelUserCount.Location = new System.Drawing.Point(5, 98);
            this.labelUserCount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelUserCount.Name = "labelUserCount";
            this.labelUserCount.Size = new System.Drawing.Size(75, 17);
            this.labelUserCount.TabIndex = 3;
            this.labelUserCount.Text = "点胶次数：0";
            // 
            // labelZStatu
            // 
            this.labelZStatu.AutoSize = true;
            this.labelZStatu.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelZStatu.ForeColor = System.Drawing.Color.Black;
            this.labelZStatu.Location = new System.Drawing.Point(5, 73);
            this.labelZStatu.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelZStatu.Name = "labelZStatu";
            this.labelZStatu.Size = new System.Drawing.Size(87, 17);
            this.labelZStatu.TabIndex = 2;
            this.labelZStatu.Text = "[停止] Z：0.00";
            // 
            // labelYStatu
            // 
            this.labelYStatu.AutoSize = true;
            this.labelYStatu.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelYStatu.ForeColor = System.Drawing.Color.Black;
            this.labelYStatu.Location = new System.Drawing.Point(4, 47);
            this.labelYStatu.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelYStatu.Name = "labelYStatu";
            this.labelYStatu.Size = new System.Drawing.Size(87, 17);
            this.labelYStatu.TabIndex = 1;
            this.labelYStatu.Text = "[停止] Y：0.00";
            // 
            // labelXStatu
            // 
            this.labelXStatu.AutoSize = true;
            this.labelXStatu.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelXStatu.ForeColor = System.Drawing.Color.Black;
            this.labelXStatu.Location = new System.Drawing.Point(4, 21);
            this.labelXStatu.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelXStatu.Name = "labelXStatu";
            this.labelXStatu.Size = new System.Drawing.Size(88, 17);
            this.labelXStatu.TabIndex = 0;
            this.labelXStatu.Text = "[停止] X：0.00";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtConnStatus);
            this.groupBox1.Controls.Add(this.btnReConn);
            this.groupBox1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox1.Location = new System.Drawing.Point(11, 11);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Size = new System.Drawing.Size(325, 63);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "设备信息";
            // 
            // txtConnStatus
            // 
            this.txtConnStatus.AutoSize = true;
            this.txtConnStatus.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtConnStatus.Location = new System.Drawing.Point(11, 27);
            this.txtConnStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.txtConnStatus.Name = "txtConnStatus";
            this.txtConnStatus.Size = new System.Drawing.Size(104, 17);
            this.txtConnStatus.TabIndex = 1;
            this.txtConnStatus.Text = "连接状态：未连接";
            // 
            // btnReConn
            // 
            this.btnReConn.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnReConn.Location = new System.Drawing.Point(245, 20);
            this.btnReConn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnReConn.Name = "btnReConn";
            this.btnReConn.Size = new System.Drawing.Size(73, 29);
            this.btnReConn.TabIndex = 0;
            this.btnReConn.Text = "重新连接";
            this.btnReConn.UseVisualStyleBackColor = true;
            this.btnReConn.Click += new System.EventHandler(this.btnReConn_Click);
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 97);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(923, 616);
            this.panel1.TabIndex = 1;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.btnFiles);
            this.flowLayoutPanel1.Controls.Add(this.btnProgram);
            this.flowLayoutPanel1.Controls.Add(this.btnParameters);
            this.flowLayoutPanel1.Controls.Add(this.btnImage);
            this.flowLayoutPanel1.Controls.Add(this.btnProduction);
            this.flowLayoutPanel1.Controls.Add(this.btnTest);
            this.flowLayoutPanel1.Controls.Add(this.btnCalibration);
            this.flowLayoutPanel1.Controls.Add(this.btnSystem);
            this.flowLayoutPanel1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.flowLayoutPanel1.Location = new System.Drawing.Point(10, 11);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(711, 83);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // btnFiles
            // 
            this.btnFiles.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnFiles.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnFiles.Location = new System.Drawing.Point(2, 2);
            this.btnFiles.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnFiles.Name = "btnFiles";
            this.btnFiles.Size = new System.Drawing.Size(149, 35);
            this.btnFiles.TabIndex = 0;
            this.btnFiles.Tag = "FrmFiles";
            this.btnFiles.Text = "文件";
            this.btnFiles.UseVisualStyleBackColor = true;
            this.btnFiles.Click += new System.EventHandler(this.btnFiles_Click);
            // 
            // btnProgram
            // 
            this.btnProgram.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnProgram.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnProgram.Location = new System.Drawing.Point(155, 2);
            this.btnProgram.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnProgram.Name = "btnProgram";
            this.btnProgram.Size = new System.Drawing.Size(149, 35);
            this.btnProgram.TabIndex = 1;
            this.btnProgram.Tag = "FrmProgram";
            this.btnProgram.Text = "编程";
            this.btnProgram.UseVisualStyleBackColor = true;
            this.btnProgram.Click += new System.EventHandler(this.btnProgram_Click);
            // 
            // btnParameters
            // 
            this.btnParameters.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnParameters.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnParameters.Location = new System.Drawing.Point(308, 2);
            this.btnParameters.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnParameters.Name = "btnParameters";
            this.btnParameters.Size = new System.Drawing.Size(149, 35);
            this.btnParameters.TabIndex = 2;
            this.btnParameters.Tag = "FrmParameters";
            this.btnParameters.Text = "参数";
            this.btnParameters.UseVisualStyleBackColor = true;
            this.btnParameters.Click += new System.EventHandler(this.btnParameters_Click);
            // 
            // btnImage
            // 
            this.btnImage.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnImage.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnImage.Location = new System.Drawing.Point(461, 2);
            this.btnImage.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnImage.Name = "btnImage";
            this.btnImage.Size = new System.Drawing.Size(149, 35);
            this.btnImage.TabIndex = 3;
            this.btnImage.Tag = "FrmImage";
            this.btnImage.Text = "图像";
            this.btnImage.UseVisualStyleBackColor = true;
            this.btnImage.Click += new System.EventHandler(this.btnImage_Click);
            // 
            // btnProduction
            // 
            this.btnProduction.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnProduction.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnProduction.Location = new System.Drawing.Point(2, 41);
            this.btnProduction.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnProduction.Name = "btnProduction";
            this.btnProduction.Size = new System.Drawing.Size(149, 35);
            this.btnProduction.TabIndex = 4;
            this.btnProduction.Tag = "FrmProduction";
            this.btnProduction.Text = "生产";
            this.btnProduction.UseVisualStyleBackColor = true;
            this.btnProduction.Click += new System.EventHandler(this.btnProduction_Click);
            // 
            // btnTest
            // 
            this.btnTest.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnTest.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnTest.Location = new System.Drawing.Point(155, 41);
            this.btnTest.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(149, 35);
            this.btnTest.TabIndex = 5;
            this.btnTest.Tag = "FrmTest";
            this.btnTest.Text = "测试";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            // 
            // btnCalibration
            // 
            this.btnCalibration.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCalibration.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnCalibration.Location = new System.Drawing.Point(308, 41);
            this.btnCalibration.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCalibration.Name = "btnCalibration";
            this.btnCalibration.Size = new System.Drawing.Size(149, 35);
            this.btnCalibration.TabIndex = 6;
            this.btnCalibration.Tag = "FrmCalibration";
            this.btnCalibration.Text = "标定";
            this.btnCalibration.UseVisualStyleBackColor = true;
            this.btnCalibration.Click += new System.EventHandler(this.btnCalibration_Click);
            // 
            // btnSystem
            // 
            this.btnSystem.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSystem.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSystem.Location = new System.Drawing.Point(461, 41);
            this.btnSystem.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSystem.Name = "btnSystem";
            this.btnSystem.Size = new System.Drawing.Size(149, 35);
            this.btnSystem.TabIndex = 7;
            this.btnSystem.Tag = "FrmSystem";
            this.btnSystem.Text = "系统";
            this.btnSystem.UseVisualStyleBackColor = true;
            this.btnSystem.Click += new System.EventHandler(this.btnSystem_Click);
            // 
            // updateTimer
            // 
            this.updateTimer.Interval = 200;
            this.updateTimer.Tick += new System.EventHandler(this.updateTimer_Tick);
            // 
            // musashiTimer
            // 
            this.musashiTimer.Interval = 500;
            this.musashiTimer.Tick += new System.EventHandler(this.musashiTimer_Tick);
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1276, 713);
            this.Controls.Add(this.splitContainer1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.IsMdiContainer = true;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FrmMain";
            this.Text = "点胶机";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmMain_FormClosing);
            this.Load += new System.EventHandler(this.FrmMain_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }


        #endregion

        public System.Windows.Forms.SplitContainer splitContainer1;
        public System.Windows.Forms.GroupBox groupBox1;
        public System.Windows.Forms.Label txtConnStatus;
        public System.Windows.Forms.Button btnReConn;
        public System.Windows.Forms.GroupBox groupBox2;
        public System.Windows.Forms.Label labelZStatu;
        public System.Windows.Forms.Label labelYStatu;
        public System.Windows.Forms.Label labelXStatu;
        public System.Windows.Forms.Button btnStandby;
        public System.Windows.Forms.Button btnGoHome;
        public System.Windows.Forms.GroupBox groupBox4;
        public System.Windows.Forms.Button btnZSub;
        public System.Windows.Forms.Button btnZAdd;
        public System.Windows.Forms.Button btnXAdd;
        public System.Windows.Forms.Button btnXSub;
        public System.Windows.Forms.Button btnYSub;
        public System.Windows.Forms.Button btnYAdd;
        public System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        public System.Windows.Forms.Button btnFiles;
        public System.Windows.Forms.Button btnProgram;
        public System.Windows.Forms.Button btnParameters;
        public System.Windows.Forms.Button btnImage;
        public System.Windows.Forms.Button btnProduction;
        public System.Windows.Forms.Button btnTest;
        public System.Windows.Forms.Button btnCalibration;
        public System.Windows.Forms.Button btnSystem;
        public System.Windows.Forms.Timer updateTimer;
        public System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.ListBox listBoxLog;
        public System.Windows.Forms.Label labelUserCount;
        public System.Windows.Forms.Timer musashiTimer;
        public System.Windows.Forms.Button btnOpenDis;
    }
}