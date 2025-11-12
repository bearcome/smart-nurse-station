using SmartNurseStation.ViewModel.InfusionPump;

namespace SmartNurseStation.MauiShared.Pages.InfusionPumpPage
{
    public partial class InfusionPumpCard
    {

        private string CardHeadColorClass => InfusionPumpCardInfo.InfusionPumpStatus.AlarmStatus.IsAlarm() ? " bg-danger text-white " : "" ;

        private string PumpStatusImg => InfusionPumpCardInfo.InfusionPumpStatus.RunStatus == RunStatusEnum.Running ?
            "_content/BootstrapBlazorApp.Lib/images/pump-running.png" :
            InfusionPumpCardInfo.InfusionPumpStatus.RunStatus == RunStatusEnum.ShutDown ?
            "_content/BootstrapBlazorApp.Lib/images/pump-shutdown.png" :
             InfusionPumpCardInfo.InfusionPumpStatus.RunStatus == RunStatusEnum.Stop ?
             "_content/BootstrapBlazorApp.Lib/images/pump-stop.png" :
            "_content/BootstrapBlazorApp.Lib/images/pump-shutdown.png";

        /// <summary>
        /// 瓶子总高度
        /// </summary>
        private const int TotalHeight = 132;
        /// <summary>
        /// 页面开始位置
        /// </summary>
        private const int TopStartPiex = 13;
        /// <summary>
        /// 页面结束位置
        /// </summary>
        private const int TopEndPiex = 112;

        /// <summary>
        /// 累计量超过预置量时 按预置量计算  防止出现负数
        /// </summary>
        private int Cumulative => InfusionPumpCardInfo.InfusionPumpStatus.Preset < InfusionPumpCardInfo.InfusionPumpStatus.Cumulative ? InfusionPumpCardInfo.InfusionPumpStatus.Preset : InfusionPumpCardInfo.InfusionPumpStatus.Cumulative;
        private int StartPiex => InfusionPumpCardInfo.InfusionPumpStatus.Preset==0?
            TopEndPiex :
            (int)(TopStartPiex + 100.0 * Cumulative / InfusionPumpCardInfo.InfusionPumpStatus.Preset);
        private string BottleBgStyle => $"background-image:linear-gradient( rgba(203,223,251,1) 0px,rgba(203,223,251,1) {StartPiex}px ,rgba(1, 255, 228, 1) {StartPiex}px, rgba(1, 255, 228, 1) {TopEndPiex}px, rgba(203,223,251,1) {TopEndPiex}px, rgba(203,223,251,1) 135px);";

        private string WaterPercent => InfusionPumpCardInfo.InfusionPumpStatus.Preset == 0 ? "--%" :
             $"{(100 * (InfusionPumpCardInfo.InfusionPumpStatus.Preset - Cumulative) / InfusionPumpCardInfo.InfusionPumpStatus.Preset)}%";


        private float RealtimeDropVelocity =>
            InfusionPumpCardInfo.InfusionPumpStatus.RunStatus != RunStatusEnum.Running ?
            0 :
            InfusionPumpCardInfo.InfusionPumpStatus.RunMode == RunModeEnum.Drop ?
            InfusionPumpCardInfo.InfusionPumpStatus.DropVelocity :
            InfusionPumpCardInfo.InfusionPumpStatus.RunMode == RunModeEnum.Flow ?
            1.0F*InfusionPumpCardInfo.InfusionPumpStatus.FlowVelocity / 3 : 0;
        private string TimeLeft()
        {
           
            if (InfusionPumpCardInfo.InfusionPumpStatus.RunStatus !=  RunStatusEnum.Running )
            {
                return "--:--";
            }
            
            if (RealtimeDropVelocity == 0 || InfusionPumpCardInfo.InfusionPumpStatus.Preset - InfusionPumpCardInfo.InfusionPumpStatus.Cumulative < 0)
            {
                return "--:--";
            }
            var totalSec = 60 * (InfusionPumpCardInfo.InfusionPumpStatus.Preset - InfusionPumpCardInfo.InfusionPumpStatus.Cumulative) / RealtimeDropVelocity * (byte)InfusionPumpCardInfo.InfusionPumpStatus.Pipe;
            return $"{totalSec / 60/60:00}:{(totalSec % 3600) / 60:00}";
        }

        private string TimeLeftSpeechText()
        {
            if (InfusionPumpCardInfo.InfusionPumpStatus.RunStatus != RunStatusEnum.Running)
            {
                return "";
            }

            if (RealtimeDropVelocity == 0 || InfusionPumpCardInfo.InfusionPumpStatus.Preset - InfusionPumpCardInfo.InfusionPumpStatus.Cumulative < 0)
            {
                return "";
            }
            var totalSec = 60 * (InfusionPumpCardInfo.InfusionPumpStatus.Preset - InfusionPumpCardInfo.InfusionPumpStatus.Cumulative) / RealtimeDropVelocity * (byte)InfusionPumpCardInfo.InfusionPumpStatus.Pipe;
            int hours = (int)(totalSec / 60 / 60); 
            int minutes = (int)((totalSec % 3600) / 60);
            return hours>0?$"{hours}小时{minutes}分钟":$"{ minutes}分钟";
        }



        private string RunModeSrc => InfusionPumpCardInfo.InfusionPumpStatus.RunMode == RunModeEnum.Drop ?
              "_content/BootstrapBlazorApp.Lib/images/drop-mode.png" :
            InfusionPumpCardInfo.InfusionPumpStatus.RunMode == RunModeEnum.Manual ?
            "_content/BootstrapBlazorApp.Lib/images/manual-mode.png" :
             InfusionPumpCardInfo.InfusionPumpStatus.RunMode == RunModeEnum.Intermission ?
            "_content/BootstrapBlazorApp.Lib/images/intermission-mode.png" :
            InfusionPumpCardInfo.InfusionPumpStatus.RunMode == RunModeEnum.Time ?
            "_content/BootstrapBlazorApp.Lib/images/time-mode.png" :
            InfusionPumpCardInfo.InfusionPumpStatus.RunMode == RunModeEnum.ConstantSpeed ?
            "_content/BootstrapBlazorApp.Lib/images/constspeed-mode.png" :
             InfusionPumpCardInfo.InfusionPumpStatus.RunMode == RunModeEnum.Flow ?
            "_content/BootstrapBlazorApp.Lib/images/flow-mode.png" :
            "_content/BootstrapBlazorApp.Lib/images/mode-def.png";


#warning 没有温度值
        private string HeatSrc => InfusionPumpCardInfo.InfusionPumpStatus.Heating == 0 ?
            "_content/BootstrapBlazorApp.Lib/images/heat-0.png" :
            InfusionPumpCardInfo.InfusionPumpStatus.Heating == 1 ?
            "_content/BootstrapBlazorApp.Lib/images/heat-1.png" :
            InfusionPumpCardInfo.InfusionPumpStatus.Heating == 2 ?
            "_content/BootstrapBlazorApp.Lib/images/heat-2.png" :
            InfusionPumpCardInfo.InfusionPumpStatus.Heating == 3 ?
            "_content/BootstrapBlazorApp.Lib/images/heat-3.png" :
            "_content/BootstrapBlazorApp.Lib/images/heat-0.png";

        private string PowerSrc => InfusionPumpCardInfo.InfusionPumpStatus.PowerStatus.Status == PowerStatusEnum.Electricity ?
            "_content/BootstrapBlazorApp.Lib/images/power.png" :
             InfusionPumpCardInfo.InfusionPumpStatus.PowerStatus.Status == PowerStatusEnum.Battery ?
            "_content/BootstrapBlazorApp.Lib/images/battery.png" :
            "_content/BootstrapBlazorApp.Lib/images/power.png";
    }

}
