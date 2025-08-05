using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ZmcTest02.Tools
{
    public class IniConfigHelper
    {
        public static string filePath = string.Empty;

        # region API函数声明

        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);
        //需要调用GetPrivateProfileString的重载
        [DllImport("kernel32", EntryPoint = "GetPrivateProfileString")]
        private static extern long GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);
        [DllImport("kernel32", EntryPoint = "GetPrivateProfileString")]
        private static extern uint GetPrivateProfileStringA(string section, string key, string def, byte[] retVal, int size, string filePath);

        #endregion


        /// <summary>
        /// 读取INI文件中的所有节（Section）名称
        /// </summary>
        /// <param name="iniFilename">INI文件的完整路径</param>
        /// <returns>包含所有节名称的字符串列表</returns>
        public static List<string> ReadSections(string iniFilename)
        {
            List<string> result = new List<string>();
            byte[] buf = new byte[65536];
            // 调用Windows API获取所有节名称，结果以连续的字符串形式存储在缓冲区中，每个字符串以null字符分隔
            uint len = GetPrivateProfileStringA(null, null, null, buf, buf.Length, iniFilename);
            int j = 0;
            // 遍历缓冲区，按null字符分割出各个节名称并添加到结果列表中
            for (int i = 0; i < len; i++)
                if (buf[i] == 0)
                {
                    result.Add(Encoding.Default.GetString(buf, j, i - j));
                    j = i + 1;
                }
            return result;
        }

        /// <summary>
        /// 读取INI文件中指定节下的所有键（Key）名称
        /// </summary>
        /// <param name="SectionName">要读取的节名称</param>
        /// <param name="iniFilename">INI文件的完整路径</param>
        /// <returns>包含指定节下所有键名称的字符串列表</returns>
        public static List<string> ReadKeys(string SectionName, string iniFilename)
        {
            List<string> result = new List<string>();
            byte[] buf = new byte[65536];
            // 调用Windows API获取指定节下的所有键名称，结果以连续的字符串形式存储在缓冲区中，每个字符串以null字符分隔
            uint len = GetPrivateProfileStringA(SectionName, null, null, buf, buf.Length, iniFilename);
            int j = 0;
            // 遍历缓冲区，按null字符分割出各个键名称并添加到结果列表中
            for (int i = 0; i < len; i++)
                if (buf[i] == 0)
                {
                    result.Add(Encoding.Default.GetString(buf, j, i - j));
                    j = i + 1;
                }
            return result;
        }

        #region 读Ini文件

        public static string ReadIniData(string Section, string Key, string NoText)
        {
            return ReadIniData(Section, Key, NoText, filePath);
        }
        public static string ReadIniData(string Section, string Key, string NoText, string iniFilePath)
        {
            if (File.Exists(iniFilePath))
            {
                StringBuilder temp = new StringBuilder(2048);
                GetPrivateProfileString(Section, Key, NoText, temp, 2048, iniFilePath);
                return temp.ToString();
            }
            else return string.Empty;
        }

        #endregion

        #region 写Ini文件

        public static bool WriteIniData(string Section, string Key, string Value)
        {
            return WriteIniData(Section, Key, Value, filePath);
        }

        public static bool WriteIniData(string Section, string Key, string Value, string iniFilePath)
        {
            long OpStation = WritePrivateProfileString(Section, Key, Value, iniFilePath);
            if (OpStation == 0)
                return false;
            else return true;
        }
        #endregion
    }
}
