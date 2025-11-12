namespace SmartNurseStation.IGrains
{
    public interface IUserGrain : IBaseGrain<User>, IGrainWithGuidKey
    {

        Task<bool> EnsurePwd(string pwd);
        Task UpdatePwd(string pwd);
    }
}
