using Microsoft.AspNetCore.Components.Routing;
using Microsoft.JSInterop;


namespace SmartNurseStation.MauiShared
{
    /// <summary>
    /// 
    /// </summary>
    public sealed partial class MobileApp
    {
        /// <summary>
        /// 
        /// </summary>
        [Inject]
        private IJSRuntime JSRuntime { get; set; }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="firstRender"></param>
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (firstRender && OperatingSystem.IsBrowser())
            {
                await JSRuntime.InvokeVoidAsync("$.loading");
            }
            
        }

    }
}
