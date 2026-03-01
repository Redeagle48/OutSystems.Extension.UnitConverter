# UnitConverter

An OutSystems Developer Cloud (ODC) External Library providing comprehensive unit conversion, parsing, and formatting capabilities. Built on [UnitsNet](https://github.com/angularsen/UnitsNet), it supports 100+ quantity types (Length, Mass, Temperature, Speed, etc.) and thousands of unit conversions.

## Structures

### UnitInfo

Represents a unit with its name and display abbreviation.

| Field | Type | Description |
|-------|------|-------------|
| UnitName | Text | The programmatic name of the unit (e.g. "Meter", "Kilogram"). Use this value in ConvertUnit and FormatQuantity. |
| Abbreviation | Text | The display abbreviation of the unit (e.g. "m", "kg", "degC"). |

### QuantityTypeInfo

Represents a supported quantity type name.

| Field | Type | Description |
|-------|------|-------------|
| QuantityType | Text | The name of the quantity type (e.g. "Length", "Mass"). Use this value in ConvertUnit, FormatQuantity, and GetSupportedUnits. |

## Actions

### ConvertUnit

Converts a numeric value from one unit to another within the same quantity type (e.g. Length: Meter to Foot).

| Direction | Parameter | Type | Description |
|-----------|-----------|------|-------------|
| Input | value | Decimal | The numeric value to convert. |
| Input | quantityType | Text | The quantity type name (e.g. "Length", "Mass", "Temperature"). |
| Input | fromUnit | Text | The source unit name (e.g. "Meter", "Kilogram", "DegreeCelsius"). |
| Input | toUnit | Text | The target unit name (e.g. "Foot", "Pound", "DegreeFahrenheit"). |
| Output | convertedValue | Decimal | The converted numeric value in the target unit. |
| Output | isSuccess | Boolean | True if the conversion was successful. |
| Output | errorMessage | Text | Error message if the conversion failed; empty on success. |

### ParseQuantity

Parses a human-readable quantity string (e.g. "1.5 kg") into its value, unit abbreviation, and quantity type.

| Direction | Parameter | Type | Description |
|-----------|-----------|------|-------------|
| Input | input | Text | The quantity string to parse (e.g. "1.5 kg", "100 m"). |
| Output | parsedValue | Decimal | The parsed numeric value. |
| Output | unitAbbreviation | Text | The abbreviation of the parsed unit. |
| Output | quantityTypeName | Text | The name of the quantity type that was detected. |
| Output | isSuccess | Boolean | True if parsing was successful. |
| Output | errorMessage | Text | Error message if parsing failed; empty on success. |

### FormatQuantity

Formats a numeric value with its unit as a display string (e.g. "1.50 m") with configurable decimal places.

| Direction | Parameter | Type | Description |
|-----------|-----------|------|-------------|
| Input | value | Decimal | The numeric value. |
| Input | quantityType | Text | The quantity type name (e.g. "Length", "Mass"). |
| Input | unit | Text | The unit name (e.g. "Meter", "Kilogram"). |
| Input | decimalPlaces | Integer | Number of decimal places (0–15). Values outside this range default to 2. |
| Output | formattedString | Text | The formatted quantity string (e.g. "1.50 m"). |
| Output | isSuccess | Boolean | True if formatting was successful. |
| Output | errorMessage | Text | Error message if formatting failed; empty on success. |

### GetSupportedUnits

Returns all available units for a given quantity type (e.g. "Length" returns Meter, Foot, Inch, etc.).

| Direction | Parameter | Type | Description |
|-----------|-----------|------|-------------|
| Input | quantityType | Text | The quantity type name (e.g. "Length", "Mass", "Temperature"). |
| Output | units | UnitInfo List | List of supported units with their names and abbreviations. |
| Output | isSuccess | Boolean | True if the quantity type was found. |
| Output | errorMessage | Text | Error message if the quantity type was not found; empty on success. |

### GetSupportedQuantities

Returns all available quantity type names (100+ types including Length, Mass, Temperature, Speed, etc.).

| Direction | Parameter | Type | Description |
|-----------|-----------|------|-------------|
| Output | quantities | QuantityTypeInfo List | List of all supported quantity type names. |

## Usage Notes

- Use `GetSupportedQuantities` to discover all available quantity types, then `GetSupportedUnits` to list units for a specific type.
- The `quantityType`, `fromUnit`, `toUnit`, and `unit` parameters are case-insensitive.
- All actions that can fail include `isSuccess` and `errorMessage` output parameters for structured error handling.
- `ConvertUnit` works across thousands of unit combinations -- for example, convert Length (Meter to Mile), Mass (Kilogram to Ounce), Temperature (DegreeCelsius to DegreeFahrenheit), and many more.
- `ParseQuantity` accepts standard unit abbreviations like "kg", "m", "km", "lb", etc.
- `FormatQuantity` uses InvariantCulture formatting with a period as the decimal separator.
- String inputs (`quantityType`, unit names, parse input) are limited to 1,000 characters.
- `ConvertUnit` and `FormatQuantity` reject `NaN` and `Infinity` values.

## Technical Details

- **Library:** UnitsNet v5.75.0
- **Target:** .NET 8.0, linux-x64 (framework-dependent)
- **ODC SDK:** OutSystems.ExternalLibraries.SDK v1.5.0
- **License:** BSD-3-Clause
