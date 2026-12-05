using AeroPlan.Core.Enums;
using AeroPlan.Core.Exceptions;
using AeroPlan.Core.Validators;
using Xunit;

namespace AeroPlan.UnitTests.Validators
{
    public class AircraftValidatorTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        public void ValidateName_InvalidName_ThrowsValidationException(
            string? name)
        {
            Assert.Throws<ValidationException>(() =>
                AircraftValidator.ValidateName(name));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        public void ValidateModel_InvalidModel_ThrowsValidationException(
            string? model)
        {
            Assert.Throws<ValidationException>(() =>
                AircraftValidator.ValidateModel(model));
        }

        [Fact]
        public void ValidateName_ExceedsMaximumLength_ThrowsValidationException()
        {
            var name = new string('A', 101);

            Assert.Throws<ValidationException>(() =>
                AircraftValidator.ValidateName(name));
        }

        [Fact]
        public void ValidateModel_ExceedsMaximumLength_ThrowsValidationException()
        {
            var model = new string('A', 101);

            Assert.Throws<ValidationException>(() =>
                AircraftValidator.ValidateModel(model));
        }

        [Fact]
        public void ValidateName_MaximumLength_IsAccepted()
        {
            AircraftValidator.ValidateName(new string('A', 100));
        }

        [Fact]
        public void ValidateModel_MaximumLength_IsAccepted()
        {
            AircraftValidator.ValidateModel(new string('A', 100));
        }

        [Fact]
        public void ValidateName_UsesTrimmedLength()
        {
            AircraftValidator.ValidateName(
                " " + new string('A', 100) + " ");
        }

        [Fact]
        public void ValidateModel_UsesTrimmedLength()
        {
            AircraftValidator.ValidateModel(
                " " + new string('A', 100) + " ");
        }

        [Theory]
        [InlineData("Training Aircraft")]
        [InlineData(" Skyhawk ")]
        public void ValidateName_ValidName_IsAccepted(string name)
        {
            AircraftValidator.ValidateName(name);
        }

        [Theory]
        [InlineData("Cessna 172")]
        [InlineData(" Piper PA-28 ")]
        public void ValidateModel_ValidModel_IsAccepted(string model)
        {
            AircraftValidator.ValidateModel(model);
        }

        [Theory]
        [InlineData(AircraftStatus.Available)]
        [InlineData(AircraftStatus.Unavailable)]
        public void ValidateStatus_ValidStatus_IsAccepted(
            AircraftStatus status)
        {
            AircraftValidator.ValidateStatus(status);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(2)]
        [InlineData(99)]
        public void ValidateStatus_InvalidStatus_ThrowsValidationException(
            int status)
        {
            Assert.Throws<ValidationException>(() =>
                AircraftValidator.ValidateStatus(
                    (AircraftStatus)status));
        }
    }
}