namespace SmartNurseStation.ViewModel.Warning
{
    public class WarningScheme
    {
        public static WarningScheme InfusionScheme = new WarningScheme { Title = "输液即将完成" };
        public static WarningScheme CallScheme = new WarningScheme { Title = "呼叫" };


        public WarningScheme()
        {
        }

        public string Title { get; set; }

    }
}
