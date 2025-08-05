using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using ZmcTest02.Tools;

using ZmcTest02.Models;


namespace ZmcTest02
{
    public partial class FrmParameters : Form
    {

        public FrmParameters()
        {
            InitializeComponent();
            //获取IP
            var ipList = GlobalObjects.zmotion.GetEhList();
            if (ipList.Count > 0)
            {
                cbxIpAddr.DataSource = ipList;
            }
            else
            {
                cbxIpAddr.Text = "127.0.0.1";
            }
            if (cbxIpAddr.Items.Count > 0)
            {
                cbxIpAddr.SelectedIndex = 0;
            }
            //获取com端口
            
            string[] ports = SerialPort.GetPortNames();
            cbxPort.DataSource = ports;
            string[] baudRates = { "9600", "19200", "38400", "57600", "115200" };
            cbxBaudRate.DataSource = baudRates;
            cbxBaudRate.SelectedIndex = 3;

            //GlobalObjects.controller = new ControllerHelper(cbxPort.SelectedIndex.ToString(), int.Parse(cbxBaudRate.SelectedItem.ToString()));
            btnDownload.Enabled = false;
            btnUpload.Enabled = false;

        }

        private void FrmParameters_Load(object sender, EventArgs e)
        {


            InitDgvAxisParameters();
            InitDgvIoConfig();
            //读取系统配置
            if (GlobalObjects.sysConfig != null)
            {
                SetSysConfig(GlobalObjects.sysConfig);
            }

        }

        #region IO参数
        private void InitDgvIoConfig()
        {
            dgvInput.AllowUserToAddRows = false;
            dgvInput.Rows.Clear();
            #region 显示行号
            // 1. 开启行头显示（默认已开启，确保未隐藏）
            dgvInput.RowHeadersVisible = true;

            // 2. 绑定行绘制事件，在每行显示序号
            dgvInput.RowPostPaint += (sender, e) =>
            {
                // 计算序号（行索引+1，因为索引从0开始）
                int rowNumber = e.RowIndex + 1;

                // 设置序号显示格式（居中、字体等）
                string text = rowNumber.ToString();
                Font font = dgvInput.Font;
                Brush brush = Brushes.Black;

                // 计算绘制位置（行头居中）
                SizeF textSize = e.Graphics.MeasureString(text, font);
                Rectangle headerBounds = new Rectangle(
                    e.RowBounds.Left,
                    e.RowBounds.Top,
                    dgvInput.RowHeadersWidth,
                    e.RowBounds.Height
                );
                StringFormat format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

                // 绘制序号到行头
                e.Graphics.DrawString(text, font, brush, headerBounds, format);

            };
            #endregion

            string[] inputName = { "开始按钮", "停止按钮", "暂停按钮", "急停按钮", "复位按钮" };

            foreach (var row in inputName)
            {
                dgvInput.Rows.Add(row, null, null, null,null);
            }


            dgvOutput.AllowUserToAddRows = false;
            dgvOutput.Rows.Clear();
            #region 显示行号
            //-----------------------------------------------------------------------------------//
            // 1. 开启行头显示（默认已开启，确保未隐藏）
            dgvOutput.RowHeadersVisible = true;

            // 2. 绑定行绘制事件，在每行显示序号
            dgvOutput.RowPostPaint += (sender, e) =>
            {
                // 计算序号（行索引+1，因为索引从0开始）
                int rowNumber = e.RowIndex + 1;

                // 设置序号显示格式（居中、字体等）
                string text = rowNumber.ToString();
                Font font = dgvOutput.Font;
                Brush brush = Brushes.Black;

                // 计算绘制位置（行头居中）
                SizeF textSize = e.Graphics.MeasureString(text, font);
                Rectangle headerBounds = new Rectangle(
                    e.RowBounds.Left,
                    e.RowBounds.Top,
                    dgvOutput.RowHeadersWidth,
                    e.RowBounds.Height
                );
                StringFormat format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

                // 绘制序号到行头
                e.Graphics.DrawString(text, font, brush, headerBounds, format);

            };
            #endregion
            string[] outputName = { "红灯", "黄灯", "绿灯", "胶阀" };
            foreach (var row in outputName)
            {
                dgvOutput.Rows.Add(row, null, null, null,null);
            }
        }
        private void btnSaveIoParam_Click(object sender, EventArgs e)
        {
            SaveSystemConfig();
        }

        #endregion

        #region 马达参数
        private void InitDgvAxisParameters()
        {
            dgvAxisParameters.RowHeadersVisible = false;
            dgvAxisParameters.Rows.Clear();

            string[] paramsAxis = { "轴号","正限位","负限位","运行速度" };
            foreach (var row in paramsAxis)
            {
                dgvAxisParameters.Rows.Add(row,null,null,null);
            }

            

        }

        private void btnConnZmotion_Click(object sender, EventArgs e)
        {
            if (btnConnZmotion.Text == "连接")
            {
                var result = GlobalObjects.zmotion.OpenCard(cbxIpAddr.Text);
                if (result.IsSuccess)
                {
                    LogHelper.AddLog("连接成功");
                    btnConnZmotion.Text = "断开";
                }
                else
                {
                    LogHelper.AddLog("连接失败");
                }
            }
        }

        private void btnSaveAxisParameters_Click(object sender, EventArgs e)
        {
            SaveSystemConfig();
        }

        private void SaveSystemConfig()
        {
            GlobalObjects.sysConfig = GetSysConfig();

            if (GlobalObjects.sysConfig != null)
            {
                string info = JsonHelper.EntityToJSON(GlobalObjects.sysConfig);

                bool result = IniConfigHelper.WriteIniData("系统配置", "系统配置", info, Application.StartupPath + "\\config.ini");

                if (result)
                {
                    MessageBox.Show("系统配置保存成功", "保存配置");
                }
                else
                {
                    MessageBox.Show("系统配置保存失败：INI写入失败", "保存配置");
                }
            }
        }
        #endregion

        #region 系统参数读取和保存

        private SysConfig GetSysConfig()
        {
            GlobalObjects.sysConfig.IPAddress = cbxIpAddr.Text;
            GlobalObjects.sysConfig.XAxisNo = Convert.ToInt32(dgvAxisParameters.Rows[0].Cells["XAxis"].Value);
            GlobalObjects.sysConfig.YAxisNo = Convert.ToInt32(dgvAxisParameters.Rows[0].Cells["YAxis"].Value);
            GlobalObjects.sysConfig.ZAxisNo = Convert.ToInt32(dgvAxisParameters.Rows[0].Cells["ZAxis"].Value);

            GlobalObjects.sysConfig.XLimitPos = Convert.ToInt32(dgvAxisParameters.Rows[1].Cells["XAxis"].Value);
            GlobalObjects.sysConfig.YLimitPos = Convert.ToInt32(dgvAxisParameters.Rows[1].Cells["YAxis"].Value);
            GlobalObjects.sysConfig.ZLimitPos = Convert.ToInt32(dgvAxisParameters.Rows[1].Cells["ZAxis"].Value);

            GlobalObjects.sysConfig.XLimitNeg = Convert.ToInt32(dgvAxisParameters.Rows[2].Cells["XAxis"].Value);
            GlobalObjects.sysConfig.YLimitNeg = Convert.ToInt32(dgvAxisParameters.Rows[2].Cells["YAxis"].Value);
            GlobalObjects.sysConfig.ZLimitNeg = Convert.ToInt32(dgvAxisParameters.Rows[2].Cells["ZAxis"].Value);

            GlobalObjects.sysConfig.XMoveVel = Convert.ToSingle(dgvAxisParameters.Rows[3].Cells["XAxis"].Value);
            GlobalObjects.sysConfig.YMoveVel = Convert.ToSingle(dgvAxisParameters.Rows[3].Cells["YAxis"].Value);
            GlobalObjects.sysConfig.ZMoveVel = Convert.ToSingle(dgvAxisParameters.Rows[3].Cells["ZAxis"].Value);


            GlobalObjects.sysConfig.InputStartButton = Convert.ToInt32(dgvInput.Rows[0].Cells["input_port"].Value);
            GlobalObjects.sysConfig.InputStopButton = Convert.ToInt32(dgvInput.Rows[1].Cells["input_port"].Value);
            GlobalObjects.sysConfig.InputPauseButton = Convert.ToInt32(dgvInput.Rows[2].Cells["input_port"].Value);
            GlobalObjects.sysConfig.InputEmergencyStop = Convert.ToInt32(dgvInput.Rows[3].Cells["input_port"].Value);
            GlobalObjects.sysConfig.InputResetButton = Convert.ToInt32(dgvInput.Rows[4].Cells["input_port"].Value);

            GlobalObjects.sysConfig.OutputRedLight = Convert.ToInt32(dgvOutput.Rows[0].Cells["output_port"].Value);
            GlobalObjects.sysConfig.OutputYellowLight = Convert.ToInt32(dgvOutput.Rows[1].Cells["output_port"].Value);
            GlobalObjects.sysConfig.OutputGreenLight = Convert.ToInt32(dgvOutput.Rows[2].Cells["output_port"].Value);
            GlobalObjects.sysConfig.OutputGlueValve = Convert.ToInt32(dgvOutput.Rows[3].Cells["output_port"].Value);


            GlobalObjects.frmMain.musashiTimer.Enabled = true;
            GlobalObjects.sysConfig.controllerPort = portName;
            return GlobalObjects.sysConfig;
        }

        private void SetSysConfig(SysConfig sysConfig)
        {
            cbxIpAddr.Text = sysConfig.IPAddress;

            dgvAxisParameters.Rows[0].Cells["XAxis"].Value = sysConfig.XAxisNo;
            dgvAxisParameters.Rows[0].Cells["YAxis"].Value = sysConfig.YAxisNo;
            dgvAxisParameters.Rows[0].Cells["ZAxis"].Value = sysConfig.ZAxisNo;

            dgvAxisParameters.Rows[1].Cells["XAxis"].Value = sysConfig.XLimitPos;
            dgvAxisParameters.Rows[1].Cells["YAxis"].Value = sysConfig.YLimitPos;
            dgvAxisParameters.Rows[1].Cells["ZAxis"].Value = sysConfig.ZLimitPos;

            dgvAxisParameters.Rows[2].Cells["XAxis"].Value = sysConfig.XLimitNeg;
            dgvAxisParameters.Rows[2].Cells["YAxis"].Value = sysConfig.YLimitNeg;
            dgvAxisParameters.Rows[2].Cells["ZAxis"].Value = sysConfig.ZLimitNeg;

            dgvAxisParameters.Rows[3].Cells["XAxis"].Value = sysConfig.XMoveVel;
            dgvAxisParameters.Rows[3].Cells["YAxis"].Value = sysConfig.YMoveVel;
            dgvAxisParameters.Rows[3].Cells["ZAxis"].Value = sysConfig.ZMoveVel;

            dgvInput.Rows[0].Cells["input_port"].Value = sysConfig.InputStartButton;
            dgvInput.Rows[1].Cells["input_port"].Value = sysConfig.InputStopButton;
            dgvInput.Rows[2].Cells["input_port"].Value = sysConfig.InputPauseButton;
            dgvInput.Rows[3].Cells["input_port"].Value = sysConfig.InputEmergencyStop;
            dgvInput.Rows[4].Cells["input_port"].Value = sysConfig.InputResetButton;

            dgvOutput.Rows[0].Cells["output_port"].Value = sysConfig.OutputRedLight;
            dgvOutput.Rows[1].Cells["output_port"].Value = sysConfig.OutputYellowLight;
            dgvOutput.Rows[2].Cells["output_port"].Value = sysConfig.OutputGreenLight;
            dgvOutput.Rows[3].Cells["output_port"].Value = sysConfig.OutputGlueValve;

        }
        string portName = null;
        int baudRate = 0;

        #endregion

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                portName = cbxPort.SelectedItem.ToString();
                baudRate = int.Parse(cbxBaudRate.SelectedItem.ToString());


                GlobalObjects.controller._serialPort.PortName = portName;
                GlobalObjects.controller._serialPort.BaudRate = baudRate;


                //GlobalObjects.controller.Open();
                btnDownload.Enabled = true;
                btnUpload.Enabled = true;
                //启动定时器
                
                GlobalObjects.sysConfig.controllerBaudRate = baudRate.ToString();
            }
            catch (Exception exception)
            {
                MessageBox.Show("连接失败："+exception.Message);
            }
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            //GlobalObjects.controller.Stop();
            
        }
    }
}
