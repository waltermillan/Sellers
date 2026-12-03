using Core.Validation;
using System.ComponentModel.DataAnnotations;

namespace Tests.UnitTests
{
    public class AgeRangeAttributeTests
    {
        private static ValidationResult Validate(DateTime birthday)
        {
            var attribute = new AgeRangeAttribute(18, 100);
            return attribute.GetValidationResult(birthday, new ValidationContext(new object()) { MemberName = "Birthday" });
        }

        [Fact]
        public void Accepts_AdultBirthDate()
        {
            Assert.Equal(ValidationResult.Success, Validate(DateTime.Today.AddYears(-30)));
        }

        [Fact]
        public void Accepts_BirthDate_OnTheDayOfTheMinimumAge()
        {
            Assert.Equal(ValidationResult.Success, Validate(DateTime.Today.AddYears(-18)));
        }

        [Fact]
        public void Rejects_BirthDate_OneDayBeforeTheMinimumAge()
        {
            Assert.NotEqual(ValidationResult.Success, Validate(DateTime.Today.AddYears(-18).AddDays(1)));
        }

        [Fact]
        public void Rejects_FutureBirthDate()
        {
            var result = Validate(DateTime.Today.AddDays(1));
            Assert.Equal("The birth date cannot be in the future.", result.ErrorMessage);
        }

        [Fact]
        public void Rejects_AgeAboveTheMaximum()
        {
            Assert.NotEqual(ValidationResult.Success, Validate(DateTime.Today.AddYears(-101)));
        }
    }
}
