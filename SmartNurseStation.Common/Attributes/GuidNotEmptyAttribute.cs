using System.ComponentModel.DataAnnotations;

namespace SmartNurseStation.Common.Attributes
{
    [AttributeUsage(AttributeTargets.Property| AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
    public class GuidNotEmptyAttribute : ValidationAttribute
    {
        public GuidNotEmptyAttribute() : base()
        {

        }
        public override bool IsValid(object? value)
        {
            return (value is Guid guid) && (guid != Guid.Empty);
        }
    }
}
