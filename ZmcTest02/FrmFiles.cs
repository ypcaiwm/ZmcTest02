using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZmcTest02.Models;
using ZmcTest02.Tools;

namespace ZmcTest02
{
    public partial class FrmFiles : Form
    {
        // 用于存储所有加载的文件参数，方便后续操作
        private List<FileParam> _fileParamList = new List<FileParam>();
        public FrmFiles()
        {
            InitializeComponent();
        }

        private void FrmFiles_Load(object sender, EventArgs e)
        {
            InitDataGridView();

            //读取系统配置
            if (GlobalObjects.fileParam != null)
            {
                LoadFilesList(GlobalObjects.fileParam);
            }
        }

        // 重构加载文件列表方法，去掉重复定义，统一加载逻辑
        private void LoadFilesList(FileParam fileParam)
        {
            string filesDir = Path.Combine(Application.StartupPath, "Files");
            DirectoryInfo dirInfo = new DirectoryInfo(filesDir);
            if (dirInfo.Exists)
            {
                _fileParamList.Clear(); // 先清空旧数据
                dgvFileList.Rows.Clear(); // 清空表格旧行

                foreach (FileInfo file in dirInfo.GetFiles("*.ini"))
                {
                    // 加载 FileParam（包含 MotionCommands 等完整信息）
                    var loadedParam = FileParam.LoadFileParam(file.FullName);
                    _fileParamList.Add(loadedParam);

                    // 填充文件列表表格，显示文件基本信息
                    dgvFileList.Rows.Add(
                        loadedParam.FileName.Substring(0, loadedParam.FileName.Length - 4),
                        loadedParam.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        loadedParam.ModifTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        loadedParam.PathCount.ToString(),
                        loadedParam.MarkTypeDescription
                    );
                }
            }
        }


        // 初始化 DataGridView 时设置
        private void InitDataGridView()
        {
            #region 显示行号
            // 1. 开启行头显示（默认已开启，确保未隐藏）
            dgvFileList.RowHeadersVisible = true;

            // 2. 绑定行绘制事件，在每行显示序号
            dgvFileList.RowPostPaint += (sender, e) =>
            {
                // 计算序号（行索引+1，因为索引从0开始）
                int rowNumber = e.RowIndex + 1;

                // 设置序号显示格式（居中、字体等）
                string text = rowNumber.ToString();
                Font font = dgvFileList.Font;
                Brush brush = Brushes.Black;

                // 计算绘制位置（行头居中）
                SizeF textSize = e.Graphics.MeasureString(text, font);
                Rectangle headerBounds = new Rectangle(
                    e.RowBounds.Left,
                    e.RowBounds.Top,
                    dgvFileList.RowHeadersWidth,
                    e.RowBounds.Height
                );
                StringFormat format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

                // 绘制序号到行头
                e.Graphics.DrawString(text, font, brush, headerBounds, format);

            };
            #endregion

        }

        private void btnSaveFiles_Click(object sender, EventArgs e)
        {
              WriteFileParamToIni();  
        }

        private void WriteFileParamToIni()
        {

            string saveDir = Path.Combine(Application.StartupPath, "Files");

            if (!Directory.Exists(saveDir))
            {
                Directory.CreateDirectory(saveDir);
            }

            foreach (DataGridViewRow row in dgvFileList.Rows)
            {
                // 跳过新行或空行
                if (row.IsNewRow || row.Cells[0].Value == null) continue;

                try
                {
                    GlobalObjects.fileParam = new FileParam()
                    {
                        FileName = row.Cells[0].Value.ToString() + ".ini",
                        CreateTime = DateTime.Parse(row.Cells[1].Value?.ToString() ?? DateTime.Now.ToString()),
                        ModifTime = DateTime.Parse(row.Cells[2].Value?.ToString() ?? DateTime.Now.ToString()),
                        PathCount = int.TryParse(row.Cells[3].Value?.ToString(), out int count) ? count : 0,
                        MarkType = GetMarkTypeFromDescription(row.Cells[4].Value?.ToString())
                    };
                    // 序列化为 JSON
                    string json = JsonHelper.EntityToJSON(GlobalObjects.fileParam);

                    // 构造 ini 路径
                    string iniPath = Path.Combine(saveDir, GlobalObjects.fileParam.FileName);

                    // 写入 ini 文件
                    IniConfigHelper.WriteIniData("文件信息", "文件信息", json, iniPath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"保存第 {row.Index + 1} 行出错：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private MarkPointType GetMarkTypeFromDescription(string description)
        {
            foreach (MarkPointType type in Enum.GetValues(typeof(MarkPointType)))
            {
                var field = type.GetType().GetField(type.ToString());
                var attr = (DescriptionAttribute)Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));

                if ((attr != null && attr.Description == description) || type.ToString() == description)
                {
                    return type;
                }
            }

            return MarkPointType.None;
        }

        private void btnAddFile_Click(object sender, EventArgs e)
        {
            using (GlobalObjects.frmCreateFile = new FrmCreateFile())
            {
                GlobalObjects.frmCreateFile.ShowDialog();
                if (GlobalObjects.frmCreateFile.DialogResult == DialogResult.OK)
                {
                  
                    dgvFileList.Rows.Add(
                        GlobalObjects.frmCreateFile.txtFileName.Text,
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        0,
                        GlobalObjects.fileParam.MarkType
                    );
                }
                WriteFileParamToIni();
                dgvFileList.Rows.Clear();
                //读取系统配置
                if (GlobalObjects.fileParam != null)
                {
                    LoadFilesList(GlobalObjects.fileParam);
                }
                dgvFileList.Refresh();
            }
            
        }


        // 假设表格单元格点击事件，用于选中文件后传递运动指令给编程界面（比如 FrmProgram ）
        // 在文件列表选中行变更时触发（比如FrmFiles的单元格点击事件）
        private void dgvFileList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _fileParamList.Count)
            {
                return;
            }

            // 获取选中的文件参数
            FileParam selectedFileParam = _fileParamList[e.RowIndex];


            // 更新全局参数（确保其他地方也能获取到最新选中的文件）
            GlobalObjects.fileParam = selectedFileParam;

            if (selectedFileParam.FileName != null)
            {
                // 关键：传入选中的文件参数，强制重新加载
                GlobalObjects.frmProgram.LoadMotionCommands(selectedFileParam);
            }
            else
            {
                MessageBox.Show("请选择文件", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }


    }
}
