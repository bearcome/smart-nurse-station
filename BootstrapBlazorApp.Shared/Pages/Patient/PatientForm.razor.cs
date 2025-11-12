using SmartNurseStation.ViewModel.Patient;

namespace BootstrapBlazorApp.Shared.Pages.Patient
{
    public partial class PatientForm : BaseComponent
    {

        [Parameter]
        public Action? OnClose { get; set; }
        [Parameter]
        public bool IsAdd { get; set; }
        [Parameter]
        public PatientEdit PatientModel { get; set; }

        [Inject, NotNull]
        private BedSelectedItemFroPatientService? BedSelectedItemFroPatientService { get; set; }
        [Inject, NotNull]
        private AllergySelectedItemsService? AllergySelectedItemsService { get; set; }
        [Inject, NotNull]
        private NursingTagSelectedItemService? NursingTagSelectedItemService { get; set; }
        [Inject, NotNull]
        private DietSelectedItemService? DietSelectedItemService { get; set; }

        [NotNull]
        private IEnumerable<SelectedItem>? BedSelectedItems { get; set; }
        [NotNull]
        private IEnumerable<SelectedItem>? AllergySelectedItems { get; set; }
        [NotNull]
        private IEnumerable<SelectedItem>? NursingTagSelectedItems { get; set; }
        [NotNull]
        private IEnumerable<SelectedItem>? DietSelectedItems { get; set; }

        protected override async Task OnInitializedAsync()
        {

            await BedSelectedItemFroPatientService.InitAsync();
            await AllergySelectedItemsService.InitAsync();
            await NursingTagSelectedItemService.InitAsync();
            await DietSelectedItemService.InitAsync();

            AllergySelectedItems = AllergySelectedItemsService.AllergyItems;
            BedSelectedItems = BedSelectedItemFroPatientService.BedNoEnabledItems;
            DietSelectedItems = DietSelectedItemService.DietItems;
            NursingTagSelectedItems = NursingTagSelectedItemService.NursingTagItems;

            await base.OnInitializedAsync();
        }


        private async Task SavePatient(EditContext context)
        {
            bool success = false;
            if (IsAdd)
            {
                success = await HttpService.PostAsJsonAsync<PatientEdit>($"patient/{PatientModel.PatientId}", PatientModel);
            }
            else {
                success = await HttpService.PutAsJsonAsync<PatientEdit>($"patient/{PatientModel.PatientId}", PatientModel);
            }

            if (success)
            {
                await ToastSuccess();
                OnClose?.Invoke();
            }
            else
            {
                await ToastFail();
            }
        }
    }
}
