using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZmcTest02.Tools;

namespace ZmcTest02.Models
{
    public class SysConfig
    {
        public SysConfig()
        {
            
        }
        //运动控制卡
        public string IPAddress { get; set; }

        //轴号设置
        public int XAxisNo { get; set; }

        public int YAxisNo { get; set; }

        public int ZAxisNo { get; set; }

        //输入信号
        public int XLimitPos { get; set; }

        public int XLimitNeg { get; set; }

        public int YLimitPos { get; set; }

        public int YLimitNeg { get; set; }

        public int ZLimitPos { get; set; }

        public int ZLimitNeg { get; set; }

        //速度设置
        public float XMoveVel { get; set; }

        public float YMoveVel { get; set; }

        public float ZMoveVel { get; set; }

        // 输入项配置（对应dgvInput）
        public int InputStartButton { get; set; }
        public int InputStopButton { get; set; } 
        public int InputPauseButton { get; set; }
        public int InputEmergencyStop { get; set; } 
        public int InputResetButton { get; set; } 

        // 输出项配置（对应dgvOutput）
        public int OutputRedLight { get; set; } 
        public int OutputYellowLight { get; set; } 
        public int OutputGreenLight { get; set; } 
        public int OutputGlueValve { get; set; } 

        //武藏

        public string controllerPort { get; set; }
        public string controllerBaudRate { get; set; }


        public static SysConfig LoadSysConfig()
        {

            //string info = IniConfigHelper.ReadIniData("系统配置", "系统配置", "", Application.StartupPath + "\\config.ini");
            string info = IniConfigHelper.ReadIniData("系统配置", "系统配置", "", Path.Combine( Application.StartupPath , "config.ini"));

            if (info.Length > 0)
            {
                return JsonHelper.JSONToEntity<SysConfig>(info);
            }
            else
            {
                //创建一个默认的数据
                return new SysConfig()
                {
                    IPAddress = "127.0.0.1",
                    XAxisNo = 0,
                    YAxisNo = 1,
                    ZAxisNo = 2,
                    XLimitPos = 21,
                    XLimitNeg = 31,
                    YLimitPos = 22,
                    YLimitNeg = 32,
                    ZLimitPos = 23,
                    ZLimitNeg = 33,
                    XMoveVel = 100.0f,
                    YMoveVel = 100.0f,
                    ZMoveVel = 100.0f,
                    InputStartButton = 11,
                    InputStopButton = 12,
                    InputPauseButton = 13,
                    InputEmergencyStop = 14,
                    InputResetButton = 15,
                    OutputRedLight = 11,
                    OutputYellowLight = 12,
                    OutputGreenLight = 13,
                    OutputGlueValve = 14,
                    controllerPort = "COM3",
                    controllerBaudRate = "57600"
                };

            }



        }
    }
}
