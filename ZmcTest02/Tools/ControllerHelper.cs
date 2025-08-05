using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZmcTest02.Tools
{
    public class ControllerHelper
    {


        // 控制字符定义
        public const byte ENQ = 0x05; // Enquiry
        public const byte ACK = 0x06; // Acknowledge
        public const byte EOT = 0x04; // End of Transmission
        public const byte STX = 0x02; // Start of Text
        public const byte ETX = 0x03; // End of Text
        public const byte CAN = 0x18; // Cancel

        public bool _isRunning = false;
        private readonly object _commLock = new object(); // 全局同一个锁
        public SerialPort _serialPort;
        private Thread uploadThread;
        private Thread downloadThread;

        //public Thread _thread;


        public ControllerHelper(string portName, int baudRate)
        {
            _serialPort = new SerialPort(portName, baudRate);
            _serialPort.Parity = Parity.None;
            _serialPort.DataBits = 8;
            _serialPort.StopBits = StopBits.One;
            _serialPort.ReadTimeout = 2000;
            _serialPort.WriteTimeout = 1000;

        }
        public void Open()
        {
            if(!_serialPort.IsOpen) _serialPort.Open();
            LogHelper.AddLog("串口已打开");
        }

        public void Stop()
        {
            _isRunning = false;

            // 等待上传线程结束
            if (uploadThread != null && uploadThread.IsAlive)
            {
                LogHelper.AddLog("等待上传线程结束...");
                uploadThread.Join();
            }

            // 等待下载线程结束
            if (downloadThread != null && downloadThread.IsAlive)
            {
                LogHelper.AddLog("等待下载线程结束...");
                downloadThread.Join();
            }

            // 串口关闭
            if (_serialPort.IsOpen)
            {
                _serialPort.Close();
                LogHelper.AddLog("串口已关闭");
            }

            LogHelper.AddLog("武藏控制器连接已停止");
        }


        public void StartDownLoad(byte[] packet)
        {
            _isRunning = false; // 标记传输结束  
            downloadThread = new Thread(() => DownLoadThread(packet));
            downloadThread.IsBackground = true;
            downloadThread.Start();
        }

        private void DownLoadThread(byte[] packet)
        {
            lock (_commLock)
            {
                try
                {


                    //第一回合
                    //LogHelper.AddLog("发送ENQ");

                    _serialPort.Write(new byte[] { ENQ }, 0, 1);

                    Thread.Sleep(50);
                    if (_serialPort.ReadByte() != ACK)
                    {
                        //LogHelper.AddLog("接收ACK失败");
                        return;
                    }
                    //LogHelper.AddLog("接收ACK成功,发送Dl数据包");

                    //第二回合
                    _serialPort.Write(packet, 0, packet.Length);
                    //LogHelper.AddLog("等待接收数据包");
                    Thread.Sleep(50);
                    byte[] buffer = new byte[64];
                    if (_serialPort.BytesToRead > 0)
                    {
                        var count = _serialPort.Read(buffer, 0, buffer.Length);
                        //LogHelper.AddLog($"实际收到 {count} 字节: {BitConverter.ToString(buffer, 0, count)}");
                        var dataPacket = ParsePacket(buffer);
                        var command = dataPacket[0];
                        var data = dataPacket[1];
                        //LogHelper.AddLog($"收到命令: {command}");
                        //LogHelper.AddLog($"收到数据: {data}");
                    }

                    ////第三回合
                    //LogHelper.AddLog("发送EOT");
                    _serialPort.Write(new byte[] { EOT }, 0, 1);
                    //LogHelper.AddLog("结束通讯");
                }
                catch (TimeoutException)
                {
                    //LogHelper.AddLog("接收超时，通信失败。");
                }
                catch (Exception ex)
                {
                   // LogHelper.AddLog("发生异常：" + ex.Message);
                }
                //finally
                //{
                //    if (_serialPort.IsOpen) _serialPort.Close();
                //}
            }
        }
        //开始上传
        public void StartUpLoad(byte[] packet)
        {
            _isRunning = true;
            uploadThread = new Thread(() => UpLoadThread(packet));
            uploadThread.IsBackground = true;
            uploadThread.Start();


        }

        private void UpLoadThread(byte[] packet)
        {
            lock (_commLock)
            {
                string[] dataPacket = null;
                try
                {
                    _isRunning = true;


                    //第一回合
                    //LogHelper.AddLog("发送ENQ");
                    _serialPort.Write(new byte[] { ENQ }, 0, 1);
                    Thread.Sleep(50);
                    if (_serialPort.ReadByte() != ACK)
                    {
                        //LogHelper.AddLog("接收ACK失败");
                        return;
                    }
                    //LogHelper.AddLog("接收ACK成功,发送Ul数据包");
                    //第二回合
                    _serialPort.Write(packet, 0, packet.Length);
                    //LogHelper.AddLog("等待接收数据包");
                    Thread.Sleep(50);
                    byte[] buffer = new byte[64];
                    if (_serialPort.BytesToRead > 0)
                    {
                        var count = _serialPort.Read(buffer, 0, buffer.Length);
                        //LogHelper.AddLog($"实际收到 {count} 字节: {BitConverter.ToString(buffer, 0, count)}");
                        dataPacket = ParsePacket(buffer);
                        var command = dataPacket[0];
                        if (!"A0".Equals(command))
                        {
                            //LogHelper.AddLog("收到不是A0命令");
                            return;
                        }
                    }
                    //第三回合
                    //发送ack

                    //LogHelper.AddLog("发送ACK");
                    _serialPort.Write(new byte[] { ACK }, 0, 1);
                    //LogHelper.AddLog("等待接收数据包");
                    Thread.Sleep(50);
                    if (_serialPort.BytesToRead > 0)
                    {
                        var count = _serialPort.Read(buffer, 0, buffer.Length);
                        //LogHelper.AddLog($"实际收到 {count} 字节: {BitConverter.ToString(buffer, 0, count)}");
                        dataPacket = ParsePacket(buffer);
                        //
                        GlobalObjects.userCountPacket = dataPacket;
                        var command = dataPacket[0];
                        var data = dataPacket[1];
                        //LogHelper.AddLog($"收到命令: {command}");
                        //LogHelper.AddLog($"收到数据: {data}");
                    }
                    //第四回合
                    //LogHelper.AddLog("发送EOT");
                    _serialPort.Write(new byte[] { EOT }, 0, 1);
                    //LogHelper.AddLog("结束通讯");
                    //获取数据包


                }
                catch (Exception e)
                {
                    LogHelper.AddLog(e.Message);
                    throw;
                }
                //finally
                //{
                //    _isRunning = false;
                //}
            }
        }

        /// <summary>
        /// 解析数据包
        /// </summary>
        /// <param name="packetBytes"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        /// <exception cref="ArgumentException"></exception>
        private static string[] ParsePacket(byte[] packetBytes)
        {
            //if (packetBytes == null || packetBytes.Length < 7)
            if (packetBytes == null || packetBytes.Length < 10)
            {
                throw new Exception("数据包太短，无法解析");
            }

            if (packetBytes[0] != STX)
            {
                throw new Exception("数据包格式错误，缺少起始标志");
            }

            var packetCount = 0;
            for (int i = 0; i < packetBytes.Length; i++)
            {
                if (packetBytes[i] == 0)
                {
                    packetCount = i;
                    break;
                }
            }
            //判断etx
            if (packetBytes[packetCount - 1] != ETX)
            {
                throw new Exception("数据包格式错误，缺少结束标志");
            }
            var charCountStr = Encoding.ASCII.GetString(packetBytes, 1, 2);
            if (!int.TryParse(charCountStr, NumberStyles.HexNumber, null, out var dataLen))
                throw new ArgumentException("字符数量格式错误");
            var command = Encoding.ASCII.GetString(packetBytes, 3, 2);
            var dataLength = dataLen - 2;
            var data = dataLength > 0 ? Encoding.ASCII.GetString(packetBytes, 5, dataLength) : "";
            var lrcStr = Encoding.ASCII.GetString(packetBytes, 5 + dataLength, 2);
            var expectedLrc = CalcLRC(charCountStr, command, data);
            if (!string.Equals(lrcStr, expectedLrc, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException($"LRC 校验失败，应为 {expectedLrc}，但实际为 {lrcStr}");
            string[] dataPacket = { command, data };
            return dataPacket;
        }



        /// <summary>
        ///     构造标准 RS232 数据包：
        ///     STX + 长度(2位HEX) + 命令(2字符) + 数据(可变, 默认2个空格) + 校验(2位HEX LRC) + ETX
        /// </summary>
        /// <param name="command">2字符命令，如 "DI"</param>
        /// <param name="data">可变长度数据，如 "" 或 null 时，自动当作两个空格处理</param>
        /// <returns>完整的 byte[] 数据包</returns>
        public static byte[] BuildPacket(string command, string data)
        {
            if (string.IsNullOrEmpty(command) || command.Length != 2)
                throw new ArgumentException("命令必须是 2 个字符", nameof(command));

            //// 如果没有传 data，则用两个空格填充
            //if (string.IsNullOrEmpty(data))
            //    data = new string(' ', 2);

            // 计算命令+数据总长度（字节数），格式化为 2 位大写十六进制
            var lengthValue = command.Length + data.Length;
            var charCount = lengthValue.ToString("X2"); // e.g. "04"

            // 计算 LRC 校验：对 “长度+命令+数据” 部分所有字节求和，取反加一，再取低 8 位
            var lrc = CalcLRC(charCount, command, data);

            // 拼接：STX + 长度 + 命令 + 数据 + LRC + ETX
            var packetStr = $"{(char)STX}{charCount}{command}{data}{lrc}{(char)ETX}";
            return Encoding.ASCII.GetBytes(packetStr);
        }
        /// <summary>
        ///     计算 LRC 校验：对 charCountStr+command+data 求和，取反加一，返回 2 位大写 HEX
        /// </summary>
        public static string CalcLRC(string charCountStr, string command, string data)
        {
            var sum = 0;
            foreach (var c in charCountStr + command + data) sum += (byte)c;

            var lrc = (byte)((~sum + 1) & 0xFF);
            return lrc.ToString("X2");
        }



        /// <summary>
        ///     吐出请求。为手动模式时，在第 1 次发送时开始吐出，第 2 次发送时结束吐出。为定时 模式时，1 次发送即开始按设置时间执行吐出。
        /// </summary>
        /// <returns></returns>
        public static byte[] DL_DI()
        {
            return BuildPacket("DI", "  ");

        }

        /// <summary>
        /// 上载用户计数器的值
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static byte[] UL_16()
        {
            return BuildPacket("UL", "000D16");
        }
        

    }
}
