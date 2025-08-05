using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZmcTest02.Models
{

    // 单条运动指令（对应路径表格行）
    public class MotionCommand
    {
        public int LineNumber { get; set; } // 行号
        public string CommandType { get; set; } // 起点、直线
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public int Speed { get; set; } // 速度V
        // 可根据需要添加其他参数：如停留时间、胶量等
    }
}
