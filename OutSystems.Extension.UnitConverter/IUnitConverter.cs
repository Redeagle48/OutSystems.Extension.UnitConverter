using System.Collections.Generic;
using OutSystems.ExternalLibraries.SDK;

namespace OutSystems.Extension.UnitConverter
{
    /// <summary>
    /// Provides unit conversion, parsing, and formatting capabilities
    /// using the UnitsNet library. Supports 100+ quantity types and
    /// thousands of unit conversions.
    /// </summary>
    [OSInterface(
        Description = "Provides unit conversion, parsing, and formatting capabilities. Supports 100+ quantity types (Length, Mass, Temperature, etc.) and thousands of unit conversions.",
        IconResourceName = "OutSystems.Extension.UnitConverter.resources.UnitConverter_icon.png",
        Name = "UnitConverter"
    )]
    public interface IUnitConverter
    {
        /// <summary>
        /// Converts a numeric value from one unit to another within the same quantity type.
        /// For example, to convert 100 meters to feet, use quantityType "Length", fromUnit "Meter", and toUnit "Foot".
        /// </summary>
        /// <param name="value">The numeric value to convert.</param>
        /// <param name="quantityType">The quantity type name (e.g. "Length", "Mass", "Temperature").</param>
        /// <param name="fromUnit">The source unit name (e.g. "Meter", "Kilogram", "DegreeCelsius").</param>
        /// <param name="toUnit">The target unit name (e.g. "Foot", "Pound", "DegreeFahrenheit").</param>
        /// <param name="convertedValue">The converted numeric value in the target unit.</param>
        /// <param name="isSuccess">True if the conversion was successful.</param>
        /// <param name="errorMessage">Error message if the conversion failed; empty on success.</param>
        [OSAction(
            Description = "Converts a numeric value from one unit to another within the same quantity type (e.g. Length: Meter to Foot).",
            IconResourceName = "OutSystems.Extension.UnitConverter.resources.UnitConverter_icon.png"
        )]
        void ConvertUnit(
            [OSParameterAttribute(Description = "The numeric value to convert.")]
            double value,

            [OSParameterAttribute(Description = "The quantity type name (e.g. \"Length\", \"Mass\", \"Temperature\").")]
            string quantityType,

            [OSParameterAttribute(Description = "The source unit name (e.g. \"Meter\", \"Kilogram\", \"DegreeCelsius\").")]
            string fromUnit,

            [OSParameterAttribute(Description = "The target unit name (e.g. \"Foot\", \"Pound\", \"DegreeFahrenheit\").")]
            string toUnit,

            [OSParameterAttribute(Description = "The converted numeric value in the target unit.")]
            out double convertedValue,

            [OSParameterAttribute(Description = "True if the conversion was successful.")]
            out bool isSuccess,

            [OSParameterAttribute(Description = "Error message if the conversion failed; empty on success.")]
            out string errorMessage
        );

        /// <summary>
        /// Parses a human-readable quantity string (e.g. "1.5 kg", "100 m") into its numeric value,
        /// unit abbreviation, and quantity type.
        /// </summary>
        /// <param name="input">The quantity string to parse (e.g. "1.5 kg", "100 m", "72 degF").</param>
        /// <param name="parsedValue">The parsed numeric value.</param>
        /// <param name="unitAbbreviation">The abbreviation of the parsed unit.</param>
        /// <param name="quantityTypeName">The name of the quantity type that was detected.</param>
        /// <param name="isSuccess">True if parsing was successful.</param>
        /// <param name="errorMessage">Error message if parsing failed; empty on success.</param>
        [OSAction(
            Description = "Parses a human-readable quantity string (e.g. \"1.5 kg\") into its value, unit abbreviation, and quantity type.",
            IconResourceName = "OutSystems.Extension.UnitConverter.resources.UnitConverter_icon.png"
        )]
        void ParseQuantity(
            [OSParameterAttribute(Description = "The quantity string to parse (e.g. \"1.5 kg\", \"100 m\", \"72 degF\").")]
            string input,

            [OSParameterAttribute(Description = "The parsed numeric value.")]
            out double parsedValue,

            [OSParameterAttribute(Description = "The abbreviation of the parsed unit.")]
            out string unitAbbreviation,

            [OSParameterAttribute(Description = "The name of the quantity type that was detected.")]
            out string quantityTypeName,

            [OSParameterAttribute(Description = "True if parsing was successful.")]
            out bool isSuccess,

            [OSParameterAttribute(Description = "Error message if parsing failed; empty on success.")]
            out string errorMessage
        );

        /// <summary>
        /// Formats a numeric value with its unit as a display string with the specified
        /// number of decimal places.
        /// </summary>
        /// <param name="value">The numeric value.</param>
        /// <param name="quantityType">The quantity type name (e.g. "Length", "Mass").</param>
        /// <param name="unit">The unit name (e.g. "Meter", "Kilogram").</param>
        /// <param name="decimalPlaces">Number of decimal places in the formatted output (0–15). Values outside this range default to 2.</param>
        /// <param name="formattedString">The formatted quantity string (e.g. "1.50 m").</param>
        /// <param name="isSuccess">True if formatting was successful.</param>
        /// <param name="errorMessage">Error message if formatting failed; empty on success.</param>
        [OSAction(
            Description = "Formats a numeric value with its unit as a display string (e.g. \"1.50 m\") with configurable decimal places.",
            IconResourceName = "OutSystems.Extension.UnitConverter.resources.UnitConverter_icon.png"
        )]
        void FormatQuantity(
            [OSParameterAttribute(Description = "The numeric value.")]
            double value,

            [OSParameterAttribute(Description = "The quantity type name (e.g. \"Length\", \"Mass\").")]
            string quantityType,

            [OSParameterAttribute(Description = "The unit name (e.g. \"Meter\", \"Kilogram\").")]
            string unit,

            [OSParameterAttribute(Description = "Number of decimal places in the formatted output (0–15). Values outside this range default to 2.")]
            int decimalPlaces,

            [OSParameterAttribute(Description = "The formatted quantity string (e.g. \"1.50 m\").")]
            out string formattedString,

            [OSParameterAttribute(Description = "True if formatting was successful.")]
            out bool isSuccess,

            [OSParameterAttribute(Description = "Error message if formatting failed; empty on success.")]
            out string errorMessage
        );

        /// <summary>
        /// Returns all available units for a given quantity type, including the unit name
        /// and its abbreviation.
        /// </summary>
        /// <param name="quantityType">The quantity type name (e.g. "Length", "Mass", "Temperature").</param>
        /// <param name="units">List of supported units with their names and abbreviations.</param>
        /// <param name="isSuccess">True if the quantity type was found.</param>
        /// <param name="errorMessage">Error message if the quantity type was not found; empty on success.</param>
        [OSAction(
            Description = "Returns all available units for a given quantity type (e.g. \"Length\" returns Meter, Foot, Inch, etc.).",
            IconResourceName = "OutSystems.Extension.UnitConverter.resources.UnitConverter_icon.png"
        )]
        void GetSupportedUnits(
            [OSParameterAttribute(Description = "The quantity type name (e.g. \"Length\", \"Mass\", \"Temperature\").")]
            string quantityType,

            [OSParameterAttribute(Description = "List of supported units with their names and abbreviations.")]
            out List<UnitInfo> units,

            [OSParameterAttribute(Description = "True if the quantity type was found.")]
            out bool isSuccess,

            [OSParameterAttribute(Description = "Error message if the quantity type was not found; empty on success.")]
            out string errorMessage
        );

        /// <summary>
        /// Returns all available quantity type names (e.g. Length, Mass,
        /// Temperature, Speed, etc.).
        /// </summary>
        /// <param name="quantities">List of all supported quantity type names.</param>
        [OSAction(
            Description = "Returns all available quantity type names (100+ types including Length, Mass, Temperature, Speed, etc.).",
            IconResourceName = "OutSystems.Extension.UnitConverter.resources.UnitConverter_icon.png"
        )]
        void GetSupportedQuantities(
            [OSParameterAttribute(Description = "List of all supported quantity type names.")]
            out List<QuantityTypeInfo> quantities
        );
    }
}
