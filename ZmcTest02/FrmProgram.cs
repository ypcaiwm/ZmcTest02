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
using zmcTest.Models;
using ZmcTest02.Models;
using ZmcTest02.Tools;

namespace ZmcTest02
{
    public partial class FrmProgram : Form
    {
        // 运动指令列表数据源
        private List<MotionCommand> _motionCommands = new List<MotionCommand>();
         
        public FrmProgram()
        {
            InitializeComponent();
            GlobalObjects.frmProgram = this;
        }


        // 从 FrmFiles 接收文件参数，加载对应的运动指令到表格
        public void LoadMotionCommandsFromFile(FileParam fileParam)
        {
            _motionCommands = fileParam.MotionCommands; // 获取文件关联的运动指令
            RefreshMotionGridView(); // 刷新表格显示指令
        }

        private void btn_SetDispenseParam_Click(object sender, EventArgs e)
        {
            //打开设置 dispenser 参数窗体
            FrmSetDispenseParam frm = new FrmSetDispenseParam();
            frm.ShowDialog();
            frm.Dispose();
        }

        private void FrmProgram_Load(object sender, EventArgs e)
        {
            // 初始化运动指令表格
            InitMotionDataGridView();

            // 加载保存的运动指令
            LoadMotionCommands(GlobalObjects.fileParam);
        }

        #region 表格初始化
        public void InitMotionDataGridView()
        {
            //dgvMotionCommands.Columns.Clear();
            //dgvMotionCommands.RowHeadersVisible = true; // 显示行头
            //dgvMotionCommands.AllowUserToAddRows = true; // 允许用户添加行
            //dgvMotionCommands.ReadOnly = false; // 允许编辑
            //dgvMotionCommands.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvMotionCommands.Columns["CoordinateX"].DefaultCellStyle.Format = "0.###";
            dgvMotionCommands.Columns["CoordinateY"].DefaultCellStyle.Format = "0.###";
            dgvMotionCommands.Columns["CoordinateZ"].DefaultCellStyle.Format = "0.###";
            dgvMotionCommands.Columns["RowNumber"].ReadOnly = true; // 行号只读

            #region 绑定行绘制事件（显示行号）
            dgvMotionCommands.RowPostPaint += (sender, e) =>
            {
                int rowNumber = e.RowIndex + 1;
                string text = rowNumber.ToString();
                Font font = dgvMotionCommands.Font;
                Brush brush = Brushes.Black;

                SizeF textSize = e.Graphics.MeasureString(text, font);
                Rectangle headerBounds = new Rectangle(
                    e.RowBounds.Left,
                    e.RowBounds.Top,
                    dgvMotionCommands.RowHeadersWidth,
                    e.RowBounds.Height
                );
                StringFormat format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

                e.Graphics.DrawString(text, font, brush, headerBounds, format);
            };
            #endregion
        }

        #endregion

        #region 运动指令加载与保存
        /// <summary>
        /// 从文件加载运动指令（支持切换文件时重新加载）
        /// </summary>
        /// <param name="targetFileParam">目标文件参数（允许外部指定要加载的文件）</param>
        /// <summary>
        /// 从文件加载运动指令（带完整调试信息）
        /// </summary>
        /// <param name="targetFileParam">要加载的文件参数（必须传入）</param>
        public void LoadMotionCommands(FileParam targetFileParam)
        {
            // 强制要求传入目标文件参数，不依赖全局变量
            if (targetFileParam.FileName == null)
            {
                MessageBox.Show("必须指定要加载的文件参数", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 显示当前要加载的文件（关键：确认路径是否随切换变化）
            //string debugMsg = $"准备加载文件：{targetFileParam.FileName}\r\n路径：{Path.Combine(Application.StartupPath, "Programs", targetFileParam.FileName)}";
            //MessageBox.Show(debugMsg, "调试：加载文件", MessageBoxButtons.OK, MessageBoxIcon.Information);

            string programDir = Path.Combine(Application.StartupPath, "Programs");
            if (!Directory.Exists(programDir))
            {
                Directory.CreateDirectory(programDir);
                MessageBox.Show("Programs文件夹不存在，已创建", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 构建绝对路径（避免相对路径问题）
            string currentProgramPath = Path.Combine(programDir, targetFileParam?.FileName);
            if (!File.Exists(currentProgramPath))
            {
                MessageBox.Show($"文件不存在：{currentProgramPath}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // 强制清空表格（避免显示旧数据）
                ClearMotionGridView();
                return;
            }

            try
            {
                // 读取INI中的JSON数据
                string json = IniConfigHelper.ReadIniData("MotionCommands", "Commands", "", currentProgramPath);
                if (string.IsNullOrEmpty(json))
                {
                    MessageBox.Show("文件中没有运动指令数据", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _motionCommands = new List<MotionCommand>();
                    RefreshMotionGridView();
                    return;
                }

                // 反序列化（强制覆盖旧数据）
                var newCommands = JsonHelper.JSONToEntity<List<MotionCommand>>(json);
                if (newCommands == null)
                {
                    MessageBox.Show("数据解析失败，格式错误", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    _motionCommands = new List<MotionCommand>();
                    RefreshMotionGridView();
                    return;
                }

                // 彻底替换旧数据（关键步骤）
                _motionCommands = new List<MotionCommand>(newCommands); // 新建列表，避免引用问题

                // 强制刷新表格（确保UI更新）
                RefreshMotionGridView();
                //MessageBox.Show($"加载成功，共{_motionCommands.Count}条指令", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载失败：{ex.Message}\r\n路径：{currentProgramPath}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 新增：彻底清空表格的方法
        private void ClearMotionGridView()
        {
            dgvMotionCommands.Rows.Clear(); // 清空表格行
            if (_motionCommands != null)
                _motionCommands.Clear(); // 清空数据源
        }

        /// <summary>
        /// 保存运动指令到文件
        /// </summary>
        /// <summary>
        /// 保存运动指令到文件
        /// </summary>
        private void SaveMotionCommands()
        {
            // 确保文件名已设置
            if (string.IsNullOrEmpty(GlobalObjects.fileParam.FileName))
            {
                MessageBox.Show("请先设置文件名", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string programDir = Path.Combine(Application.StartupPath, "Programs");
            if (!Directory.Exists(programDir))
            {
                Directory.CreateDirectory(programDir);
            }

            // 收集表格中的运动指令
            CollectMotionCommandsFromGrid();

            try
            {
                // 使用指定的文件名构建完整路径，确保文件有.ini扩展名
                string fileName = Path.ChangeExtension(GlobalObjects.fileParam.FileName, ".ini");
                string currentProgramPath = Path.Combine(programDir, fileName);

                string json = JsonHelper.EntityToJSON(_motionCommands);

                // 写入INI文件
                IniConfigHelper.WriteIniData("MotionCommands", "Commands", json, currentProgramPath);
                IniConfigHelper.WriteIniData("ProgramInfo", "LastModified", DateTime.Now.ToString(), currentProgramPath);

                //MessageBox.Show($"运动指令已成功保存到 {fileName}", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存运动指令失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 从表格收集运动指令数据
        /// </summary>
        private void CollectMotionCommandsFromGrid()
        {
            _motionCommands.Clear();
            foreach (DataGridViewRow row in dgvMotionCommands.Rows)
            {
                if (row.IsNewRow || row.Cells["Command"].Value == null)
                    continue;

                try
                {
                    _motionCommands.Add(new MotionCommand
                    {
                        LineNumber = row.Index + 1,
                        CommandType = row.Cells["Command"].Value.ToString(), 
                        X = double.TryParse(row.Cells["CoordinateX"].Value?.ToString(), out double x) ? x : 0,
                        Y = double.TryParse(row.Cells["CoordinateY"].Value?.ToString(), out double y) ? y : 0,
                        Z = double.TryParse(row.Cells["CoordinateZ"].Value?.ToString(), out double z) ? z : 0,
                        Speed = int.TryParse(row.Cells["SpeedV"].Value?.ToString(), out int speed) ? speed : 0
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"第 {row.Index + 1} 行数据格式错误：{ex.Message}", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        /// <summary>
        /// 刷新表格显示
        /// </summary>
        private void RefreshMotionGridView()
        {
            dgvMotionCommands.Rows.Clear();
            foreach (var cmd in _motionCommands)
            {
                dgvMotionCommands.Rows.Add(
                    cmd.LineNumber,
                    cmd.CommandType,
                    cmd.X,
                    cmd.Y,
                    cmd.Z,
                    cmd.Speed
                );
            }

            // 强制UI重绘
            dgvMotionCommands.Refresh();
            dgvMotionCommands.Invalidate();
        }
        #endregion

        #region 按钮事件



        private void btnAddCommand_Click(object sender, EventArgs e)
        {
            try
            { // 获取原始位置字符串（格式如："X轴：123.45 mm"） string xPosStr = GlobalObjects.zmotion.GetXPos(); string yPosStr = GlobalObjects.zmotion.GetYPos(); string zPosStr = GlobalObjects.zmotion.GetZPos();
              // 提取纯数值（移除 "X 轴：" 和 "mm" 前缀后缀）
              // 获取原始位置字符串（格式如："X轴：123.45 mm"）
                string xPosStr = GlobalObjects.zmotion.GetXPos();
                string yPosStr = GlobalObjects.zmotion.GetYPos();
                string zPosStr = GlobalObjects.zmotion.GetZPos();

                if (!TryExtractPosition(xPosStr, out double currentX) ||
                !TryExtractPosition(yPosStr, out double currentY) ||
                !TryExtractPosition(zPosStr, out double currentZ))
                {
                    MessageBox.Show("解析位置数据失败，请检查格式", "数据错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // 确定命令类型：首行为 "起点"，后续为 "直线"
                string commandType = _motionCommands.Count == 0 ? "起点" : "直线";
                // 设置默认参数（根据实际列定义调整）
                int defaultT = 1; // 参数 T 默认值
                int defaultSpeed = commandType == "起点" ? 200 : 50; // 速度 V 默认值
                string extraInfo = ""; // 其它 0 默认值
                                       // 添加到表格（使用实际列名）
                int newRowIndex = dgvMotionCommands.Rows.Add();
                DataGridViewRow newRow = dgvMotionCommands.Rows[newRowIndex];
                // 给新行赋值（列名与 Designer 中定义一致）
                newRow.Cells["RowNumber"].Value = newRowIndex + 1; // 行号自增
                newRow.Cells["Command"].Value = commandType; // 命令类型
                newRow.Cells["CoordinateX"].Value = currentX.ToString("0.###"); // X 坐标
                newRow.Cells["CoordinateY"].Value = currentY.ToString("0.###"); // Y 坐标
                newRow.Cells["CoordinateZ"].Value = currentZ.ToString("0.###"); // Z 坐标
                newRow.Cells["ParameterT"].Value = defaultT; // 参数 T
                newRow.Cells["SpeedV"].Value = defaultSpeed; // 速度 V
                newRow.Cells["ExtraInfo0"].Value = extraInfo; // 其它 0
                                                              // 更新数据源列表（保持数据同步）
                _motionCommands.Add(new MotionCommand
                {
                    LineNumber = newRowIndex + 1,
                    CommandType = commandType,
                    X = currentX,
                    Y = currentY,
                    Z = currentZ,
                    Speed = defaultSpeed
                    // 可补充 ParameterT 等其他参数
                });
                // 自动定位到新行
                dgvMotionCommands.CurrentCell = newRow.Cells["Command"];
                dgvMotionCommands.FirstDisplayedScrollingRowIndex = newRowIndex;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"添加指令失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// 从带格式的位置字符串中提取数值（如 "X 轴：123.45 mm" → 123.45）
        /// </summary>
        /// <param name="positionStr">原始位置字符串</param>
        /// <param name="value">提取的数值</param>
        /// <returns>是否提取成功</returns>
        private bool TryExtractPosition(string positionStr, out double value)
        {
            value = 0;
            if (string.IsNullOrEmpty(positionStr))
                return false;
            // 步骤 1：移除 "X 轴："、"Y 轴："、"Z 轴：" 前缀（通过查找第一个冒号的位置）
            int colonIndex = positionStr.IndexOf('：'); // 注意是中文冒号
            if (colonIndex == -1)
                return false;
            // 步骤 2：移除 "mm" 后缀
            string numberPart = positionStr.Substring(colonIndex + 1).Trim().Replace("mm", "").Trim();
            // 步骤 3：转换为数值
            return double.TryParse(numberPart, out value);
        }

        private void btnSaveCommands_Click(object sender, EventArgs e)
        {
            SaveMotionCommands();
        }

        private void btnDeleteCommand_Click(object sender, EventArgs e)
        {
            if (dgvMotionCommands.SelectedRows.Count <= 0)
            {
                MessageBox.Show("请先选中要删除的行", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("确定要删除选中的运动指令吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // 从数据源中移除选中行
                foreach (DataGridViewRow row in dgvMotionCommands.SelectedRows)
                {
                    if (!row.IsNewRow)
                    {
                        _motionCommands.RemoveAt(row.Index);
                    }
                }
                // 重新编号并刷新表格
                for (int i = 0; i < _motionCommands.Count; i++)
                {
                    _motionCommands[i].LineNumber = i + 1;
                }
                RefreshMotionGridView();
            }
        }

        private void btnExecute_Click(object sender, EventArgs e)
        {
            // 执行插补运动（调用插补逻辑）
            if (_motionCommands.Count == 0)
            {
                MessageBox.Show("没有可执行的运动指令", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("是否开始执行运动指令？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ExecuteInterpolation();
            }
        }
        #endregion

        #region 插补执行逻辑
        /// <summary>
        /// 执行插补运动
        /// </summary>
        private void ExecuteInterpolation()
        {
            // 这里调用实际的插补执行逻辑
            // 可参考之前的分段插补思路，遍历_motionCommands执行
            try
            {
                

                // 模拟插补执行（实际项目中替换为真实运动控制逻辑）
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"插补执行错误：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        private void btnrefreshprm_Click(object sender, EventArgs e)
        {
            RefreshMotionGridView();
        }

        /// <summary>
        /// 执行表格中的线段运动（逐行调用 MoveXYZ）
        /// </summary>
        public void ExecuteMotionFromTable()
        {
            List<(float x, float y, float z)> points = new List<(float x, float y, float z)>();

            // 1. 从表格提取坐标点（跳过空行/新行）
            foreach (DataGridViewRow row in dgvMotionCommands.Rows)
            {
                if (row.IsNewRow) continue; // 跳过DataGridView自动添加的空行

                // 检查单元格是否有值（避免空引用）
                if (row.Cells["CoordinateX"].Value == null ||
                    row.Cells["CoordinateY"].Value == null ||
                    row.Cells["CoordinateZ"].Value == null)
                {
                    MessageBox.Show($"第 {row.Index + 1} 行坐标为空，请完善数据！", "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                try
                {
                    // 解析坐标（转为float）
                    float x = float.Parse(row.Cells["CoordinateX"].Value.ToString());
                    float y = float.Parse(row.Cells["CoordinateY"].Value.ToString());
                    float z = float.Parse(row.Cells["CoordinateZ"].Value.ToString());

                    points.Add((x, y, z)); // 存入坐标列表
                }
                catch (FormatException ex)
                {
                    MessageBox.Show($"第 {row.Index + 1} 行坐标格式错误：{ex.Message}", "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // 2. 检查至少需要 2 个点（才能形成线段）
            if (points.Count < 2)
            {
                MessageBox.Show("至少需要 2 个点才能执行线段运动！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 3. 逐段执行线段运动（从第 2 个点开始，与前一个点形成线段）
            for (int i = 1; i < points.Count; i++)
            {
                var startPoint = points[i - 1]; // 起点（前一行坐标）
                var endPoint = points[i];       // 终点（当前行坐标）

                
                GlobalObjects.controller.StartDownLoad(ControllerHelper.DL_DI());
                // 调用 MoveXYZ 移动到终点（假设函数会自动走直线）
                OperateResult result = GlobalObjects.zmotion.MoveXYZ(endPoint.x, endPoint.y, endPoint.z);
                GlobalObjects.controller.StartDownLoad(ControllerHelper.DL_DI());



                // 4. 检查运动结果
                if (!result.IsSuccess)
                {
                    MessageBox.Show($"第 {i} 段运动失败：{result.Message}", "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break; // 终止后续运动
                }

                // （可选）如果运动需要时间，这里加延迟等待完成
                // 例如：Thread.Sleep(500); // 简单延迟（需引用 System.Threading）
                // 更优雅的方式是用异步等待，取决于 MoveXYZ 的实现
            }

            //MessageBox.Show("所有线段运动执行完成！", "提示",
            //    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

}



