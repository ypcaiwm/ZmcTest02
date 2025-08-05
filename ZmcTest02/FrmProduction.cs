using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using zmcTest.Models;
using ZmcTest02.Tools;

namespace ZmcTest02
{
    public partial class FrmProduction : Form
    {
        private Thread runThread;
        public FrmProduction()
        {
            InitializeComponent();
        }

        

        private void btnRun_Click(object sender, EventArgs e)
        {
            btnRun.Enabled = false;

            // 启动后台线程（设置为 IsBackground 避免程序无法退出）
            runThread = new Thread(ExecuteMotionInBackground);
            runThread.IsBackground = true;
            runThread.Start();
        }

        // 后台线程执行的逻辑
        private void ExecuteMotionInBackground()
        {
            try
            {
                // 执行耗时操作
                LogHelper.AddLog("开始执行");
                GlobalObjects.frmProgram.ExecuteMotionFromTable();
                LogHelper.AddLog("执行完毕");
            }
            catch (Exception ex)
            {
                // 跨线程弹 MessageBox，必须用 Invoke
                Invoke((Action)(() =>
                {
                    MessageBox.Show($"执行过程中发生错误：{ex.Message}", "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }));
            }
            finally
            {
                // 跨线程启用按钮，必须用 Invoke
                Invoke((Action)(() =>
                {
                    btnRun.Enabled = true;
                }));
            }
        }
    }
}
