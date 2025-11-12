namespace SmartNurseStation.ViewModel.Common
{
    public class SelectItem<T>
    {
        public string Name { get; set; }
        public T Value { get; set; }
        public bool Disabled { get; set; }
        public List<SelectItem<T>> Items { get; set; }
    }
}
