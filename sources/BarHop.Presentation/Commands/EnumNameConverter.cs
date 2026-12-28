using System.Globalization;
using DustInTheWind.ConsoleTools.Commando.Conversion;

namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// Converts the value of an enum parameter from the name of one of the enum's values, case ignored, as Commando's own
/// conversion does, refusing what that conversion accepts besides: a number, even one that is no value of the enum, and
/// names separated by commas, which it combines as flags. An empty value is <c>null</c> for a nullable enum, as Commando
/// gives it. A value refused is a usage error, which Commando reports naming the parameter.
/// </summary>
internal sealed class EnumNameConverter : IValueConverter
{
	/// <summary>
	/// Converts the name of a value of the enum, or of the enum a nullable type wraps.
	/// </summary>
	/// <exception cref="FormatException">The value is the name of no value of the enum.</exception>
	public object? Convert(string value, Type type, CultureInfo culture)
	{
		Type? underlyingType = Nullable.GetUnderlyingType(type);

		if (underlyingType is not null && value.Length == 0)
			return null;

		Type enumType = underlyingType ?? type;
		string? name = Enum.GetNames(enumType)
			.FirstOrDefault(x => string.Equals(x, value, StringComparison.OrdinalIgnoreCase));

		if (name is null)
			throw new FormatException($"'{value}' is the name of no value of {enumType.Name}.");

		return Enum.Parse(enumType, name);
	}
}