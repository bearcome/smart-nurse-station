using SmartNurseStation.ViewModel.InfusionPump.Model;

namespace SmartNurseStation.ViewModel.InfusionPump
{

    /// <summary>
    /// 集线器上传数据指令格式:
    ///   包头       泵网络ID   功能码  参数检索    数据大小       数据      校验码
    ///0xfe,0xee	   1字节	  0xf0	  3字节	     1字节         N字节	 1字节
    /// </summary>

    public class HubReport
    {
        private static readonly List<ReadProtocolItem> Items = new();

        static HubReport()
        {
            Items.Add(new ReadProtocolItem { Flag = 0, Length = 1, ReadFunc = (status, data) => {
                if (status.Pipe != (PipeEnum)data.Span[0])
                {
                    status.Pipe = (PipeEnum)data.Span[0];
                    return true;
                }
                return false;
            } });
            Items.Add(new ReadProtocolItem { Flag = 1, Length = 2, ReadFunc = (status, data) => {
                var newVal = BitConverter.ToInt16(data.ToArray().Reverse().ToArray(), 0);
                if (status.FlowVelocity != newVal)
                {
                    status.FlowVelocity = newVal;
                    return true;
                }
                return false;
            } });
            Items.Add(new ReadProtocolItem { Flag = 2, Length = 2, ReadFunc = (status, data) => {
                var newVal = BitConverter.ToInt16(data.ToArray().Reverse().ToArray(), 0);
                if (status.DropVelocity != newVal)
                {
                    status.DropVelocity = newVal;
                    return true;
                }
                return false;
            } });
            Items.Add(new ReadProtocolItem { Flag = 3, Length = 2, ReadFunc = (status, data) =>
            {
                var newVal = BitConverter.ToInt16(data.ToArray().Reverse().ToArray(), 0);
                if (status.Preset != newVal)
                {
                    status.Preset = newVal;
                    return true;
                }
                return false;
            }});
            Items.Add(new ReadProtocolItem { Flag = 4, Length = 2, ReadFunc = (status, data) => {
                var newVal = BitConverter.ToInt16(data.ToArray().Reverse().ToArray(), 0);
                if (status.Cumulative != newVal)
                {
                    status.Cumulative = newVal;
                    return true;
                }
                return false;
            } });
            Items.Add(new ReadProtocolItem { Flag = 5, Length = 1, ReadFunc = (status, data) => {
                if (status.Heating != data.Span[0])
                {
                    status.Heating = data.Span[0];
                    return true;
                }
                return false;
            } });
            Items.Add(new ReadProtocolItem { Flag = 6, Length = 2, ReadFunc = (status, data) => {
                var newVal = BitConverter.ToInt16(data.ToArray().Reverse().ToArray(), 0);
                if (status.RealtimeTemperature != newVal)
                {
                    status.RealtimeTemperature = newVal;
                    return true;
                }
                return false;
            } });
            Items.Add(new ReadProtocolItem { Flag = 7, Length = 2, ReadFunc = (status, data) => {
                var newVal = BitConverter.ToInt16(data.ToArray().Reverse().ToArray(), 0);
                if (status.RealtimeDropVelocity != newVal)
                {
                    status.RealtimeDropVelocity = newVal;
                    return true;
                }
                return false;
            } });

            Items.Add(new ReadProtocolItem { Flag = 8 + 0, Length = 1, ReadFunc = (status, data) => {
                if (status.WhichBottle != data.Span[0])
                {
                    status.WhichBottle = data.Span[0];
                    return true;
                }
                return false;
            } });
            Items.Add(new ReadProtocolItem { Flag = 8 + 1, Length = 1, ReadFunc = (status, data) => {
                if (status.TotalBottle != data.Span[0])
                {
                    status.TotalBottle = data.Span[0];
                    return true;
                }
                return false;
            } });
            Items.Add(new ReadProtocolItem { Flag = 8 + 2, Length = 1, ReadFunc = (status, data) => {
                var res = status.RunStatus != (RunStatusEnum)data.Span[0];
                status.RunStatus = (RunStatusEnum)data.Span[0];

                if (status.RunStatus == RunStatusEnum.ShutDown) {
                    status.Reset();
                }
                return res;
            } });
            Items.Add(new ReadProtocolItem { Flag = 8 + 3, Length = 1, ReadFunc = (status, data) => {
                var res = status.PowerStatus.BatteryLevel != (byte)(data.Span[0] & 0x0f) || status.PowerStatus.Status != (data.Span[0] >= 0x70 ? PowerStatusEnum.Battery : PowerStatusEnum.Electricity);
                status.PowerStatus = new PowerStatusValue { Status = data.Span[0] >=0x70? PowerStatusEnum.Battery: PowerStatusEnum.Electricity, BatteryLevel = (byte)(data.Span[0] & 0x0f) };
                return res;
            } });
            Items.Add(new ReadProtocolItem { Flag = 8 + 4, Length = 1, ReadFunc = (status, data) => {
                if (status.RunMode != (RunModeEnum)data.Span[0])
                {
                    status.RunMode = (RunModeEnum)data.Span[0];
                    return true;
                }
                return false;
            } });
            Items.Add(new ReadProtocolItem { Flag = 8 + 5, Length = 1, ReadFunc = (status, data) => {
                if(status.EquipmentModel != data.Span[0])
                {
                    status.EquipmentModel = data.Span[0];
                    return true;
                }
                return false;
            } });
            Items.Add(new ReadProtocolItem { Flag = 8 + 6, Length = 1, ReadFunc = (status, data) => {
                if (status.AlarmStatus != (AlarmStatusEnum)data.Span[0])
                {
                    status.AlarmStatus = (AlarmStatusEnum)data.Span[0];
                    return true;
                }
                //如果有预警则 忽略数据是否变更  返回true
                return status.AlarmStatus!= AlarmStatusEnum.None;
            } });

            Items.Add(new ReadProtocolItem
            {
                Flag = 16+0,
                Length = 2,
                ReadFunc = (status, data) => {
                    var newVal = BitConverter.ToInt16(data.ToArray().Reverse().ToArray(), 0);
                    if (status.TimeValue != newVal)
                    {
                        status.TimeValue = newVal;
                        return true;
                    }
                    return false;
                }
            });
            Items.Add(new ReadProtocolItem
            {
                Flag = 16 + 1,
                Length = 2,
                ReadFunc = (status, data) => {
                    var newVal = BitConverter.ToInt16(data.ToArray().Reverse().ToArray(), 0);
                    if (status.TimeModeFlowVelocity != newVal)
                    {
                        status.TimeModeFlowVelocity = newVal;
                        return true;
                    }
                    return false;
                    
                }
            });
            Items.Add(new ReadProtocolItem
            {
                Flag = 16 + 2,
                Length = 2,
                ReadFunc = (status, data) => {
                    var newVal = BitConverter.ToInt16(data.ToArray().Reverse().ToArray(), 0);
                    if (status.TimeModeLeftML != newVal)
                    {
                        status.TimeModeLeftML = newVal;
                        return true;
                    }
                    return false;
                }
            });
            Items.Add(new ReadProtocolItem
            {
                Flag = 16 + 3,
                Length = 2,
                ReadFunc = (status, data) => {
                    var newVal = BitConverter.ToInt16(data.ToArray().Reverse().ToArray(), 0);
                    if (status.TimeModeLeftPeriod != newVal)
                    {
                        status.TimeModeLeftPeriod = newVal;
                        return true;
                    }
                    return false;
                }
            });
            Items.Add(new ReadProtocolItem { Flag = 16 + 4, Length = 10, ReadFunc = (status, data) => {
                var val = Encoding.GetEncoding("gbk").GetString(data.ToArray());
                if (status.PatientName != val)
                {
                    status.PatientName = val;
                    return true;
                }
                return false;
            } });
            Items.Add(new ReadProtocolItem { Flag = 16 + 5, Length = 10, ReadFunc = (status, data) => {
                var val = Encoding.ASCII.GetString(data.ToArray());
                if (status.PatientIdentify != val)
                {
                    status.PatientIdentify = val;
                    return true;
                }
                return false;
            } });
        }

        private byte[] _reportData { get; set; }
        public HubReport(byte[] reportData)
        {
            _reportData = reportData;
        }

        public static bool IsMatch(byte[] data)
        {
            return data.Length > 9 && data[0] == 0xfe && data[1] == 0xee && data[3] == 0xf0;
        }

        /// <summary>
        /// 合并更新 泵状态
        /// </summary>
        /// <param name="pumpStatus"></param>
        /// <returns>是否有数据更新</returns>
        public bool MergeStatus(InfusionPumpStatus pumpStatus)
        {
            var parms = _reportData.AsSpan(4, 3);
            int dataIndex = 8;
            bool changed = false;
            foreach (var item in Items)
            {
                var byteIndex = item.Flag / 8;
                var arg = parms[byteIndex];
                var flagVal = (byte)(1 << item.Flag % 8);

                if ((arg & flagVal) > 0)
                {
                    changed |= item.ReadFunc(pumpStatus, _reportData.AsMemory(dataIndex, item.Length));
                    dataIndex += item.Length;
                }
            }

            return changed;
        }

       
    }
}
