using SmartNurseStation.ViewModel.BottleSetting;

namespace BootstrapBlazorApp.Shared.Pages.Infusion
{
    public partial class InfusionSetting : BaseComponent
    {

        private BottleEditView Bottle1 { get; set; }
        private BottleEditView Bottle2 { get; set; }
        private BottleEditView Bottle3 { get; set; }

        private int WeightThreshold { get; set; }

        protected override async Task OnInitializedAsync()
        {
            var res = await base.GetFromJsonAsync<List<BottleEditView>>("bottle/list");
            Bottle1 = res!.First(o => o.BottleType == SmartNurseStation.Common.EnumModel.BottleTypeEnum.PlasticBag);
            Bottle2 = res!.First(o => o.BottleType == SmartNurseStation.Common.EnumModel.BottleTypeEnum.PlasticBottle);
            Bottle3 = res!.First(o => o.BottleType == SmartNurseStation.Common.EnumModel.BottleTypeEnum.GlassBottle);

            var res2 = await base.GetFromJsonAsync<int>("infusion/threshold");
            WeightThreshold = res2;
            await base.OnInitializedAsync();
        }


        private async Task UpdateBottle(EditContext editContext)
        {
            var bottle = editContext.Model as BottleEditView;
            await base.PutAsJsonAsync<BottleEditView>("bottle", bottle!);

        }

        private async Task UpdateThreshold(EditContext editContext)
        {
            var threshold = (int)editContext.Model;
            await base.PutAsJsonAsync($"infusion/threshold/{threshold}", new object());

        }



    }
}
