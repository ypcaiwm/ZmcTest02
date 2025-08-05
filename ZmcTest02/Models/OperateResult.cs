using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zmcTest.Models
{
    [Description("操作结果类")]
    public class OperateResult
    {
        /// <summary>
        /// 结果是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 错误描述
        /// </summary>
        public string Message { get; set; } = "UnKnownError";

        /// <summary>
        /// 错误代码
        /// </summary>
        public int ErrorCode { get; set; } = 99999;

        /// <summary>
        /// 构造方法
        /// </summary>
        public OperateResult()
        {

        }

        /// <summary>
        /// 构造方法
        /// </summary>
        /// <param name="isSuccess">操作是否成功</param>
        public OperateResult(bool isSuccess)
        {
            this.IsSuccess = isSuccess;
        }

        /// <summary>
        /// 构造方法
        /// </summary>
        /// <param name="isSuccess">操作是否成功</param>
        /// <param name="message">结果信息</param>
        public OperateResult(bool isSuccess, string message)
        {
            this.IsSuccess = isSuccess;
            this.Message = message;
        }

        /// <summary>
        /// 构造方法
        /// </summary>
        /// <param name="isSuccess">操作是否成功</param>
        /// <param name="errorCode">错误代码</param>
        /// <param name="message">结果信息</param>
        public OperateResult(bool isSuccess, int errorCode, string message)
        {
            this.IsSuccess = isSuccess;
            this.ErrorCode = errorCode;
            this.Message = message;
        }

        /// <summary>
        /// 构造方法
        /// </summary>
        /// <param name="message">结果信息</param>
        public OperateResult(string message)
        {
            this.Message = message;
        }

        /// <summary>
        /// 构造方法
        /// </summary>
        /// <param name="errorCode">错误代码</param>
        /// <param name="message">结果信息</param>
        public OperateResult(int errorCode, string message)
        {
            this.ErrorCode = errorCode;
            this.Message = message;
        }
        /// <summary>
        /// 创建一个操作成功结果
        /// </summary>
        /// <returns></returns>
        public static OperateResult CreateSuccessResult()
        {
            return new OperateResult()
            {
                IsSuccess = true,
                ErrorCode = 0,
                Message = "Success",
            };
        }

        /// <summary>
        /// 创建一个操作失败结果，带结果信息
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static OperateResult CreateFailResult(string message)
        {
            return new OperateResult()
            {
                IsSuccess = false,
                ErrorCode = 99999,
                Message = message,
            };
        }
        /// <summary>
        /// 创建一个操作失败结果，不带结果信息
        /// </summary>
        /// <returns></returns>
        public static OperateResult CreateFailResult()
        {
            return new OperateResult()
            {
                IsSuccess = false,
                ErrorCode = 99999,
                Message = "UnKnownError",
            };
        }
    }
}
