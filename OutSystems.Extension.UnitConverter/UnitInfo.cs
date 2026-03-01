using OutSystems.ExternalLibraries.SDK;

namespace OutSystems.Extension.UnitConverter
{
    /// <summary>
    /// Represents a single unit within a quantity type, including its
    /// programmatic name and display abbreviation.
    /// </summary>
    [OSStructure(Description = "Represents a unit with its name and display abbreviation.")]
    public struct UnitInfo
    {
        /// <summary>
        /// The programmatic name of the unit (e.g. "Meter", "Kilogram", "DegreeCelsius").
        /// Use this value as input for the ConvertUnit and FormatQuantity actions.
        /// </summary>
        [OSStructureField(Description = "The programmatic name of the unit (e.g. \"Meter\", \"Kilogram\"). Use this value in ConvertUnit and FormatQuantity.")]
        public string UnitName;

        /// <summary>
        /// The display abbreviation of the unit (e.g. "m", "kg", "degC").
        /// </summary>
        [OSStructureField(Description = "The display abbreviation of the unit (e.g. \"m\", \"kg\", \"degC\").")]
        public string Abbreviation;

        /// <summary>
        /// Creates a new UnitInfo with default empty values.
        /// </summary>
        public UnitInfo()
        {
            UnitName = string.Empty;
            Abbreviation = string.Empty;
        }
    }
}
