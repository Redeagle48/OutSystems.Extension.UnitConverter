using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnitsNet;

namespace OutSystems.Extension.UnitConverter
{
    /// <summary>
    /// Implementation of <see cref="IUnitConverter"/> providing unit conversion,
    /// parsing, and formatting capabilities using the UnitsNet library.
    /// </summary>
    public class UnitConverter : IUnitConverter
    {
        private const int MaxStringInputLength = 1000;
        private const int MaxDecimalPlaces = 15;

        private static string Sanitize(string input, int maxLength = 200)
        {
            if (input.Length <= maxLength) return input;
            return input.Substring(0, maxLength) + "...(truncated)";
        }

        /// <summary>
        /// Cached mapping of quantity type names (case-insensitive) to their QuantityInfo metadata.
        /// Built once on first access to avoid repeated reflection lookups.
        /// </summary>
        private static readonly Dictionary<string, QuantityInfo> QuantityInfoByName =
            BuildQuantityInfoLookup();

        private static readonly Dictionary<string, Dictionary<string, UnitsNet.UnitInfo>> UnitInfoByQuantityAndName =
            BuildUnitInfoLookup();

        private static readonly QuantityInfo[] CachedQuantityInfos = Quantity.Infos;

        private static readonly string AvailableQuantityTypesPreview = BuildAvailableTypesPreview();

        private static readonly List<QuantityTypeInfo> CachedSupportedQuantities = BuildSupportedQuantities();

        private static readonly Dictionary<string, List<UnitInfo>> CachedSupportedUnits = BuildSupportedUnitsCache();

        private static readonly Dictionary<string, string> CachedAvailableUnitNames = BuildAvailableUnitNamesCache();

        private static Dictionary<string, QuantityInfo> BuildQuantityInfoLookup()
        {
            var lookup = new Dictionary<string, QuantityInfo>(StringComparer.OrdinalIgnoreCase);
            foreach (var info in Quantity.Infos)
            {
                lookup[info.Name] = info;
            }
            return lookup;
        }

        private static Dictionary<string, Dictionary<string, UnitsNet.UnitInfo>> BuildUnitInfoLookup()
        {
            var lookup = new Dictionary<string, Dictionary<string, UnitsNet.UnitInfo>>(StringComparer.OrdinalIgnoreCase);
            foreach (var qInfo in Quantity.Infos)
            {
                var unitLookup = new Dictionary<string, UnitsNet.UnitInfo>(StringComparer.OrdinalIgnoreCase);
                foreach (var ui in qInfo.UnitInfos)
                    unitLookup[ui.Name] = ui;
                lookup[qInfo.Name] = unitLookup;
            }
            return lookup;
        }

        private static string BuildAvailableTypesPreview()
        {
            var top20 = QuantityInfoByName.Keys.OrderBy(k => k).Take(20);
            return string.Join(", ", top20) + ", ...";
        }

        private static List<QuantityTypeInfo> BuildSupportedQuantities()
        {
            return Quantity.Infos
                .OrderBy(i => i.Name)
                .Select(i => new QuantityTypeInfo { QuantityType = i.Name })
                .ToList();
        }

        private static Dictionary<string, List<UnitInfo>> BuildSupportedUnitsCache()
        {
            var cache = new Dictionary<string, List<UnitInfo>>(StringComparer.OrdinalIgnoreCase);
            foreach (var qInfo in Quantity.Infos)
            {
                var units = new List<UnitInfo>(qInfo.UnitInfos.Length);
                foreach (var ui in qInfo.UnitInfos)
                {
                    units.Add(new UnitInfo
                    {
                        UnitName = ui.Name,
                        Abbreviation = GetUnitAbbreviation(ui.Value)
                    });
                }
                cache[qInfo.Name] = units;
            }
            return cache;
        }

        private static Dictionary<string, string> BuildAvailableUnitNamesCache()
        {
            var cache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var qInfo in Quantity.Infos)
            {
                var names = qInfo.UnitInfos.Select(u => u.Name).Take(20);
                var result = string.Join(", ", names);
                if (qInfo.UnitInfos.Length > 20)
                    result += $", ... ({qInfo.UnitInfos.Length - 20} more)";
                cache[qInfo.Name] = result;
            }
            return cache;
        }

        /// <summary>
        /// Attempts to find the QuantityInfo for a given quantity type name (case-insensitive).
        /// </summary>
        private static bool TryGetQuantityInfo(string quantityType, out QuantityInfo? info)
        {
            if (string.IsNullOrWhiteSpace(quantityType))
            {
                info = null;
                return false;
            }

            if (QuantityInfoByName.TryGetValue(quantityType.Trim(), out var found))
            {
                info = found;
                return true;
            }

            info = null;
            return false;
        }

        /// <summary>
        /// Attempts to find a UnitsNet UnitInfo by name within a given QuantityInfo (case-insensitive).
        /// </summary>
        private static bool TryGetUnitInfo(QuantityInfo quantityInfo, string unitName, out UnitsNet.UnitInfo? unitInfo)
        {
            if (string.IsNullOrWhiteSpace(unitName))
            {
                unitInfo = null;
                return false;
            }

            if (UnitInfoByQuantityAndName.TryGetValue(quantityInfo.Name, out var unitLookup) &&
                unitLookup.TryGetValue(unitName.Trim(), out var found))
            {
                unitInfo = found;
                return true;
            }

            unitInfo = null;
            return false;
        }

        /// <summary>
        /// Returns a comma-separated list of valid unit names for a quantity, used in error messages.
        /// Limits to first 20 units to avoid excessively long messages.
        /// </summary>
        private static string GetAvailableUnitNames(QuantityInfo quantityInfo)
        {
            return CachedAvailableUnitNames.TryGetValue(quantityInfo.Name, out var cached)
                ? cached
                : string.Join(", ", quantityInfo.UnitInfos.Select(u => u.Name).Take(20));
        }

        /// <summary>
        /// Gets the default abbreviation for a unit enum value using the UnitsNet abbreviation cache.
        /// </summary>
        private static string GetUnitAbbreviation(Enum unitEnum)
        {
            try
            {
                return UnitAbbreviationsCache.Default.GetDefaultAbbreviation(
                    unitEnum.GetType(),
                    Convert.ToInt32(unitEnum),
                    CultureInfo.InvariantCulture);
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                return unitEnum.ToString();
            }
        }

        /// <inheritdoc />
        public void ConvertUnit(
            double value, string quantityType, string fromUnit, string toUnit,
            out double convertedValue, out bool isSuccess, out string errorMessage)
        {
            convertedValue = 0;
            isSuccess = false;
            errorMessage = string.Empty;

            if (quantityType is null || quantityType.Length > MaxStringInputLength)
            {
                errorMessage = quantityType is null
                    ? "Quantity type must be provided."
                    : "Quantity type exceeds maximum allowed length.";
                return;
            }

            if (fromUnit is null || fromUnit.Length > MaxStringInputLength)
            {
                errorMessage = fromUnit is null
                    ? "Source unit must be provided."
                    : "Source unit exceeds maximum allowed length.";
                return;
            }

            if (toUnit is null || toUnit.Length > MaxStringInputLength)
            {
                errorMessage = toUnit is null
                    ? "Target unit must be provided."
                    : "Target unit exceeds maximum allowed length.";
                return;
            }

            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                errorMessage = "Value must be a finite number. NaN and Infinity are not supported.";
                return;
            }

            try
            {
                if (!TryGetQuantityInfo(quantityType, out var qInfo) || qInfo == null)
                {
                    errorMessage = $"Unknown quantity type: \"{Sanitize(quantityType)}\". Some available types: {AvailableQuantityTypesPreview}";
                    return;
                }

                if (!TryGetUnitInfo(qInfo, fromUnit, out var fromUnitInfo) || fromUnitInfo == null)
                {
                    errorMessage = $"Unknown source unit \"{Sanitize(fromUnit)}\" for quantity type \"{qInfo.Name}\". Available units: {GetAvailableUnitNames(qInfo)}";
                    return;
                }

                if (!TryGetUnitInfo(qInfo, toUnit, out var toUnitInfo) || toUnitInfo == null)
                {
                    errorMessage = $"Unknown target unit \"{Sanitize(toUnit)}\" for quantity type \"{qInfo.Name}\". Available units: {GetAvailableUnitNames(qInfo)}";
                    return;
                }

                IQuantity quantity = Quantity.From(value, fromUnitInfo.Value);
                convertedValue = quantity.As(toUnitInfo.Value);
                isSuccess = true;
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                errorMessage = $"Conversion error: {ex.Message}";
            }
        }

        /// <inheritdoc />
        public void ParseQuantity(
            string input,
            out double parsedValue, out string unitAbbreviation, out string quantityTypeName,
            out bool isSuccess, out string errorMessage)
        {
            parsedValue = 0;
            unitAbbreviation = string.Empty;
            quantityTypeName = string.Empty;
            isSuccess = false;
            errorMessage = string.Empty;

            if (input is null)
            {
                errorMessage = "Input must be provided.";
                return;
            }

            if (string.IsNullOrWhiteSpace(input))
            {
                errorMessage = "Input cannot be empty or whitespace.";
                return;
            }

            var trimmedInput = input.Trim();

            if (trimmedInput.Length > MaxStringInputLength)
            {
                errorMessage = "Input exceeds maximum allowed length.";
                return;
            }

            try
            {
                // Try parsing against each known quantity type until one succeeds
                foreach (var qInfo in CachedQuantityInfos)
                {
                    if (Quantity.TryParse(CultureInfo.InvariantCulture, qInfo.ValueType, trimmedInput, out var parsed) && parsed != null)
                    {
                        parsedValue = (double)parsed.Value;
                        unitAbbreviation = GetUnitAbbreviation(parsed.Unit);
                        quantityTypeName = parsed.QuantityInfo.Name;
                        isSuccess = true;
                        return;
                    }
                }

                errorMessage = $"Could not parse \"{Sanitize(input)}\" as a known quantity. Ensure the format is a number followed by a unit abbreviation (e.g. \"1.5 kg\", \"100 m\").";
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                errorMessage = $"Parse error: {ex.Message}";
            }
        }

        /// <inheritdoc />
        public void FormatQuantity(
            double value, string quantityType, string unit, int decimalPlaces,
            out string formattedString, out bool isSuccess, out string errorMessage)
        {
            formattedString = string.Empty;
            isSuccess = false;
            errorMessage = string.Empty;

            if (quantityType is null || quantityType.Length > MaxStringInputLength)
            {
                errorMessage = quantityType is null
                    ? "Quantity type must be provided."
                    : "Quantity type exceeds maximum allowed length.";
                return;
            }

            if (unit is null || unit.Length > MaxStringInputLength)
            {
                errorMessage = unit is null
                    ? "Unit must be provided."
                    : "Unit exceeds maximum allowed length.";
                return;
            }

            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                errorMessage = "Value must be a finite number. NaN and Infinity are not supported.";
                return;
            }

            if (decimalPlaces < 0 || decimalPlaces > MaxDecimalPlaces)
            {
                decimalPlaces = 2;
            }

            try
            {
                if (!TryGetQuantityInfo(quantityType, out var qInfo) || qInfo == null)
                {
                    errorMessage = $"Unknown quantity type: \"{Sanitize(quantityType)}\". Some available types: {AvailableQuantityTypesPreview}";
                    return;
                }

                if (!TryGetUnitInfo(qInfo, unit, out var unitInfo) || unitInfo == null)
                {
                    errorMessage = $"Unknown unit \"{Sanitize(unit)}\" for quantity type \"{qInfo.Name}\". Available units: {GetAvailableUnitNames(qInfo)}";
                    return;
                }

                IQuantity quantity = Quantity.From(value, unitInfo.Value);
                string format = $"F{decimalPlaces}";
                formattedString = quantity.ToString(format, CultureInfo.InvariantCulture);
                isSuccess = true;
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                errorMessage = $"Format error: {ex.Message}";
            }
        }

        /// <inheritdoc />
        public void GetSupportedUnits(
            string quantityType,
            out List<UnitInfo> units, out bool isSuccess, out string errorMessage)
        {
            units = new List<UnitInfo>();
            isSuccess = false;
            errorMessage = string.Empty;

            if (quantityType is null || quantityType.Length > MaxStringInputLength)
            {
                errorMessage = quantityType is null
                    ? "Quantity type must be provided."
                    : "Quantity type exceeds maximum allowed length.";
                return;
            }

            try
            {
                if (!TryGetQuantityInfo(quantityType, out var qInfo) || qInfo == null)
                {
                    errorMessage = $"Unknown quantity type: \"{Sanitize(quantityType)}\". Some available types: {AvailableQuantityTypesPreview}";
                    return;
                }

                if (CachedSupportedUnits.TryGetValue(qInfo.Name, out var cached))
                {
                    units = new List<UnitInfo>(cached);
                }
                else
                {
                    foreach (var ui in qInfo.UnitInfos)
                    {
                        units.Add(new UnitInfo
                        {
                            UnitName = ui.Name,
                            Abbreviation = GetUnitAbbreviation(ui.Value)
                        });
                    }
                }

                isSuccess = true;
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                errorMessage = $"Error retrieving units: {ex.Message}";
            }
        }

        /// <inheritdoc />
        public void GetSupportedQuantities(out List<QuantityTypeInfo> quantities)
        {
            quantities = new List<QuantityTypeInfo>(CachedSupportedQuantities);
        }
    }
}
