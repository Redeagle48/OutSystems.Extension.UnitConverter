using NUnit.Framework;
using UnitConverter = OutSystems.Extension.UnitConverter.UnitConverter;

namespace OutSystems.Extension.UnitConverter.Tests
{
    /// <summary>
    /// Tests for the <see cref="UnitConverter.ConvertUnit"/> action.
    /// Covers valid conversions across multiple quantity types, edge cases,
    /// and error handling for invalid inputs.
    /// </summary>
    [TestFixture]
    public class UnitConverterConvertUnitTests
    {
        private readonly UnitConverter _sut = new();

        #region Helper Methods

        /// <summary>
        /// Wrapper that calls ConvertUnit and returns the out parameters for easier assertion.
        /// </summary>
        private (double convertedValue, bool isSuccess, string errorMessage) Convert(
            double value, string quantityType, string fromUnit, string toUnit)
        {
            _sut.ConvertUnit(value, quantityType, fromUnit, toUnit,
                out double convertedValue, out bool isSuccess, out string errorMessage);
            return (convertedValue, isSuccess, errorMessage);
        }

        #endregion

        #region Valid Conversion Tests

        [Test]
        public void ConvertUnit_MeterToFoot_ReturnsCorrectValue()
        {
            var result = Convert(1.0, "Length", "Meter", "Foot");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.convertedValue, Is.EqualTo(3.28084).Within(0.001));
                Assert.That(result.errorMessage, Is.Empty);
            });
        }

        [Test]
        public void ConvertUnit_KilogramToPound_ReturnsCorrectValue()
        {
            var result = Convert(1.0, "Mass", "Kilogram", "Pound");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.convertedValue, Is.EqualTo(2.20462).Within(0.001));
                Assert.That(result.errorMessage, Is.Empty);
            });
        }

        [Test]
        public void ConvertUnit_CelsiusToFahrenheit_ReturnsCorrectValue()
        {
            var result = Convert(100.0, "Temperature", "DegreeCelsius", "DegreeFahrenheit");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.convertedValue, Is.EqualTo(212.0).Within(0.01));
                Assert.That(result.errorMessage, Is.Empty);
            });
        }

        [Test]
        public void ConvertUnit_FahrenheitToCelsius_ReturnsCorrectValue()
        {
            var result = Convert(32.0, "Temperature", "DegreeFahrenheit", "DegreeCelsius");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.convertedValue, Is.EqualTo(0.0).Within(0.01));
                Assert.That(result.errorMessage, Is.Empty);
            });
        }

        [Test]
        public void ConvertUnit_KilometerToMile_ReturnsCorrectValue()
        {
            var result = Convert(1.0, "Length", "Kilometer", "Mile");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.convertedValue, Is.EqualTo(0.621371).Within(0.001));
                Assert.That(result.errorMessage, Is.Empty);
            });
        }

        [Test]
        public void ConvertUnit_LiterToGallonUS_ReturnsCorrectValue()
        {
            var result = Convert(1.0, "Volume", "Liter", "UsGallon");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.convertedValue, Is.EqualTo(0.264172).Within(0.001));
                Assert.That(result.errorMessage, Is.Empty);
            });
        }

        [Test]
        public void ConvertUnit_ZeroValue_ReturnsZero()
        {
            var result = Convert(0.0, "Length", "Meter", "Foot");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.convertedValue, Is.EqualTo(0.0));
                Assert.That(result.errorMessage, Is.Empty);
            });
        }

        [Test]
        public void ConvertUnit_NegativeValue_ReturnsCorrectNegative()
        {
            var result = Convert(-40.0, "Temperature", "DegreeCelsius", "DegreeFahrenheit");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.convertedValue, Is.EqualTo(-40.0).Within(0.01));
                Assert.That(result.errorMessage, Is.Empty);
            });
        }

        [Test]
        public void ConvertUnit_SameUnit_ReturnsSameValue()
        {
            var result = Convert(42.5, "Length", "Meter", "Meter");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.convertedValue, Is.EqualTo(42.5).Within(0.0001));
                Assert.That(result.errorMessage, Is.Empty);
            });
        }

        [Test]
        public void ConvertUnit_CaseInsensitiveQuantityType_Succeeds()
        {
            var result = Convert(1.0, "length", "Meter", "Foot");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.convertedValue, Is.GreaterThan(0));
            });
        }

        [Test]
        public void ConvertUnit_CaseInsensitiveUnit_Succeeds()
        {
            var result = Convert(1.0, "Length", "meter", "foot");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.convertedValue, Is.GreaterThan(0));
            });
        }

        [TestCase("Speed", "MeterPerSecond", "KilometerPerHour", 3.6)]
        [TestCase("Area", "SquareMeter", "SquareFoot", 10.7639)]
        public void ConvertUnit_VariousQuantities_ReturnsExpected(
            string quantityType, string fromUnit, string toUnit, double expected)
        {
            var result = Convert(1.0, quantityType, fromUnit, toUnit);

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.convertedValue, Is.EqualTo(expected).Within(0.01));
            });
        }

        #endregion

        #region Error Handling Tests

        [Test]
        public void ConvertUnit_InvalidQuantityType_ReturnsError()
        {
            var result = Convert(1.0, "FakeQuantity", "Meter", "Foot");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.convertedValue, Is.EqualTo(0));
                Assert.That(result.errorMessage, Does.Contain("Unknown quantity type"));
                Assert.That(result.errorMessage, Does.Contain("FakeQuantity"));
            });
        }

        [Test]
        public void ConvertUnit_InvalidFromUnit_ReturnsError()
        {
            var result = Convert(1.0, "Length", "FakeUnit", "Foot");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.convertedValue, Is.EqualTo(0));
                Assert.That(result.errorMessage, Does.Contain("Unknown source unit"));
                Assert.That(result.errorMessage, Does.Contain("FakeUnit"));
            });
        }

        [Test]
        public void ConvertUnit_InvalidToUnit_ReturnsError()
        {
            var result = Convert(1.0, "Length", "Meter", "FakeUnit");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.convertedValue, Is.EqualTo(0));
                Assert.That(result.errorMessage, Does.Contain("Unknown target unit"));
                Assert.That(result.errorMessage, Does.Contain("FakeUnit"));
            });
        }

        [Test]
        public void ConvertUnit_EmptyQuantityType_ReturnsError()
        {
            var result = Convert(1.0, "", "Meter", "Foot");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Is.Not.Empty);
            });
        }

        [Test]
        public void ConvertUnit_NullQuantityType_ReturnsError()
        {
            var result = Convert(1.0, null!, "Meter", "Foot");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Is.Not.Empty);
            });
        }

        [Test]
        public void ConvertUnit_NullFromUnit_ReturnsError()
        {
            var result = Convert(1.0, "Length", null!, "Foot");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Is.Not.Empty);
            });
        }

        [Test]
        public void ConvertUnit_NullToUnit_ReturnsError()
        {
            var result = Convert(1.0, "Length", "Meter", null!);

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Is.Not.Empty);
            });
        }

        #endregion
    }
}
