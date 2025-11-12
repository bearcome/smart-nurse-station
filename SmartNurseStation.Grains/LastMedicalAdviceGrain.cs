namespace SmartNurseStation.Grains
{
    public class LastMedicalAdviceGrain : BaseGrain, ILastMedicalAdviceGrain
    {
        private MedicalAdvice? _lastMedicalAdvice;


        public override async Task OnActivateAsync()
        {

            var query = from adv in DBContext.MedicalAdvice
                        where adv.PatientId == this.GetPrimaryKey()
                        orderby adv.CreateTime descending
                        select adv;
            _lastMedicalAdvice = await query.FirstOrDefaultAsync();
            await base.OnActivateAsync();
        }

        public Task<MedicalAdvice?> GetLastState()
        {
            return Task.FromResult(_lastMedicalAdvice);
        }

        public async Task SetLastState(MedicalAdvice state)
        {
            var mediaclAdviceBatchGrain = GrainFactory.GetGrain<IBatchGrain<MedicalAdvice>>(0);
            await mediaclAdviceBatchGrain.PushNewState(state);
            if (_lastMedicalAdvice == null)
            {
                _lastMedicalAdvice = state;
            }
            else if (state.CreateTime > _lastMedicalAdvice.CreateTime)
            {
                _lastMedicalAdvice = state;
            }
        }



    }
}
