using NUnit.Framework;
using UnitConverter = OutSystems.Extension.UnitConverter.UnitConverter;

namespace OutSystems.Extension.UnitConverter.Tests
{
    /// <summary>
    /// Tests for the <see cref="UnitConverter.GetSupportedQuantities"/> action.
    /// Verifies that the full list of quantity types is returned correctly.
    /// </summary>
    [TestFixture]
    public class UnitConverterGetSupportedQuantitiesTests
    {
        private readonly UnitConverter _sut = new();

        #region Valid Retrieval Tests

        [Test]
        public void GetSupportedQuantities_ReturnsNonEmptyList()
        {
            _sut.GetSupportedQuantities(out List<QuantityTypeInfo> quantities);

            Assert.That(quantities, Is.Not.Empty);
        }

        [Test]
        public void GetSupportedQuantities_ReturnsOver100Types()
        {
            _sut.GetSupportedQuantities(out List<QuantityTypeInfo> quantities);

            Assert.That(quantities.Count, Is.GreaterThan(100));
        }

        [TestCase("Length")]
        [TestCase("Mass")]
        [TestCase("Temperature")]
        [TestCase("Speed")]
        [TestCase("Volume")]
        [TestCase("Area")]
        [TestCase("Duration")]
        [TestCase("Force")]
        [TestCase("Power")]
        [TestCase("Energy")]
        [TestCase("Pressure")]
        [TestCase("ElectricCurrent")]
        public void GetSupportedQuantities_ContainsExpectedType(string expectedType)
        {
            _sut.GetSupportedQuantities(out List<QuantityTypeInfo> quantities);

            Assert.That(
                quantities.Any(q => q.QuantityType == expectedType),
                Is.True,
                $"Expected quantity type \"{expectedType}\" not found in the returned list.");
        }

        [Test]
        public void GetSupportedQuantities_AllTypesHaveNonEmptyNames()
        {
            _sut.GetSupportedQuantities(out List<QuantityTypeInfo> quantities);

            foreach (var q in quantities)
            {
                Assert.That(q.QuantityType, Is.Not.Null.And.Not.Empty,
                    "All quantity type names should be non-empty.");
            }
        }

        [Test]
        public void GetSupportedQuantities_IsSortedAlphabetically()
        {
            _sut.GetSupportedQuantities(out List<QuantityTypeInfo> quantities);

            var names = quantities.Select(q => q.QuantityType).ToList();
            var sorted = names.OrderBy(n => n).ToList();

            Assert.That(names, Is.EqualTo(sorted));
        }

        [Test]
        public void GetSupportedQuantities_NoDuplicates()
        {
            _sut.GetSupportedQuantities(out List<QuantityTypeInfo> quantities);

            var names = quantities.Select(q => q.QuantityType).ToList();
            var distinct = names.Distinct().ToList();

            Assert.That(names.Count, Is.EqualTo(distinct.Count), "There should be no duplicate quantity types.");
        }

        #endregion
    }
}
