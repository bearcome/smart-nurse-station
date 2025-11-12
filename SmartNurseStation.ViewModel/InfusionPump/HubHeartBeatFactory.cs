namespace SmartNurseStation.ViewModel.InfusionPump
{
    ///为了集线器与PC一直保持同步，当设备无变化参数需要上传的时候，集线器将发送ID为0xff的固定空闲数据帧：
    ///固定格式  0xfe 0xee 0xff 0x00 0xef


    public class HubHeartBeatFactory
    {
        private static readonly byte[] HeartBeatData = new byte[] { 0xfe, 0xee, 0xff, 0x00, 0xef };

        public static bool IsMatch(byte[] data)
        {
            if (data.Length != HeartBeatData.Length) //&& //HeartBeatData.Intersect(data);
            {
                return false;
            }
            //验证校验码即可
            return data[4] == HeartBeatData[4];
            //for (int i = 0; i < data.Length; i++)
            //{
            //    if (data[i] != HeartBeatData[i])
            //        return false;
            //}
            //return true;

        }

        
    }
}
