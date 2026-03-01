using System.Collections.Generic;
using NUnit.Framework;
using UnitConverter = OutSystems.Extension.UnitConverter.UnitConverter;

namespace OutSystems.Extension.UnitConverter.Tests
{
    /// <summary>
    /// Security-focused tests for the <see cref="UnitConverter"/> actions.
    /// Covers input length limits, double special values (NaN/Infinity),
    /// decimalPlaces bounds, and error message truncation.
    /// </summary>
    [TestFixture]
    public class UnitConverterSecurityTests
    {
        private readonly UnitConverter _sut = new();

        #region Helper Methods

        private (double convertedValue, bool isSuccess, string errorMessage) Convert(
            double value, string quantityType, string fromUnit, string toUnit)
        {
            _sut.ConvertUnit(value, quantityType, fromUnit, toUnit,
                out var convertedValue, out var isSuccess, out var errorMessage);
            return (convertedValue, isSuccess, errorMessage);
        }

        private (double parsedValue, string unitAbbreviation, string quantityTypeName, bool isSuccess, string errorMessage) Parse(
            string input)
        {
            _sut.ParseQuantity(input,
                out var parsedValue, out var unitAbbreviation, out var quantityTypeName,
                out var isSuccess, out var errorMessage);
            return (parsedValue, unitAbbreviation, quantityTypeName, isSuccess, errorMessage);
        }

        private (string formattedString, bool isSuccess, string errorMessage) Format(
            double value, string quantityType, string unit, int decimalPlaces)
        {
            _sut.FormatQuantity(value, quantityType, unit, decimalPlaces,
                out var formattedString, out var isSuccess, out var errorMessage);
            return (formattedString, isSuccess, errorMessage);
        }

        private (List<UnitInfo> units, bool isSuccess, string errorMessage) GetUnits(string quantityType)
        {
            _sut.GetSupportedUnits(quantityType,
                out var units, out var isSuccess, out var errorMessage);
            return (units, isSuccess, errorMessage);
        }

        private static string LongString(int length) => new string('A', length);

        #endregion

        #region Input Length Limit Tests

        [Test]
        public void ConvertUnit_ExtremelyLongQuantityType_ReturnsError()
        {
            var result = Convert(100, LongString(10000), "Meter", "Foot");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Does.Contain("exceeds maximum allowed length"));
            });
        }

        [Test]
        public void ConvertUnit_ExtremelyLongFromUnit_ReturnsError()
        {
            var result = Convert(100, "Length", LongString(10000), "Foot");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Does.Contain("exceeds maximum allowed length"));
            });
        }

        [Test]
        public void ConvertUnit_ExtremelyLongToUnit_ReturnsError()
        {
            var result = Convert(100, "Length", "Meter", LongString(10000));

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Does.Contain("exceeds maximum allowed length"));
            });
        }

        [Test]
        public void ParseQuantity_ExtremelyLongInput_ReturnsError()
        {
            var result = Parse(LongString(10000));

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Does.Contain("exceeds maximum allowed length"));
            });
        }

        [Test]
        public void FormatQuantity_ExtremelyLongQuantityType_ReturnsError()
        {
            var result = Format(1.5, LongString(10000), "Meter", 2);

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Does.Contain("exceeds maximum allowed length"));
            });
        }

        [Test]
        public void FormatQuantity_ExtremelyLongUnit_ReturnsError()
        {
            var result = Format(1.5, "Length", LongString(10000), 2);

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Does.Contain("exceeds maximum allowed length"));
            });
        }

        [Test]
        public void GetSupportedUnits_ExtremelyLongInput_ReturnsError()
        {
            var result = GetUnits(LongString(10000));

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Does.Contain("exceeds maximum allowed length"));
            });
        }

        #endregion

        #region Double Special Value Tests

        [Test]
        public void ConvertUnit_NaN_ReturnsError()
        {
            var result = Convert(double.NaN, "Length", "Meter", "Foot");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Does.Contain("finite number"));
            });
        }

        [Test]
        public void ConvertUnit_PositiveInfinity_ReturnsError()
        {
            var result = Convert(double.PositiveInfinity, "Length", "Meter", "Foot");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Does.Contain("finite number"));
            });
        }

        [Test]
        public void ConvertUnit_NegativeInfinity_ReturnsError()
        {
            var result = Convert(double.NegativeInfinity, "Length", "Meter", "Foot");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Does.Contain("finite number"));
            });
        }

        [Test]
        public void FormatQuantity_NaN_ReturnsError()
        {
            var result = Format(double.NaN, "Length", "Meter", 2);

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Does.Contain("finite number"));
            });
        }

        [Test]
        public void FormatQuantity_Infinity_ReturnsError()
        {
            var result = Format(double.PositiveInfinity, "Length", "Meter", 2);

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Does.Contain("finite number"));
            });
        }

        #endregion

        #region DecimalPlaces Bounds Tests

        [Test]
        public void FormatQuantity_IntMaxDecimalPlaces_DefaultsToTwo()
        {
            var result = Format(1.5, "Length", "Meter", int.MaxValue);

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.formattedString, Is.EqualTo("1.50 m"));
            });
        }

        [Test]
        public void FormatQuantity_LargeDecimalPlaces_DefaultsToTwo()
        {
            var result = Format(1.5, "Length", "Meter", 100000);

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.formattedString, Is.EqualTo("1.50 m"));
            });
        }

        #endregion

        #region Error Message Truncation Tests

        [Test]
        public void ConvertUnit_LongInvalidQuantityType_ErrorMessageIsTruncated()
        {
            var longInput = new string('X', 500);
            var result = Convert(100, longInput, "Meter", "Foot");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Does.Contain("(truncated)"));
                Assert.That(result.errorMessage, Does.Not.Contain(longInput));
            });
        }

        [Test]
        public void ConvertUnit_LongInvalidFromUnit_ErrorMessageIsTruncated()
        {
            var longInput = new string('X', 500);
            var result = Convert(100, "Length", longInput, "Foot");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Does.Contain("(truncated)"));
            });
        }

        [Test]
        public void ParseQuantity_LongInvalidInput_ErrorMessageIsTruncated()
        {
            var longInput = new string('X', 500);
            var result = Parse(longInput);

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Does.Contain("(truncated)"));
                Assert.That(result.errorMessage.Length, Is.LessThan(longInput.Length));
            });
        }

        #endregion

        #region Null Input Validation Tests

        [Test]
        public void ConvertUnit_NullQuantityType_ReturnsControlledError()
        {
            var result = Convert(100, null!, "Meter", "Foot");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Does.Contain("must be provided"));
                Assert.That(result.errorMessage, Does.Not.Contain("Parameter"));
            });
        }

        [Test]
        public void ParseQuantity_NullInput_ReturnsControlledError()
        {
            var result = Parse(null!);

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Does.Contain("must be provided"));
                Assert.That(result.errorMessage, Does.Not.Contain("Parameter"));
            });
        }

        [Test]
        public void FormatQuantity_NullQuantityType_ReturnsControlledError()
        {
            var result = Format(1.5, null!, "Meter", 2);

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Does.Contain("must be provided"));
                Assert.That(result.errorMessage, Does.Not.Contain("Parameter"));
            });
        }

        [Test]
        public void GetSupportedUnits_NullInput_ReturnsControlledError()
        {
            var result = GetUnits(null!);

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Does.Contain("must be provided"));
                Assert.That(result.errorMessage, Does.Not.Contain("Parameter"));
            });
        }

        #endregion
    }
}
