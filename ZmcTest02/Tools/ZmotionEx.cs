using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using zmcTest.Models;


namespace ZmcTest02.Tools
{
    public class ZmotionEx: Zmotion
    {
        //轴号设置
        public int XAxis =0;
        public int YAxis =1;
        public int ZAxis =2;
        //运动速度
        public float XMoveVel = 10.0f;
        public float YMoveVel = 10.0f;
        public float ZMoveVel = 10.0f;
        //输入信号
        public int XLimitNeg = 20;
        public int XLimitPos = 21;
        public int YLimitNeg = 22;
        public int YLimitPos = 23;
        public int ZLimitPos = 24;
        public int ZLimitNeg = 25;
        //输出信号

        #region 初始化板卡

        public OperateResult InitCard()
        {
            int initStatus = -1;
            while (true)
            {
                initStatus = GetInitStatus();
                bool completed = initStatus >= 1;

                if (completed)
                {
                    break;
                }
                else
                {
                    return OperateResult.CreateFailResult("获取初始化状态超时！");
                }
            }
            if(initStatus == 1)
            {
                return new OperateResult(true, "检测到轴数：" + GetTotalAxisnum());
            }
            else
            {
                return OperateResult.CreateFailResult("未知错误原因");
            }

        }

        #endregion

        #region 轴回原点
        public OperateResult ZeroZ()
        {
            var result = DirectZeroAxis(ZAxis, ZMoveVel, ZMoveVel * 0.1f, ZLimitNeg, 0.0f, ZMoveVel * 10, ZMoveVel * 10);

            if (result.IsSuccess)
            {
                return WaitHomeStop(ZAxis);
            }
            return result;
        }
        public OperateResult ZeroX()
        {
            var result = BUSZeroAxis(XAxis, XMoveVel, XMoveVel * 0.1f, 0.0f, 17);

            if (result.IsSuccess)
            {
                return WaitBusHomeStop(XAxis);
            }
            return result;
        }
        public OperateResult ZeroY()
        {
            var result = BUSZeroAxis(YAxis, YMoveVel, YMoveVel * 0.1f, 0.0f, 17);

            if (result.IsSuccess)
            {
                return WaitBusHomeStop(YAxis);
            }
            return result;
        }
        public OperateResult ZeroAll()
        {
            
            var tasks = new List<Task<OperateResult>>
            {
                Task.Run(() =>
                {
                    return ZeroZ();
                }),
                Task.Run(() =>
                {
                    return ZeroX();
                }),
                Task.Run(() =>
                {
                    return ZeroY();
                })
            };

            var result = Task.WhenAll(tasks).GetAwaiter().GetResult();

            //如果任意一个有问题，就直接返回
            foreach (var item in result)
            {
                if (item.IsSuccess == false)
                {
                    return item;
                }
            }

            return OperateResult.CreateSuccessResult();
        }
        #endregion

        #region 移动封装
        public OperateResult MoveXY(float x, float y)
        {
            return MoveLineAbs(new int[] { XAxis, YAxis }, new float[] { x, y }, XMoveVel, XMoveVel * 10, XMoveVel * 10);
        }

        public OperateResult MoveXYZ (float x, float y, float z)
        {
            return MoveLineAbs(new int[] { XAxis, YAxis, ZAxis }, new float[] { x, y, z }, XMoveVel, XMoveVel * 10, XMoveVel * 10);
        }

        public OperateResult MoveXYRelative(float x, float y)
        {
            return MoveLineRelative(new int[] { XAxis, YAxis }, new float[] { x, y }, XMoveVel, XMoveVel * 10, XMoveVel * 10);
        }

        public OperateResult MoveZ1(float z)
        {
            return MoveAbs(ZAxis, ZMoveVel, z, 0.0f, ZMoveVel * 10, ZMoveVel * 10, 100);
        }
        #endregion

        #region 伺服使能

        public bool GetXAxisEnable()
        {
            return GetEnable(XAxis);
        }

        public bool GetYAxisEnable()
        {
            return GetEnable(YAxis);
        }

        public OperateResult SetXAxisEnable(bool enable)
        {
            return SetEnable(XAxis, enable);
        }

        public OperateResult SetYAxisEnable(bool enable)
        {
            return SetEnable(YAxis, enable);
        }

        #endregion

        #region  获取限位信号
        public bool GetXLimitPos()
        {
            return GetInput(XLimitPos);
        }

        public bool GetXLimitNeg()
        {
            return GetInput(XLimitNeg);
        }

        public bool GetYLimitPos()
        {
            return GetInput(YLimitPos);
        }

        public bool GetYLimitNeg()
        {
            return GetInput(YLimitNeg);
        }

        public bool GetZ1LimitPos()
        {
            return GetInput(ZLimitPos);
        }

        public bool GetZ1LimitNeg()
        {
            return GetInput(ZLimitNeg);
        }

        #endregion

        #region 获取实时位置

        public string GetXPos()
        {
            return "X轴：" + GetPos(XAxis).ToString("f2") + " mm";
        }

        public string GetYPos()
        {
            return "Y轴：" + GetPos(YAxis).ToString("f2") + " mm";
        }
        public string GetZPos()
        {
            return "Z轴：" + GetPos(ZAxis).ToString("f2") + " mm";
        }

        #endregion
    }
}
