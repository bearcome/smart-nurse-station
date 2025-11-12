namespace SmartNurseStation.ViewModel.InfusionPump
{

    //A 当PC端收到正确数据后，向集线器返回ID+0xcc+校验：
    //    如     0xfd 0xdd 0x02 0xcc 0xee
    //表示收到该设备的正确参数数据，可以接收下一次上传数据了。

    //B 当PC端收到正确数据后，向集线器返回ID+0x7c+校验：
    //    如     0xfd 0xdd 0x02 0x7c 0x5e
    //表示收到该设备的正确参数数据，但不能接收上传数据了，PC端需要马上向集线器发送设置命令了

    //C 当PC端收到正确数据后，向集线器返回ID+0x7d+校验：
    //    如     0xfd 0xdd 0x02 0x7d 0x5f
    //表示没收到该设备的正确参数数据，接下来不能接收上传数据了，PC端需要马上向集线器发送设置命令了

    //D   注意：PC端设置命令全部发完后，需要发送ID 0xff+0x99+校验，来表示可以接收集线器重新上传数据了
    //如     0xfd 0xdd 0xff 0x99 0x46

    //特别注意的是，为了集线器与PC一直保持同步，当设备无变化参数需要上传的时候，集线器将发送ID为0xff的固定空闲数据帧：
    //固定格式  0xfe 0xee 0xff 0x00 0xef

    //PC端收到空闲帧后进行正确的应答即可：    不需要下传设置命令就不用返回任何数据
    //需要下传设置命令则返回     0xfd  0xdd  0xff  0x7e  0xa1 
    public class ServerReply
    {
        public static byte[] SuccessAndContinueReport(byte id)
        {
            return makeReplay(id, 0xcc);
        }
        public static byte[] SuccessAndReadyToPublish(byte id)
        {
            return makeReplay(id, 0x7c);
        }
        public static byte[] FailAndReadyToPublish(byte id)
        {
            return makeReplay(id, 0x7d);
        }
        public static byte[] FinishReadyToReceive()
        {
            return makeReplay(0xff, 0x99);
        }
        public static byte[] ReplyHeartBeatReadyToPublish()
        {
            return makeReplay(0xff, 0x7e);
        }

        private static byte[] makeReplay(byte id, byte func)
        {
            var reply = new byte[5] { 0xfd, 0xdd, id, func, 0x00 };
            byte checkByte = 0x00;
            reply.Take(4).ToList().ForEach(x => checkByte ^= x);
            reply[4] = checkByte;
            return reply;
        }
    }
}
