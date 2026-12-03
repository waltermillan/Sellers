using System.ComponentModel.DataAnnotations;

namespace Core.Validation;

// Validates that a birth date is not in the future and that the age is within the given range
[AttributeUsage(AttributeTargets.Property)]
public sealed class AgeRangeAttribute : ValidationAttribute
{
    public int Minimum { get; }
    public int Maximum { get; }

    public AgeRangeAttribute(int minimum, int maximum)
    {
        Minimum = minimum;
        Maximum = maximum;
    }

    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        // [Required] handles missing values
        if (value is not DateTime birthday)
            return ValidationResult.Success;

        var members = new[] { validationContext.MemberName };
        var today = DateTime.Today;

        if (birthday.Date > today)
            return new ValidationResult("The birth date cannot be in the future.", members);

        var age = today.Year - birthday.Year;
        if (birthday.Date > today.AddYears(-age))
            age--;

        if (age < Minimum || age > Maximum)
            return new ValidationResult($"The age must be between {Minimum} and {Maximum} years.", members);

        return ValidationResult.Success;
    }
}
