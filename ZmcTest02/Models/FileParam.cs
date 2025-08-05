using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZmcTest02.Tools;

namespace ZmcTest02.Models
{
    public class FileParam
    {
        public string FileName { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime ModifTime { get; set; }
        public int PathCount { get; set; }
        public MarkPointType MarkType { get; set; }

        public List<MotionCommand> MotionCommands { get; set; } = new List<MotionCommand>();

        public string MarkTypeDescription
        {
            get
            {
                var field = MarkType.GetType().GetField(MarkType.ToString());
                var attribute = (DescriptionAttribute)Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));
                return attribute == null ? MarkType.ToString() : attribute.Description;
            }
        }


        public static FileParam LoadFileParam(string iniFilePath)
        {
            string info = IniConfigHelper.ReadIniData("文件信息", "文件信息", "", iniFilePath);

            if (!string.IsNullOrEmpty(info))
            {
                return JsonHelper.JSONToEntity<FileParam>(info);
            }
            else
            {
                // 构造默认参数（此处也可设置默认时间为当前时间）
                //return new FileParam()
                //{
                //    FileName = Path.GetFileName(iniFilePath).Substring(0, Path.GetFileName(iniFilePath).Length - 4),
                //    CreateTime = File.GetCreationTime(iniFilePath),
                //    ModifTime = File.GetLastWriteTime(iniFilePath),
                //    PathCount = 0,
                //    MarkType = MarkPointType.None
                //}; 
                return null;
            }
        }
    }

    public enum MarkPointType
    {
        [Description("无 Mark 点")]
        None = 0,

        [Description("单 Mark 点 一次只拍一个产品")]
        SingleOne = 1,

        [Description("双 Mark 点 多次拍多个产品")]
        DoubleMulti = 2
    }

    

}
