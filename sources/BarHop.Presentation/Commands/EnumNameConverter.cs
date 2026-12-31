using System.Globalization;
using System.Text;
using DustInTheWind.ConsoleTools.Commando.Conversion;

namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// Converts the value of an enum parameter from the name of one of the enum's values, case ignored, as Commando's own
/// conversion does, or from that name in kebab case, its words in lower case separated by hyphens, as <c>assume-sl</c>
/// for <c>AssumeSl</c>, case ignored too, refusing what that conversion accepts besides: a number, even one that is no
/// value of the enum, and names separated by commas, which it combines as flags. An empty value is <c>null</c> for a
/// nullable enum, as Commando gives it. A value refused is a usage error, which Commando reports naming the parameter.
/// </summary>
internal sealed class EnumNameConverter : IValueConverter
{
	/// <summary>
	/// Converts the name of a value of the enum, or of the enum a nullable type wraps, or that name in kebab case.
	/// </summary>
	/// <exception cref="FormatException">The value is the name of no value of the enum, in either form.</exception>
	public object? Convert(string value, Type type, CultureInfo culture)
	{
		Type? underlyingType = Nullable.GetUnderlyingType(type);

		if (underlyingType is not null && value.Length == 0)
			return null;

		Type enumType = underlyingType ?? type;
		string? name = Enum.GetNames(enumType)
			.FirstOrDefault(x => string.Equals(x, value, StringComparison.OrdinalIgnoreCase)
				|| string.Equals(ToKebabCase(x), value, StringComparison.OrdinalIgnoreCase));

		if (name is null)
			throw new FormatException($"'{value}' is the name of no value of {enumType.Name}.");

		return Enum.Parse(enumType, name);
	}

	/// <summary>
	/// Writes a name in kebab case: its words, each one starting with a capital letter, in lower case, separated by
	/// hyphens.
	/// </summary>
	private static string ToKebabCase(string name)
	{
		StringBuilder kebabCase = new();

		foreach (char character in name)
		{
			if (char.IsUpper(character) && kebabCase.Length > 0)
				kebabCase.Append('-');

			kebabCase.Append(char.ToLowerInvariant(character));
		}

		return kebabCase.ToString();
	}
}