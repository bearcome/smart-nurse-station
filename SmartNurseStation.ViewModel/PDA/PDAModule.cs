namespace SmartNurseStation.ViewModel.PDA
{
    public record PDAModule
    {
        public const string TempMeasureModule = nameof(TempMeasureModule);
        public const string CheckInfoModule = nameof(CheckInfoModule);
        public const string PumpBindModule = nameof(PumpBindModule);

        public static readonly PDAModule TempMeasure = new PDAModule() { ModuleName = TempMeasureModule };
        public static readonly PDAModule CheckInfo = new PDAModule() { ModuleName = CheckInfoModule };
        public static readonly PDAModule PumpBind = new PDAModule() { ModuleName = PumpBindModule };

        public PDAModule()
        {
        }
        public string ModuleName { get; private set; }
    }
}
