using NUnit.Framework;
using UnitConverter = OutSystems.Extension.UnitConverter.UnitConverter;

namespace OutSystems.Extension.UnitConverter.Tests
{
    /// <summary>
    /// Tests for the <see cref="UnitConverter.GetSupportedUnits"/> action.
    /// Covers retrieval of units for known quantity types and error handling for invalid types.
    /// </summary>
    [TestFixture]
    public class UnitConverterGetSupportedUnitsTests
    {
        private readonly UnitConverter _sut = new();

        #region Helper Methods

        /// <summary>
        /// Wrapper that calls GetSupportedUnits and returns the out parameters.
        /// </summary>
        private (List<UnitInfo> units, bool isSuccess, string errorMessage) GetUnits(string quantityType)
        {
            _sut.GetSupportedUnits(quantityType,
                out List<UnitInfo> units, out bool isSuccess, out string errorMessage);
            return (units, isSuccess, errorMessage);
        }

        #endregion

        #region Valid Retrieval Tests

        [Test]
        public void GetSupportedUnits_Length_ReturnsMultipleUnits()
        {
            var result = GetUnits("Length");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.units, Is.Not.Empty);
                Assert.That(result.units.Count, Is.GreaterThan(10));
                Assert.That(result.errorMessage, Is.Empty);
            });
        }

        [Test]
        public void GetSupportedUnits_Length_ContainsMeter()
        {
            var result = GetUnits("Length");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.units.Any(u => u.UnitName == "Meter"), Is.True);
                Assert.That(result.units.Any(u => u.Abbreviation == "m"), Is.True);
            });
        }

        [Test]
        public void GetSupportedUnits_Mass_ContainsKilogram()
        {
            var result = GetUnits("Mass");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.units.Any(u => u.UnitName == "Kilogram"), Is.True);
                Assert.That(result.units.Any(u => u.Abbreviation == "kg"), Is.True);
            });
        }

        [Test]
        public void GetSupportedUnits_Temperature_ContainsDegreeCelsius()
        {
            var result = GetUnits("Temperature");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.units.Any(u => u.UnitName == "DegreeCelsius"), Is.True);
            });
        }

        [Test]
        public void GetSupportedUnits_AllUnitsHaveNonEmptyFields()
        {
            var result = GetUnits("Length");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                foreach (var unit in result.units)
                {
                    Assert.That(unit.UnitName, Is.Not.Null.And.Not.Empty,
                        $"UnitName should not be empty");
                    Assert.That(unit.Abbreviation, Is.Not.Null.And.Not.Empty,
                        $"Abbreviation should not be empty for {unit.UnitName}");
                }
            });
        }

        [Test]
        public void GetSupportedUnits_CaseInsensitive_Succeeds()
        {
            var result = GetUnits("length");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.True);
                Assert.That(result.units, Is.Not.Empty);
            });
        }

        #endregion

        #region Error Handling Tests

        [Test]
        public void GetSupportedUnits_InvalidQuantityType_ReturnsError()
        {
            var result = GetUnits("NonExistent");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.units, Is.Empty);
                Assert.That(result.errorMessage, Does.Contain("Unknown quantity type"));
            });
        }

        [Test]
        public void GetSupportedUnits_EmptyString_ReturnsError()
        {
            var result = GetUnits("");

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.units, Is.Empty);
                Assert.That(result.errorMessage, Is.Not.Empty);
            });
        }

        [Test]
        public void GetSupportedUnits_NullInput_ReturnsError()
        {
            var result = GetUnits(null!);

            Assert.Multiple(() =>
            {
                Assert.That(result.isSuccess, Is.False);
                Assert.That(result.units, Is.Empty);
                Assert.That(result.errorMessage, Is.Not.Empty);
            });
        }

        #endregion
    }
}
