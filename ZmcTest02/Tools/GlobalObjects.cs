using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZmcTest02.Models;

namespace ZmcTest02.Tools
{
    public static class GlobalObjects
    {
        public static ZmotionEx zmotion = new ZmotionEx();

        public static SysConfig sysConfig = new SysConfig();

        public static ControllerHelper controller; 

        public static MotionCommand motionCommand = new MotionCommand();

        // 用户点胶计数
        public static string[] userCountPacket = new string[] {"",""};

        public static FileParam fileParam = new FileParam();




        // 窗体
        public static FrmMain frmMain = new FrmMain();
        public static FrmParameters frmParameters = new FrmParameters();
        public static FrmTest frmTest = new FrmTest();
        public static FrmFiles frmFiles = new FrmFiles();
        public static FrmProduction frmProduction = new FrmProduction();
        public static FrmProgram frmProgram = new FrmProgram();
        public static FrmCreateFile frmCreateFile = new FrmCreateFile();


        

        static GlobalObjects()
        {
            try
            {
                sysConfig = SysConfig.LoadSysConfig();

                zmotion.XAxis = sysConfig.XAxisNo;
                zmotion.YAxis = sysConfig.YAxisNo;
                zmotion.ZAxis = sysConfig.ZAxisNo;

                zmotion.XLimitPos = sysConfig.XLimitPos;
                zmotion.XLimitNeg = sysConfig.XLimitNeg;
                zmotion.YLimitPos = sysConfig.YLimitPos;
                zmotion.YLimitNeg = sysConfig.YLimitNeg;
                zmotion.ZLimitPos = sysConfig.ZLimitPos;
                zmotion.ZLimitNeg = sysConfig.ZLimitNeg;
                zmotion.XMoveVel = sysConfig.XMoveVel;
                zmotion.YMoveVel = sysConfig.YMoveVel;
                zmotion.ZMoveVel = sysConfig.ZMoveVel;


            }
            catch (Exception ex)
            {
                MessageBox.Show("系统配置未加载："+ex.Message);
            }
            
        }
        


    }
}
