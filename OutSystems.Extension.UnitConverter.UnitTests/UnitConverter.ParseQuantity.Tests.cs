using NUnit.Framework;
using UnitConverter = OutSystems.Extension.UnitConverter.UnitConverter;

namespace OutSystems.Extension.UnitConverter.Tests
{
    /// <summary>
    /// Tests for the <see cref="UnitConverter.ParseQuantity"/> action.
    /// Covers parsing of various quantity formats, unit detection, and error handling.
    /// </summary>
    [TestFixture]
    public class UnitConverterParseQuantityTests
    {
        private readonly UnitConverter _sut = new();

        #region Helper Methods

        /// <summary>
        /// Wrapper that calls ParseQuantity and returns the out parameters.
        /// </summary>
        private (double parsedValue, string unitAbbreviation, string quantityTypeName, bool isSuccess, string errorMessage) Parse(string input)
        {
            _sut.ParseQuantity(input,
                out double parsedValue, out string unitAbbreviation, out string quantityTypeName,
                out bool isSuccess, out string errorMessage);
            return (parsedValue, unitAbbreviation, quantityTypeName, isSuccess, errorMessage);
        }

        #endregion

        #region Valid Parsing Tests

        [Test]
        public void ParseQuantity_Kilograms_ReturnsCorrectComponents()
        {
            var result = Parse("1.5 kg");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.parsedValue, Is.EqualTo(1.5).Within(0.001));
                Assert.That(result.unitAbbreviation, Is.EqualTo("kg"));
                Assert.That(result.quantityTypeName, Is.EqualTo("Mass"));
                Assert.That(result.errorMessage, Is.Empty);
            });
        }

        [Test]
        public void ParseQuantity_Meters_ReturnsCorrectComponents()
        {
            var result = Parse("100 m");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.parsedValue, Is.EqualTo(100.0).Within(0.001));
                Assert.That(result.unitAbbreviation, Is.EqualTo("m"));
                Assert.That(result.errorMessage, Is.Empty);
            });
        }

        [Test]
        public void ParseQuantity_Kilometers_ReturnsCorrectComponents()
        {
            var result = Parse("5.25 km");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.parsedValue, Is.EqualTo(5.25).Within(0.001));
                Assert.That(result.unitAbbreviation, Is.EqualTo("km"));
                Assert.That(result.quantityTypeName, Is.EqualTo("Length"));
            });
        }

        [Test]
        public void ParseQuantity_ZeroValue_ParsesSuccessfully()
        {
            var result = Parse("0 kg");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.parsedValue, Is.EqualTo(0.0));
            });
        }

        [Test]
        public void ParseQuantity_WhitespaceAroundInput_ParsesSuccessfully()
        {
            var result = Parse("  3.14 m  ");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.parsedValue, Is.EqualTo(3.14).Within(0.001));
            });
        }

        [Test]
        public void ParseQuantity_Pounds_ReturnsCorrectComponents()
        {
            var result = Parse("10 lb");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.parsedValue, Is.EqualTo(10.0).Within(0.001));
                Assert.That(result.quantityTypeName, Is.EqualTo("Mass"));
            });
        }

        [Test]
        public void ParseQuantity_DecimalPrecision_MaintainsPrecision()
        {
            var result = Parse("3.14159 m");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.parsedValue, Is.EqualTo(3.14159).Within(0.00001));
            });
        }

        #endregion

        #region Error Handling Tests

        [Test]
        public void ParseQuantity_InvalidInput_ReturnsError()
        {
            var result = Parse("not a quantity");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Is.Not.Empty);
                Assert.That(result.parsedValue, Is.EqualTo(0));
                Assert.That(result.unitAbbreviation, Is.Empty);
                Assert.That(result.quantityTypeName, Is.Empty);
            });
        }

        [Test]
        public void ParseQuantity_EmptyString_ReturnsError()
        {
            var result = Parse("");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Does.Contain("empty"));
            });
        }

        [Test]
        public void ParseQuantity_WhitespaceOnly_ReturnsError()
        {
            var result = Parse("   ");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Is.Not.Empty);
            });
        }

        [Test]
        public void ParseQuantity_NullInput_ReturnsError()
        {
            var result = Parse(null!);

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Is.Not.Empty);
            });
        }

        [Test]
        public void ParseQuantity_GarbageText_ReturnsError()
        {
            var result = Parse("abc xyz");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.errorMessage, Is.Not.Empty);
            });
        }

        #endregion
    }
}
