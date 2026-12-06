using AeroPlan.Core.Enums;
using AeroPlan.Core.Exceptions;
using AeroPlan.Core.Validators;
using Xunit;

namespace AeroPlan.UnitTests.Validators
{
    public class AircraftValidatorTests
    {
        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [InlineData("   ")]
        public void ValidateName_EmptyName_ThrowsValidationException(string? name)
        {
            Assert.Throws<ValidationException>(() =>
                AircraftValidator.ValidateName(name));
        }

        [Fact]
        public void ValidateName_ExceedsMaximumLength_ThrowsValidationException()
        {
            string name = new string('A', 101); // 101 characters
            Assert.Throws<ValidationException>(() =>
                AircraftValidator.ValidateName(name));
        }

        [Fact]
        public void ValidateName_MaximumLength_IsAccepted()
        {
            string name = new string('A', 100); // 100 characters
            AircraftValidator.ValidateName(name);
        }

        [Fact]
        public void ValidateName_UserTrimmedLength()
        {
            string name = " " + new string('A', 100) + " "; // 100 characters with surrounding spaces
            AircraftValidator.ValidateName(name);
        }


        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        [InlineData("   ")]
        public void ValidateModel_EmptyModel_ThrowsValidationException(string? model)
        {
            Assert.Throws<ValidationException>(() =>
                AircraftValidator.ValidateModel(model));
        }

        [Fact]
        public void ValidateModel_ExceedsMaximumLength_ThrowsValidationException()
        {
            string model = new string('A', 101); // 101 characters
            Assert.Throws<ValidationException>(() =>
                AircraftValidator.ValidateModel(model));
        }

        [Fact]
        public void ValidateModel_MaximumLength_IsAccepted()
        {
            string model = new string('A', 100); // 100 characters
            AircraftValidator.ValidateModel(model);
        }

        [Fact]
        public void ValidateModel_UserTrimmedLength()
        {
            string model = " " + new string('A', 100) + " "; // 100 characters with surrounding spaces
            AircraftValidator.ValidateModel(model);
        }


        [Theory]
        [InlineData(AircraftStatus.Available)]
        [InlineData(AircraftStatus.Unavailable)]
        public void ValidateStatus_ValidStatus_IsAccepted(AircraftStatus status)
        {
            AircraftValidator.ValidateStatus(status);
        }

        [Theory]
        [InlineData((AircraftStatus)(-1))]
        [InlineData((AircraftStatus)(2))]
        [InlineData((AircraftStatus)(999))]
        public void ValidateStatus_InvalidStatus_ThrowsValidationException(AircraftStatus status)
        {
            Assert.Throws<ValidationException>(() =>
                AircraftValidator.ValidateStatus(status));
        }
    }
}