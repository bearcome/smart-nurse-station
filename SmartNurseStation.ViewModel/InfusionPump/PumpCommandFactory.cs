using SmartNurseStation.ViewModel.InfusionPump.Model;

namespace SmartNurseStation.ViewModel.InfusionPump
{
    ///  包头      泵网络ID    功能码    校验码
    ///0xfd,0xdd	1字节	    1字节 	 1字节
    ///功能码有：
    ///0xe1表示获取集线器所有参数（软件启动完毕后发送一次,ID为任意一个）
    ///0xe2表示切换窗口到流速
    ///0xe3表示切换窗口到滴速
    ///0xe4表示切换窗口到手动(模式窗口切换必须按 滴速→流速→手动 这样排列首尾循环，不能任意切换)
    ///0xea 表示开始运行命令      
    ///0xef 表示停止运行命令
    ///如：0xfd 0xdd 0x02 0xea 0xc8
    ///命令2号下位机开启运行
    public class PumpCommandFactory
    {
        ///
        ///你一旦发了 刷新指令 就要停止一切回复
        ///直到刷新指令反馈成功后再回复
        public static byte[] AskForAll()
        {
            return MakeCommand(0xff, PumpCommandEnum.ServerStart);
        }
        public static byte[] SwitchToFlowWindow(byte id)
        {
            return MakeCommand(id, PumpCommandEnum.SwitchToFlowSpeed);
        }
        public static byte[] SwitchToDropWindow(byte id)
        {
            return MakeCommand(id, PumpCommandEnum.SwitchToDropSpeed);
        }
        public static byte[] SwitchToManual(byte id)
        {
            return MakeCommand(id, PumpCommandEnum.SwitchToManual);
        }
        public static byte[] PumpStart(byte id)
        {
            return MakeCommand(id, PumpCommandEnum.StartToExecute);
        }
        public static byte[] PumpStop(byte id)
        {
            return MakeCommand(id, PumpCommandEnum.StopExecute);
        }


        public static byte[] MakeCommand(byte id, PumpCommandEnum func)
        {
            var command = new byte[5] { 0xfd, 0xdd, id, (byte)func, 0x00 };
            byte checkByte = 0x00;
            command.Take(4).ToList().ForEach(item => checkByte ^= item);
            command[4] = checkByte;
            return command;
        }

        public static void RunModeUpdateAction(InfusionPumpStatus status, InfusionPumpStatus arg)
        {
            status.RunMode = arg.RunMode;
        }
        public static void RunStatusUpdateAction(InfusionPumpStatus status, InfusionPumpStatus arg)
        {
            status.RunStatus = arg.RunStatus;
        }

        public static PumpConfigExecution? GenerateExecution(PumpCommandEnum pumpCommand)
        {
            var arg = new InfusionPumpStatus();
            Action<InfusionPumpStatus, InfusionPumpStatus> UpdateAction;
            switch (pumpCommand)
            {
                case PumpCommandEnum.StartToExecute:
                    arg.RunStatus = RunStatusEnum.Running;
                    UpdateAction = RunStatusUpdateAction;
                    break;
                case PumpCommandEnum.StopExecute:
                    arg.RunStatus = RunStatusEnum.Stop;
                    UpdateAction = RunStatusUpdateAction;
                    break;
                case PumpCommandEnum.SwitchToDropSpeed:
                    arg.RunMode = RunModeEnum.Drop;
                    UpdateAction = RunModeUpdateAction;
                    break;
                case PumpCommandEnum.SwitchToFlowSpeed:
                    arg.RunMode = RunModeEnum.Flow;
                    UpdateAction = RunModeUpdateAction;
                    break;
                case PumpCommandEnum.SwitchToManual:
                    arg.RunMode = RunModeEnum.Manual;
                    UpdateAction = RunModeUpdateAction;
                    break;
                default:
                    return null;
            }

            PumpConfigExecution pumpConfigExecution = new PumpConfigExecution
            {
                CommandStatus = CommandStatusEnum.Generated,
                InfusionPumpStatusArg = arg,
                UpdateAction = UpdateAction
            };
            return pumpConfigExecution;
        }
    }

    public enum PumpCommandEnum : byte
    {
        [Display(Name = "获取集线器所有参数")]
        ServerStart = 0xe1,
        [Display(Name = "切换窗口到流速")]
        SwitchToFlowSpeed = 0xe2,
        [Display(Name = "切换窗口到滴速")]
        SwitchToDropSpeed = 0xe3,
        [Display(Name = "换窗口到手动(模式窗口切换必须按 滴速→流速→手动 这样排列首尾循环，不能任意切换)")]
        SwitchToManual = 0xe4,

        //0xe5表示切换窗口到时间模式   （仅输液泵泵有这个模式）
        [Display(Name = "切换窗口到时间模式 ")]
        SwitchToTime = 0xe5,

        //0xe6表示切换窗口到恒速喂养
        [Display(Name = "切换窗口到恒速喂养")]
        SwitchToConstantFeed = 0xe6,

        //0xe7表示切换窗口到间歇喂养
        [Display(Name = "切换窗口到间歇喂养")]
        SwitchToIntermissionFeed = 0xe7,

        //0xe8表示切换窗口到粘稠喂养    (e8之前下面的网络联网数量占了，所以下面要更改)
        [Display(Name = "切换窗口到粘稠喂养")]
        SwitchToThickFeed = 0xe8,


        //0xe9表示切换窗口到编程喂养
        [Display(Name = "切换窗口到编程喂养")]
        SwitchToProgramFeed = 0xe9,

        [Display(Name = "开始运行命令")]
        StartToExecute = 0xea,
        [Display(Name = "停止运行命令")]
        StopExecute = 0xef,

    }
}
