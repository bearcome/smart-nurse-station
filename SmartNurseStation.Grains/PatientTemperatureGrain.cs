namespace SmartNurseStation.Grains
{
    public class PatientTemperatureGrain : BaseGrain, IPatientTemperatureGrain
    {
        private PatientTemperature? _lastPatientTemperature;
        public override async Task OnActivateAsync()
        {
            _lastPatientTemperature = await DBContext.PatientTemperature.Where(o => o.PatientId == this.GetPrimaryKey())
                .OrderByDescending(o => o.MeasureTime).FirstOrDefaultAsync();
            await base.OnActivateAsync();
        }

        public Task<double?> GetLastTemperature()
        {
            return Task.FromResult(_lastPatientTemperature?.Temperature);
        }

        public async Task SetState(PatientTemperature patientTemperature)
        {
            _lastPatientTemperature = patientTemperature;
            var batchGrain = GrainFactory.GetGrain<IBatchGrain<PatientTemperature>>(0);
            await batchGrain.ExecuteAddState(patientTemperature);
        }


    }
}
