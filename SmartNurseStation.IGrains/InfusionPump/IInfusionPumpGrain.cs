using SmartNurseStation.ViewModel.InfusionPump;
using SmartNurseStation.ViewModel.InfusionPump.Model;

namespace SmartNurseStation.IGrains.InfusionPump;

public interface IInfusionPumpGrain : IBaseGrain<DBModel.InfusionPump>, IGrainWithIntegerCompoundKey
{

    //Task Accept(InfusionPumpStatus status);
    Task<bool> Accept(HubReport hubReport);
    Task<InfusionPumpStatus> GetStatus();
    Task MakeConfig(byte flag, InfusionPumpStatus infusionPumpStatus);

    Task MakeCommand(PumpCommandEnum pumpCommand);
    Task<bool> Confirm();
    Task ConfirmFail();
    Task UnBind();


}