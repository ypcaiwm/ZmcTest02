namespace ZmcTest02.Tools
{
    /// <summary>
    /// 串口通讯管理类
    /// </summary>
    public class SerialCommManager
    {
        private readonly object _commLock = new object();


        public SerialCommManager()
        {
            
        }

        public void Upload(byte[] packet)
        {
            lock (_commLock)
            {
               GlobalObjects.controller.StartUpLoad(packet);
            }
        }

        public void Download(byte[] packet)
        {
            lock (_commLock)
            {
                GlobalObjects.controller.StartDownLoad(packet);
            }
        }
    }
}