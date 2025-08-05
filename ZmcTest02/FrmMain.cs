using System;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using zmcTest.Models;
using ZmcTest02.Models;
using ZmcTest02.Tools;

namespace ZmcTest02
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            #region 初始化窗体组件
            GlobalObjects.frmMain = this;
            GlobalObjects.frmFiles.MdiParent = this;
            GlobalObjects.frmFiles.Parent = panel1;
            GlobalObjects.frmFiles.Show();// 先将所有按钮重置为默认样式
            SetButtonHighlight(btnFiles);

            updateTimer.Start();
            LogHelper.RegisterListBox(listBoxLog);
            #endregion

            GlobalObjects.controller = new ControllerHelper(GlobalObjects.sysConfig.controllerPort, Convert.ToInt32(GlobalObjects.sysConfig.controllerBaudRate));
            //GlobalObjects.controller._serialPort.PortName = GlobalObjects.sysConfig.controllerPort;
            //GlobalObjects.controller._serialPort.BaudRate = Convert.ToInt32(GlobalObjects.sysConfig.controllerBaudRate);
            GlobalObjects.controller.Open();
            musashiTimer.Start();

            if (!GlobalObjects.zmotion.connectedOK)
            {
                var result = GlobalObjects.zmotion.OpenCard(GlobalObjects.frmParameters.cbxIpAddr.Text);
                
                
                if (result.IsSuccess)
                {
                    LogHelper.AddLog("连接成功");
                    GlobalObjects.frmParameters.btnConnZmotion.Text = "断开";
                }
                else
                {
                    LogHelper.AddLog("连接失败");
                }
            }
            

        }

        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            //GlobalObjects.controller.Stop();
        }
 
        private void updateTimer_Tick(object sender, EventArgs e)
        {
            if (GlobalObjects.zmotion.connectedOK)
            {
                UpdateData();
                txtConnStatus.Text = "已连接";
            }
            else
            {
                txtConnStatus.Text = "未连接";
            }
        }

        private void btnReConn_Click(object sender, EventArgs e)
        {
            if (!GlobalObjects.zmotion.connectedOK)
            {
                GlobalObjects.zmotion.OpenCard(GlobalObjects.frmParameters.cbxIpAddr.Text);
            }
            else
            {
                MessageBox.Show("已连接！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        #region 实时更新位置
        /// <summary>
        /// 实时更新位置
        /// </summary>
        private void UpdateData()
        {
            labelXStatu.Text = GlobalObjects.zmotion.GetXPos();
            labelYStatu.Text = GlobalObjects.zmotion.GetYPos();
            labelZStatu.Text = GlobalObjects.zmotion.GetZPos();
        }

        #endregion

        #region 点动控制
        private void Common_MouseDown(object sender, MouseEventArgs e)
        {
            if (sender is Button button)
            {
                bool resut = GetAxisNoAndDir(button, out int axisNo, out bool dir);

                if (resut)
                {
                    float vel = GetVelByAxisNo(axisNo);
                    GlobalObjects.zmotion.VMove(axisNo, vel, dir, 0.0f, vel * 10, vel * 10, 100);
                }
                else
                {
                    MessageBox.Show("请检查按钮参数绑定是否正确", "参数错误");
                }
            }
        }

        private bool GetAxisNoAndDir(Button button, out int axisNo, out bool dir)
        {
            if (button.Tag != null && button.Tag.ToString().Length > 0)
            {
                string tag = button.Tag.ToString();

                if (tag.Contains(","))
                {
                    string[] values = tag.Split(',');

                    axisNo = Convert.ToInt16(values[0]);

                    dir = values[1] == "1";

                    return true;

                }
            }

            axisNo = 0;
            dir = false;
            return false;
        }
        private float GetVelByAxisNo(int axisNo)
        {
            switch (axisNo)
            {
                //运行速度
                case 0: return Convert.ToSingle(GlobalObjects.sysConfig.XMoveVel);
                case 1: return Convert.ToSingle(GlobalObjects.sysConfig.YMoveVel);
                case 2: return Convert.ToSingle(GlobalObjects.sysConfig.ZMoveVel);
                default: return 0.0f;
            }
        }

        private void Common_MouseUp(object sender, MouseEventArgs e)
        {
            if (sender is Button button)
            {
                bool resut = GetAxisNoAndDir(button, out int axisNo, out bool dir);

                if (resut)
                {

                    GlobalObjects.zmotion.StopAxis(axisNo);
                }
                else
                {
                    MessageBox.Show("请检查按钮参数绑定是否正确", "参数错误");
                }
            }
        }

        #endregion

        #region 菜单按钮点击事件
        private void btnSystem_Click(object sender, EventArgs e)
        {
            // 先将所有按钮重置为默认样式
            ResetAllButtonsStyle();

            // 将当前点击的按钮设置为高亮样式
            if (sender is Button clickedButton)
            {
                SetButtonHighlight(clickedButton);
            }
            HandleButtonFormCreation(sender);
        }

        private void btnProgram_Click(object sender, EventArgs e)
        {
            // 先将所有按钮重置为默认样式
            ResetAllButtonsStyle();

            // 将当前点击的按钮设置为高亮样式
            if (sender is Button clickedButton)
            {
                SetButtonHighlight(clickedButton);
            }
            HandleButtonFormCreation(sender);
        }

        private void btnFiles_Click(object sender, EventArgs e)
        {
            // 先将所有按钮重置为默认样式
            ResetAllButtonsStyle();

            // 将当前点击的按钮设置为高亮样式
            if (sender is Button clickedButton)
            {
                SetButtonHighlight(clickedButton);
            }
            HandleButtonFormCreation(sender);
        }

        private void btnParameters_Click(object sender, EventArgs e)
        {
            // 先将所有按钮重置为默认样式
            ResetAllButtonsStyle();

            // 将当前点击的按钮设置为高亮样式
            if (sender is Button clickedButton)
            {
                SetButtonHighlight(clickedButton);
            }
            HandleButtonFormCreation(sender);
        }

        private void btnImage_Click(object sender, EventArgs e)
        {
            // 先将所有按钮重置为默认样式
            ResetAllButtonsStyle();

            // 将当前点击的按钮设置为高亮样式
            if (sender is Button clickedButton)
            {
                SetButtonHighlight(clickedButton);
            }
            HandleButtonFormCreation(sender);
        }

        private void btnProduction_Click(object sender, EventArgs e)
        {
            // 先将所有按钮重置为默认样式
            ResetAllButtonsStyle();

            // 将当前点击的按钮设置为高亮样式
            if (sender is Button clickedButton)
            {
                SetButtonHighlight(clickedButton);
            }

            HandleButtonFormCreation(sender);
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            // 先将所有按钮重置为默认样式
            ResetAllButtonsStyle();

            // 将当前点击的按钮设置为高亮样式
            if (sender is Button clickedButton)
            {
                SetButtonHighlight(clickedButton);
            }
            HandleButtonFormCreation(sender);
        }

        private void btnCalibration_Click(object sender, EventArgs e)
        {
            // 先将所有按钮重置为默认样式
            ResetAllButtonsStyle();

            // 将当前点击的按钮设置为高亮样式
            if (sender is Button clickedButton)
            {
                SetButtonHighlight(clickedButton);
            }
            HandleButtonFormCreation(sender);
        }

        // 重置所有按钮为默认样式
        private void ResetAllButtonsStyle()
        {
            // 遍历flowLayoutPanel1中的所有按钮
            foreach (var button in flowLayoutPanel1.Controls.OfType<Button>())
            {
                SetButtonDefault(button);
            }

        }
        // 设置按钮为默认样式
        private void SetButtonDefault(Button button)
        {
            button.BackColor = Color.White;
            button.ForeColor = Color.Black;
            // 可以添加其他默认样式设置
        }

        // 设置按钮为高亮样式
        private void SetButtonHighlight(Button button)
        {
            button.BackColor = Color.Green;
            button.ForeColor = Color.White;
            // 可以添加其他高亮样式设置
        }

        /// <summary>
        /// 处理按钮点击事件，根据按钮Tag创建对应的窗体
        /// </summary>
        /// <param name="sender">事件发送者（预期为Button控件）</param>
        private void HandleButtonFormCreation(object sender)
        {
            panel1.Controls.Clear(); // 清空旧窗体
            Button button = sender as Button;
            if (button == null)
            {
                MessageBox.Show("触发事件的控件不是按钮", "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 从按钮Tag获取窗体名称并创建窗体
            string formName = button.Tag?.ToString();
            Form form = FormFactory.CreateForm(formName);

            // 配置窗体属性（如MDI父窗体）
            ConfigureFormProperties(form);
        }

        /// <summary>
        /// 配置创建的窗体属性
        /// </summary>
        /// <param name="form">需要配置的窗体</param>
        private void ConfigureFormProperties(Form form)
        {
            if (form == null) return;
            form.MdiParent = this;
            form.Parent = panel1;
            form.Show();

        }

        #endregion
        bool isRun = false;
        private void musashiTimer_Tick(object sender, EventArgs e)
        {
            GlobalObjects.controller.StartUpLoad(ControllerHelper.UL_16());

            #region 计算用户点胶数

            string userCountString = GlobalObjects.userCountPacket[1];
            //LogHelper.AddLog($"用户计数：{userCountString}");
            // 1. 基本非空和长度检查（总长度必须是11位：UC2位 + 数字9位）
            if (!string.IsNullOrEmpty(userCountString) && userCountString.Length == 13)
            {
                // 2. 验证前两位是否为"UC"
                if (userCountString.Substring(0, 4) == "16UC")
                {
                    // 3. 截取后9位字符
                    string numberStr = userCountString.Substring(4, 9);
                    if (int.TryParse(numberStr, out int result))
                    {
                        labelUserCount.Text = "点胶次数: " + result.ToString();
                    }
                }
            }

            #endregion
            
        }

        private void btnOpenDis_Click(object sender, EventArgs e)
        {
            
            GlobalObjects.controller.StartDownLoad(ControllerHelper.DL_DI());
        }
        private Thread zeroThread;
        private void btnGoHome_Click(object sender, EventArgs e)
        {
            // 禁用按钮，防止重复点击
            btnGoHome.Enabled = false;


            // 启动后台线程
            zeroThread = new Thread(ExecuteZeroAllInBackground);
            zeroThread.IsBackground = true; // 设置为后台线程，程序退出时自动终止
            zeroThread.Start();
        }

        // 后台线程执行的逻辑
        private void ExecuteZeroAllInBackground()
        {
            try
            {
                // 执行回原点操作（耗时逻辑）
                GlobalObjects.zmotion.ZeroAll();

                // 成功后更新 UI（必须通过 Invoke 回到 UI 线程）
                Invoke((Action)(() =>
                {
                    LogHelper.AddLog("已成功回原点");
                }));
            }
            catch (Exception ex)
            {
                // 异常处理（跨线程弹框需用 Invoke）
                Invoke((Action)(() =>
                {
                    MessageBox.Show($"回原点失败：{ex.Message}", "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    LogHelper.AddLog("回原点失败");
                }));
            }
            finally
            {
                // 启用按钮（回到 UI 线程）
                Invoke((Action)(() =>
                {
                    btnGoHome.Enabled = true;
                }));
            }
        }
    }
}
