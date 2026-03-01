using NUnit.Framework;
using UnitConverter = OutSystems.Extension.UnitConverter.UnitConverter;

namespace OutSystems.Extension.UnitConverter.Tests
{
    /// <summary>
    /// Tests for the <see cref="UnitConverter.FormatQuantity"/> action.
    /// Covers formatting with various decimal places, quantity types, and error handling.
    /// </summary>
    [TestFixture]
    public class UnitConverterFormatQuantityTests
    {
        private readonly UnitConverter _sut = new();

        #region Helper Methods

        /// <summary>
        /// Wrapper that calls FormatQuantity and returns the out parameters.
        /// </summary>
        private (string formattedString, bool isSuccess, string errorMessage) Format(
            double value, string quantityType, string unit, int decimalPlaces = 2)
        {
            _sut.FormatQuantity(value, quantityType, unit, decimalPlaces,
                out string formattedString, out bool isSuccess, out string errorMessage);
            return (formattedString, isSuccess, errorMessage);
        }

        #endregion

        #region Valid Formatting Tests

        [Test]
        public void FormatQuantity_Meter_DefaultDecimals_ReturnsFormattedString()
        {
            var result = Format(1.5, "Length", "Meter");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.formattedString, Does.Contain("1.50"));
                Assert.That(result.formattedString, Does.Contain("m"));
                Assert.That(result.errorMessage, Is.Empty);
            });
        }

        [Test]
        public void FormatQuantity_Kilogram_ThreeDecimals_ReturnsFormattedString()
        {
            var result = Format(2.5, "Mass", "Kilogram", 3);

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.formattedString, Does.Contain("2.500"));
                Assert.That(result.formattedString, Does.Contain("kg"));
            });
        }

        [Test]
        public void FormatQuantity_ZeroDecimals_ReturnsWholeNumber()
        {
            var result = Format(3.7, "Length", "Meter", 0);

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.formattedString, Does.Contain("4"));
                Assert.That(result.formattedString, Does.Contain("m"));
            });
        }

        [Test]
        public void FormatQuantity_ZeroValue_FormatsCorrectly()
        {
            var result = Format(0.0, "Mass", "Kilogram", 2);

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.formattedString, Does.Contain("0.00"));
                Assert.That(result.formattedString, Does.Contain("kg"));
            });
        }

        [Test]
        public void FormatQuantity_NegativeDecimalPlaces_DefaultsToTwo()
        {
            var result = Format(1.23456, "Length", "Meter", -1);

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.formattedString, Does.Contain("1.23"));
            });
        }

        [Test]
        public void FormatQuantity_LargeValue_FormatsCorrectly()
        {
            var result = Format(1000000.0, "Length", "Meter", 0);

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.formattedString, Does.Contain("1000000"));
            });
        }

        [Test]
        public void FormatQuantity_FiveDecimals_FormatsCorrectly()
        {
            var result = Format(3.14159, "Length", "Meter", 5);

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.formattedString, Does.Contain("3.14159"));
            });
        }

        #endregion

        #region Error Handling Tests

        [Test]
        public void FormatQuantity_InvalidQuantityType_ReturnsError()
        {
            var result = Format(1.0, "FakeType", "Meter");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.formattedString, Is.Empty);
                Assert.That(result.errorMessage, Does.Contain("Unknown quantity type"));
            });
        }

        [Test]
        public void FormatQuantity_InvalidUnit_ReturnsError()
        {
            var result = Format(1.0, "Length", "FakeUnit");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.formattedString, Is.Empty);
                Assert.That(result.errorMessage, Does.Contain("Unknown unit"));
            });
        }

        [Test]
        public void FormatQuantity_NullQuantityType_ReturnsError()
        {
            _sut.FormatQuantity(1.0, null!, "Meter", 2,
                out string formattedString, out bool isSuccess, out string errorMessage);

            Assert.Multiple(() =>
            {
                Assert.That(isSuccess, Is.False);
                Assert.That(errorMessage, Is.Not.Empty);
            });
        }

        [Test]
        public void FormatQuantity_NullUnit_ReturnsError()
        {
            _sut.FormatQuantity(1.0, "Length", null!, 2,
                out string formattedString, out bool isSuccess, out string errorMessage);

            Assert.Multiple(() =>
            {
                Assert.That(isSuccess, Is.False);
                Assert.That(errorMessage, Is.Not.Empty);
            });
        }

        #endregion
    }
}
