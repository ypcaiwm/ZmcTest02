using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZmcTest02.Tools
{
    public static class LogHelper
    {
        private static ListBox _listBox;

        /// <summary>
        /// 注册日志 ListBox 控件，必须在窗体初始化时调用一次
        /// </summary>
        public static void RegisterListBox(ListBox listBox)
        {
            _listBox = listBox;
        }

        /// <summary>
        /// 添加一条日志（线程安全）
        /// </summary>
        public static void AddLog(string message)
        {
            if (_listBox == null || _listBox.IsDisposed) return;

            string timeStampedMsg = $"[{DateTime.Now:HH:mm:ss}] {message}";

            if (_listBox.InvokeRequired)
            {
                _listBox.Invoke(new Action(() => AddLogInternal(timeStampedMsg)));
            }
            else
            {
                AddLogInternal(timeStampedMsg);
            }
        }

        /// <summary>
        /// 实际添加内容的方法
        /// </summary>
        private static void AddLogInternal(string msg)
        {
            _listBox.Items.Add(msg);
            _listBox.TopIndex = _listBox.Items.Count - 1; // 滚动到底部
        }
    }
}
