using SmartNurseStation.ViewModel.InfusionPump.Model;

namespace SmartNurseStation.ViewModel.InfusionPump
{
    ///PC端下发设置参数格式:
    ///   包头      泵网络ID   功能码     参数检索    数据大小    数据      校验码
    ///0xfd,0xdd	1字节	    0xfe	    2字节	    1字节     N字节     1字节
    ///参数检索2个字节16个位，分别代表不同参数，1表示选中，0表示未选中。传输先低后高

    public class PumpConfigFactory
    {
        private static readonly List<WriteProtocolItem> Items = new();
        static PumpConfigFactory()
        {
            Items.Add(new WriteProtocolItem
            {
                Flag = 0,
                Length = 1,
                Generate = (status) => { return new Memory<byte>(new byte[] { (byte)status.Pipe }); },
                ExecuteUpdate = (status,argStatus) => { status.Pipe = argStatus.Pipe; },
                IsChanged = (n, o) => n.Pipe != o.Pipe
            });
            Items.Add(new WriteProtocolItem
            {
                Flag = 1,
                Length = 2,
                Generate = (status) => { return new Memory<byte>(BitConverter.GetBytes(status.FlowVelocity).Reverse().ToArray()); },
                ExecuteUpdate = (status, argStatus) => { status.FlowVelocity = argStatus.FlowVelocity; },
                IsChanged = (n, o) => n.FlowVelocity != o.FlowVelocity
            });

            Items.Add(new WriteProtocolItem
            {
                Flag = 2,
                Length = 2,
                Generate = (status) => { return new Memory<byte>(BitConverter.GetBytes(status.DropVelocity).Reverse().ToArray()); },
                ExecuteUpdate = (status, argStatus) => {
                    status.DropVelocity = argStatus.DropVelocity;
                },
                IsChanged = (n, o) => n.DropVelocity != o.DropVelocity
            });
            Items.Add(new WriteProtocolItem
            {
                Flag = 3,
                Length = 2,
                Generate = (status) => { return new Memory<byte>(BitConverter.GetBytes(status.Preset).Reverse().ToArray()); },
                ExecuteUpdate = (status, argStatus) => { status.Preset = argStatus.Preset; },
                IsChanged = (n, o) => n.Preset != o.Preset
            });
            Items.Add(new WriteProtocolItem
            {
                Flag = 4,
                Length = 2,
                Generate = (status) => { return new Memory<byte>(BitConverter.GetBytes(status.Cumulative).Reverse().ToArray()); },
                ExecuteUpdate = (status, argStatus) => { status.Cumulative = argStatus.Cumulative; },
                IsChanged = (n, o) => n.Cumulative != o.Cumulative
            });
            Items.Add(new WriteProtocolItem
            {
                Flag = 5,
                Length = 1,
                Generate = (status) => { return new Memory<byte>(new byte[] { (byte)status.Heating }); },
                ExecuteUpdate = (status, argStatus) => { status.Heating = argStatus.Heating; },
                IsChanged = (n, o) => n.Heating != o.Heating
            });

            Items.Add(new WriteProtocolItem
            {
                Flag = 6,
                Length = 1,
                Generate = (status) => { return new Memory<byte>(new byte[] { (byte)status.WhichBottle }); },
                ExecuteUpdate = (status, argStatus) => { status.WhichBottle = argStatus.WhichBottle; },
                IsChanged = (n, o) => n.WhichBottle != o.WhichBottle
            });
            Items.Add(new WriteProtocolItem
            {
                Flag = 7,
                Length = 1,
                Generate = (status) => { return new Memory<byte>(new byte[] { (byte)status.TotalBottle }); },
                ExecuteUpdate = (status, argStatus) => { status.TotalBottle = argStatus.TotalBottle; },
                IsChanged = (n, o) => n.TotalBottle != o.TotalBottle
            });

            Items.Add(new WriteProtocolItem
            {
                Flag = 8,
                Length = 2,
                Generate = (status) => { return new Memory<byte>(BitConverter.GetBytes(status.TimeValue).Reverse().ToArray()); },
                ExecuteUpdate = (status, argStatus) => { status.TimeValue = argStatus.TimeValue; },
                IsChanged = (n, o) => n.TimeValue != o.TimeValue
            });

            Items.Add(new WriteProtocolItem
            {
                Flag = 9,
                Length = 10,
                Generate = (status) =>
                {
                    var res = new byte[10];
                    var data = Encoding.GetEncoding("gbk").GetBytes(status.PatientName);
                    if (data.Length >= 10)
                        return new Memory<byte>(data, 0, 10);
                    else
                    {
                        data.CopyTo(res, 0);
                        return new Memory<byte>(res);
                    }
                },
                ExecuteUpdate = (status, argStatus) => { status.PatientName = argStatus.PatientName; },
                IsChanged = (n, o) => n.PatientName != o.PatientName
            });
            Items.Add(new WriteProtocolItem
            {
                Flag = 10,
                Length = 10,
                Generate = (status) =>
                {
                    var res = new byte[10];
                    var data = Encoding.ASCII.GetBytes(status.PatientIdentify);
                    if (data.Length >= 10)
                        return new Memory<byte>(data, 0, 10);
                    else
                    {
                        data.CopyTo(res, 0);
                        return new Memory<byte>(res);
                    }
                },
                ExecuteUpdate = (status, argStatus) => { status.PatientIdentify = argStatus.PatientIdentify; },
                IsChanged = (n, o) => n.PatientIdentify != o.PatientIdentify
            });

        }

        /// <summary>
        /// 生成整套指令 只生成与原状态不同的指令
        /// </summary>
        /// <param name="id"></param>
        /// <param name="newStatus"></param>
        /// <param name="originalStatus"></param>
        /// <returns></returns>
        //public static byte[]? MakeConfig(byte id, InfusionPumpStatus newStatus, InfusionPumpStatus originalStatus)
        //{
        //    var list = new List<byte>() { 0xfd, 0xdd, id, 0xfe };
        //    var arg = new byte[2];      //检索参数
        //    byte dataLength = 0;        //数据长度
        //    var value = new List<byte>(); //数据
        //    byte checkByte = 0;
        //    foreach (var item in Items)
        //    {
        //        if (item.IsChanged(newStatus, originalStatus))
        //        {
        //            var argIndex = item.Flag / 8;
        //            arg[argIndex] |= (byte)(1 << (item.Flag % 8));
        //            dataLength += item.Length;
        //            value.AddRange(item.GenerateAction(newStatus).ToArray());
        //        }
        //    }

        //    if(dataLength==0)
        //        return null;

        //    list.AddRange(arg);
        //    list.Add(dataLength);
        //    list.AddRange(value);
        //    list.ForEach(item => checkByte ^= item);
        //    list.Add(checkByte);

        //    return list.ToArray();
        //}

        /// <summary>
        /// 生成单个配置指令
        /// </summary>
        /// <param name="id"></param>
        /// <param name="flag"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static byte[]? MakeConfig(byte id,byte flag, InfusionPumpStatus status)
        {
            var list = new List<byte>() { 0xfd, 0xdd, id, 0xfe };
            var arg = new byte[2];      //检索参数
            byte dataLength = 0;        //数据长度
            var value = new List<byte>(); //数据
            byte checkByte = 0;
            var item = Items.FirstOrDefault(item => item.Flag == flag);
            if (item == null)
                return null;


            var argIndex = item.Flag / 8;
            arg[argIndex] |= (byte)(1 << (item.Flag % 8));
            dataLength += item.Length;
            value.AddRange(item.Generate(status).ToArray());
            list.AddRange(arg);
            list.Add(dataLength);
            list.AddRange(value);
            list.ForEach(item => checkByte ^= item);
            list.Add(checkByte);

            return list.ToArray();
        }


        public static Action<InfusionPumpStatus, InfusionPumpStatus> GetAction(byte flag)
        {
            return Items.FirstOrDefault(item => item.Flag == flag).ExecuteUpdate;
        }

        /// <summary>
        /// 特殊：0xe8表示设置整个网络的设备数量
        /// 如: 0xfd 0xdd 0xff  0xe8  0x14 0x23  表示当前网络有20台设备联网
        /// </summary>
        /// <param name="count"></param>
        /// <returns></returns>
        public static byte[] MakeConfigPumpCount(byte count)
        {
            var command = new byte[6] { 0xfd, 0xdd, 0xff, 0xe8, count, 0x00 };
            byte checkByte = 0x00;
            command.Take(5).ToList().ForEach(item => checkByte ^= item);
            command[5] = checkByte;
            return command;
        }

        //如: 0xfd 0xdd 0xff  0xa5 校验 表示当前网络有新设备联网（就是软件上让集线器尽快扫描刚联进来的设备）
        //0xaa表示网络新添加了某个号的设备，让集线器尽快扫描
        public static byte[] MakeConfigNewPumpStarted()
        {
            
            var command = new byte[] { 0xfd, 0xdd, 0xff, 0xa5, 0x00 };
            byte checkByte = 0x00;
            command.Take(4).ToList().ForEach(item => checkByte ^= item);
            command[4] = checkByte;
            return command;
        }

        //如: 0xfd 0xdd 0xff  0xaa 0x0f 校验 表示当前网络15号设备已开机联网（就是软件上允许手动直接设置刚联进来的ID号）
        public static byte[] MakeConfigNewPumpStarted(byte netId)
        {
            var command = new byte[] { 0xfd, 0xdd, 0xff,  0xaa, netId, 0x00 };
            byte checkByte = 0x00;
            command.Take(5).ToList().ForEach(item => checkByte ^= item);
            command[5] = checkByte;
            return command;
        }
    }
}
