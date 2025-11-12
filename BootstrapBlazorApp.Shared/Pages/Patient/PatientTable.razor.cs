using BootstrapBlazorApp.Shared.Pages.InfusionPumpPage;
using SmartNurseStation.ViewModel.InfusionPump;
using SmartNurseStation.ViewModel.Patient;

namespace BootstrapBlazorApp.Shared.Pages.Patient
{
    public partial class PatientTable : BaseComponent
    {
        private PatientQuery SearchModel { get; set; } = new PatientQuery();

        [NotNull]
        private Table<PatientInfo>? TableRel;


        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            return base.OnAfterRenderAsync(firstRender);
        }

        private async Task<QueryData<PatientInfo>> OnQueryAsync(QueryPageOptions options)
        {
            return await base.OnQueryAsync<PatientInfo, PatientQuery>("patient/pagelist", SearchModel, options);
        }

       

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        private async Task BindPump(PatientInfo item)
        {

            var op = new DialogOption()
            {
                Title = "绑定输液泵",
                ShowFooter = false,
                Size = Size.Medium,
            };
            op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<BindPumpDialog>(new Dictionary<string, object?>
            {
                { nameof(BindPumpDialog.PatientId),item.PatientId },
                { nameof(BindPumpDialog.OnClose), new Action(async () =>{  await op.Dialog.Close(); await TableRel.QueryAsync();}) }
            }).Render();

            await DialogService.Show(op);
        }

        /// <summary>
        /// 新增患者信息
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task OnAddPatient()
        {
            var patientModel = new PatientEdit {PatientId=Guid.NewGuid() };
            var op = new DialogOption()
            {
                Title = "新增患者信息",
                ShowFooter = false,
                Size = Size.Large,
            };
            op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<PatientForm>(new Dictionary<string, object?>
            {
                { nameof(PatientForm.PatientModel),patientModel },
                { nameof(PatientForm.IsAdd),true},
                { nameof(PatientForm.OnClose), new Action(async () => { await op.Dialog.Close();  await TableRel.QueryAsync();})},
            }).Render();

            await DialogService.Show(op);
        }

        /// <summary>
        /// 编辑患者信息
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task OnEditPatient(PatientInfo item)
        {
            var PatientModel = await base.GetFromJsonAsync<PatientEdit>($"patient/{item.PatientId}");
            var op = new DialogOption()
            {
                Title = "编辑患者信息",
                ShowFooter = false,
                Size = Size.Large,
            };
            op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<PatientForm>(new Dictionary<string, object?>
            {
                { nameof(PatientForm.PatientModel),PatientModel! },
                { nameof(PatientForm.IsAdd),false},
                { nameof(PatientForm.OnClose), new Action(async () => { await op.Dialog.Close();  await TableRel.QueryAsync();})},
            }).Render();

            await DialogService.Show(op);
        }



        private async Task UnBindPump(PatientInfo item)
        {
            string url = $"infusionpump/unbind";
            await base.PostAsJsonAsync(url, new PumpBind {  PumpNetId=item.PumpNetId, InfusionPumpId=item.InfusionPumpId!.Value, PatientId = item.PatientId });
            await TableRel.QueryAsync();
        }




        private async Task OnLeave(PatientInfo item)
        {

            string url = $"patient/{item.PatientId}/leave";
            await base.PutAsJsonAsync<object>(url, new object());
            await TableRel.QueryAsync();
        }

    }
}
