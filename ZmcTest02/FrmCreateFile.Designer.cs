namespace ZmcTest02
{
    partial class FrmCreateFile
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
            this.lable1 = new System.Windows.Forms.Label();
            this.txtFileName = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnCreateFile = new System.Windows.Forms.Button();
            this.rdoMark0 = new System.Windows.Forms.RadioButton();
            this.rdoMark1 = new System.Windows.Forms.RadioButton();
            this.rdoMark2 = new System.Windows.Forms.RadioButton();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lable1
            // 
            this.lable1.AutoSize = true;
            this.lable1.Location = new System.Drawing.Point(56, 45);
            this.lable1.Name = "lable1";
            this.lable1.Size = new System.Drawing.Size(73, 21);
            this.lable1.TabIndex = 0;
            this.lable1.Text = "文件名";
            // 
            // txtFileName
            // 
            this.txtFileName.Location = new System.Drawing.Point(56, 79);
            this.txtFileName.Multiline = true;
            this.txtFileName.Name = "txtFileName";
            this.txtFileName.Size = new System.Drawing.Size(350, 32);
            this.txtFileName.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdoMark2);
            this.groupBox1.Controls.Add(this.rdoMark1);
            this.groupBox1.Controls.Add(this.rdoMark0);
            this.groupBox1.Location = new System.Drawing.Point(56, 169);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(478, 217);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "设置Mark点类型";
            // 
            // btnCreateFile
            // 
            this.btnCreateFile.Location = new System.Drawing.Point(184, 489);
            this.btnCreateFile.Name = "btnCreateFile";
            this.btnCreateFile.Size = new System.Drawing.Size(136, 35);
            this.btnCreateFile.TabIndex = 3;
            this.btnCreateFile.Text = "确定";
            this.btnCreateFile.UseVisualStyleBackColor = true;
            this.btnCreateFile.Click += new System.EventHandler(this.btnCreateFile_Click);
            // 
            // rdoMark0
            // 
            this.rdoMark0.AutoSize = true;
            this.rdoMark0.Location = new System.Drawing.Point(37, 60);
            this.rdoMark0.Name = "rdoMark0";
            this.rdoMark0.Size = new System.Drawing.Size(143, 25);
            this.rdoMark0.TabIndex = 0;
            this.rdoMark0.TabStop = true;
            this.rdoMark0.Text = "无 Mark 点";
            this.rdoMark0.UseVisualStyleBackColor = true;
            // 
            // rdoMark1
            // 
            this.rdoMark1.AutoSize = true;
            this.rdoMark1.Location = new System.Drawing.Point(37, 105);
            this.rdoMark1.Name = "rdoMark1";
            this.rdoMark1.Size = new System.Drawing.Size(322, 25);
            this.rdoMark1.TabIndex = 1;
            this.rdoMark1.TabStop = true;
            this.rdoMark1.Text = "单 Mark 点 一次只拍一个产品";
            this.rdoMark1.UseVisualStyleBackColor = true;
            // 
            // rdoMark2
            // 
            this.rdoMark2.AutoSize = true;
            this.rdoMark2.Location = new System.Drawing.Point(37, 153);
            this.rdoMark2.Name = "rdoMark2";
            this.rdoMark2.Size = new System.Drawing.Size(301, 25);
            this.rdoMark2.TabIndex = 2;
            this.rdoMark2.TabStop = true;
            this.rdoMark2.Text = "双 Mark 点 多次拍多个产品";
            this.rdoMark2.UseVisualStyleBackColor = true;
            // 
            // FrmCreateFile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1039, 646);
            this.Controls.Add(this.btnCreateFile);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.txtFileName);
            this.Controls.Add(this.lable1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "FrmCreateFile";
            this.Text = "FrmCreateFile";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label lable1;
        public System.Windows.Forms.TextBox txtFileName;
        public System.Windows.Forms.GroupBox groupBox1;
        public System.Windows.Forms.RadioButton rdoMark2;
        public System.Windows.Forms.RadioButton rdoMark1;
        public System.Windows.Forms.RadioButton rdoMark0;
        public System.Windows.Forms.Button btnCreateFile;
    }
}