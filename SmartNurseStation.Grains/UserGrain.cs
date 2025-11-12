using SmartNurseStation.Common;

namespace SmartNurseStation.Grains
{
    public class UserGrain : BaseStateGrainNotNull<User>, IUserGrain
    {
        private MD5Helper _md5Helper;

        public UserGrain(MD5Helper md5Helper)
        {
            _md5Helper = md5Helper;
        }
        public Task<bool> EnsurePwd(string pwd)
        {
            var res = State.UserPassword == _md5Helper.Encypt(pwd);
            return Task.FromResult(res);
        }

        public async Task UpdatePwd(string pwd)
        {
            State.UserPassword = _md5Helper.Encypt(pwd);
            var batchGrain = GrainFactory.GetGrain<IBatchGrain<User>>(0);
            await batchGrain.ExecuteUpdateState(State);
        }
    }
}
