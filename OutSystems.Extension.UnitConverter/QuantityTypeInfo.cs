using OutSystems.ExternalLibraries.SDK;

namespace OutSystems.Extension.UnitConverter
{
    /// <summary>
    /// Represents a supported quantity type name (e.g. "Length", "Mass", "Temperature").
    /// </summary>
    [OSStructure(Description = "Represents a supported quantity type name (e.g. \"Length\", \"Mass\", \"Temperature\").")]
    public struct QuantityTypeInfo
    {
        /// <summary>
        /// The name of the quantity type. Use this value as input for
        /// ConvertUnit, FormatQuantity, and GetSupportedUnits actions.
        /// </summary>
        [OSStructureField(Description = "The name of the quantity type (e.g. \"Length\", \"Mass\"). Use this value in ConvertUnit, FormatQuantity, and GetSupportedUnits.")]
        public string QuantityType;

        /// <summary>
        /// Creates a new QuantityTypeInfo with a default empty value.
        /// </summary>
        public QuantityTypeInfo()
        {
            QuantityType = string.Empty;
        }
    }
}
