using SmartNurseStation.ViewModel.InfusionPump.Model;

namespace SmartNurseStation.ViewModel.InfusionPump
{

    public class ReadProtocolItem
    {
        /// <summary>
        /// 参数检索 第几位 index 从0开始   该位置上的值1：选中 0：未选中
        /// </summary>
        public byte Flag { get; set; }
        public byte Length { get; set; }
        public Func<InfusionPumpStatus, Memory<byte>,bool> ReadFunc { get; set; }

    }

    public class WriteProtocolItem
    {
        /// <summary>
        /// 参数检索 第几位 index 从0开始   该位置上的值1：选中 0：未选中
        /// </summary>
        public byte Flag { get; set; }
        public byte Length { get; set; }
        public Func<InfusionPumpStatus, Memory<byte>> Generate { get; set; }
        public Action<InfusionPumpStatus, InfusionPumpStatus> ExecuteUpdate { get; set; }
        public Func<InfusionPumpStatus, InfusionPumpStatus, bool> IsChanged { get; set; }

    }

    public enum PipeEnum : byte
    {
        [Display(Name = "管型15")]
        Pipe15 = 0x0f,
        [Display(Name = "管型20")]
        Pipe20 = 0x14,
        [Display(Name = "管型60")]
        Pipe60 = 0x3c
    }
    public enum HeatingEnum:byte
    {
        [Display(Name = "不加温")]
        NoHeating = 0x00,
        [Display(Name ="一档")]
        Heating1 = 0x01,
        [Display(Name = "二档")]
        Heating2 = 0x02,
        [Display(Name = "三档")]
        Heating3 = 0x03,
     
    }
    public enum RunStatusEnum : byte
    {
        [Display(Name = "泵在运行")]
        Running = 0x11,
        [Display(Name = "泵停止")]
        Stop = 0x55,
        [Display(Name = "关机")]
        ShutDown = 0x22
    }

    public enum PowerStatusEnum:byte
    {
        [Display(Name = "电池供电")]
        Battery = 0x70,
        [Display(Name = "市电供电")]
        Electricity = 0x20,
    }

    public class PowerStatusValue
    {
        [Display(Name = "供电状态")]
        public PowerStatusEnum Status { get; set; }
        [Display(Name = "电池容量")]
        public byte BatteryLevel { get; set; }
    }

    public enum RunModeEnum : byte
    {
        [Display(Name = "未运行")]
        None = 0x2f,
        //输液卫士和输液泵有的
        [Display(Name = "滴速")]
        Drop = 0x31,
        //所有仪器有的
        [Display(Name = "流速")]
        Flow = 0x32,
        //输液卫士独有的：
        [Display(Name = "手动")]
        Manual = 0x33,
        //输液泵独有的
        [Display(Name = "时间")]
        Time = 0x34,
        //恒速喂养 营养泵独有的：
        [Display(Name = "恒速")]
        //间歇喂养
        ConstantSpeed = 0x35,
        [Display(Name = "间歇")]
        Intermission = 0x36,
        //0x37表示粘稠喂养
        [Display(Name = "粘稠")]
        ThickFeed =0x37,
        //0x38表示编程喂养
        [Display(Name = "编程")]
        ProgramFeed = 0x38
    }

    public enum AlarmStatusEnum : byte
    {
        Empty = 0x00,

        None = 0x70,
        [Display(Name = "漏液")]
        Leakage = 0x71,
        [Display(Name = "未检测到药液")]
        NoLiquidDetected = 0x72,
        [Display(Name = "输液完成")]
        InfusionOver = 0x73,
        [Display(Name = "电池电量不足")]
        LowPower = 0x74,
        [Display(Name = "电机故障")]
        MachineStoppage = 0x75,
        [Display(Name = "门开")]
        DoorOpen = 0x76,
        [Display(Name = "气泡")]
        Bubble = 0x77,
        [Display(Name = "阻塞")]
        Block = 0x78,
        [Display(Name = "电池损坏")]
        BatteryDamage = 0x79,
        [Display(Name = "泵体不转")]
        PumpDamage = 0x7a,
        [Display(Name = "管歪")]
        PipeCrooked = 0x7b,
        [Display(Name = "点滴传感器故障")]
        DripSensorFailure = 0x7c,
        [Display(Name = "暂停超时")]
        PauseTimeout = 0x7d,
        [Display(Name = "管型不匹配")]
        PipeWrong = 0x7e,
        [Display(Name = "输液速度异常")]
        InfusionSpeedError = 0x7f,
    }
    public static class AlarmStatusEnumExtensions
    {
        public static bool IsAlarm(this AlarmStatusEnum alarmStatus)
        {
            return alarmStatus != AlarmStatusEnum.Empty && alarmStatus != AlarmStatusEnum.None;
        }
    }

}
