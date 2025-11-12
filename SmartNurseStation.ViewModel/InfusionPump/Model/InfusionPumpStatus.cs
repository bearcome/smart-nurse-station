using System.Text.Json.Serialization;

namespace SmartNurseStation.ViewModel.InfusionPump.Model
{
    /// <summary>
    /// 输液泵状态
    /// 由于 BootstrapBlazor 暂不支持 ushort byte 都使用了 short 
    /// </summary>
    public class InfusionPumpStatus
    {
        public  InfusionPumpStatus (){
            Pipe = PipeEnum.Pipe20;
            RunStatus = RunStatusEnum.ShutDown;
            PowerStatus = new PowerStatusValue ();
            RunMode = RunModeEnum.None;
            AlarmStatus = AlarmStatusEnum.None;
        }

        public void Reset()
        {
            Pipe = PipeEnum.Pipe20;
            RunStatus = RunStatusEnum.ShutDown;
            PowerStatus = new PowerStatusValue();
            RunMode = RunModeEnum.None;
            AlarmStatus = AlarmStatusEnum.None;
            FlowVelocity = 0;
            DropVelocity = 0;
            Preset = 0;
            Cumulative = 0;
            Heating = 0;
            RealtimeTemperature = 0;
            RealtimeDropVelocity = 0;
            WhichBottle = 0;
            TotalBottle = 0;
            TimeValue = 0;
            TimeModeFlowVelocity = 0;
            TimeModeLeftML = 0;
            TimeModeLeftPeriod =0;
            PatientName =null;
            PatientIdentify = null;
        }

        public Guid PatientId { get; set; }
        public byte PumpNetId { get; set; }

        public PipeEnum Pipe { get; set; }

        [Range(0, 600)]

        public short FlowVelocity {
            get => (short)(_dropVelocity * 3);
            set {
                _dropVelocity = (1.0 * value / 3);
            }
        }


        //ushort
        private double _dropVelocity;
        [Range(0, 200)]
        [JsonIgnore]
        public short DropVelocity {
            get => (short)_dropVelocity;
            set {
                _dropVelocity = value;
            }
        }

      
       //ushort
       [Display(Name ="预置量")]
        public short Preset { get; set; } 
        //ushort
        [Display(Name = "累计量")]
        public short Cumulative { get; set; }
        //byte
        public short Heating { get; set; }
        //ushort
        public short RealtimeTemperature { get; set; }
        //ushort
        public short RealtimeDropVelocity { get; set; }
        //byte
        public short WhichBottle { get; set; }
        //byte
        public short TotalBottle { get; set; }
        public RunStatusEnum RunStatus { get; set; }
        //[0x70+电池容量][0x20+电池容量（市电供电）]
        public PowerStatusValue PowerStatus { get; set; }
        public RunModeEnum RunMode { get; set; }
       
        public byte EquipmentModel { get; set; }
        public AlarmStatusEnum AlarmStatus { get; set; } = AlarmStatusEnum.None;
      
        //时间模式设置的分钟
        public short TimeValue { get; set; }
        //时间模式大概流速
        public short TimeModeFlowVelocity { get; set; }
        /// <summary>
        ///时间模式下 剩余量
        /// </summary>
        public short TimeModeLeftML { get; set; }
        /// <summary>
        ///时间模式下 剩余时间
        /// </summary>
        public short TimeModeLeftPeriod { get; set; }
        [MaxLength(5)]
        public string? PatientName { get; set; }
        [MaxLength(5)]
        public string? PatientIdentify { get; set; }
        public bool IsCrossThreshold { get; set; }
        public string? SpeechText { get; set; }
    }
}
