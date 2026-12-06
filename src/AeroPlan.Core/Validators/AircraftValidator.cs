using AeroPlan.Core.Exceptions;
using AeroPlan.Core.Enums;

namespace AeroPlan.Core.Validators
{
    public static class AircraftValidator
    {
        private static void ValidateRequiredString(string? value, string fieldName, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ValidationException($"{fieldName} cannot be empty.");
            }
            if (value.Trim().Length > maxLength)
            {
                throw new ValidationException($"{fieldName} cannot exceed {maxLength} characters.");
            }
        }
        public static void ValidateName(string? name)
        {
            ValidateRequiredString(name, "Aircraft name", 100);
        }

        public static void ValidateModel(string? model)
        {
            ValidateRequiredString(model, "Aircraft model", 100);
        }

        public static void ValidateStatus(AircraftStatus status)
        {
            if (!Enum.IsDefined(typeof(AircraftStatus), status))
            {
                throw new ValidationException("Invalid aircraft status.");
            }
        }
    }
}