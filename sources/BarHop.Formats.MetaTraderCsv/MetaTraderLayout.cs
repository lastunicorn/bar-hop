namespace DustInTheWind.BarHop.Formats.MetaTraderCsv;

/// <summary>
/// How a MetaTrader export lays out its lines, as its first line that is not blank shows it: the character between
/// their values, whether that line is a header, and the column of each field the export has.
/// </summary>
/// <param name="Delimiter">The character between the values of a line: a comma, a tab or a semicolon.</param>
/// <param name="HasHeader">Whether the first line that is not blank names the columns, rather than holding a bar.</param>
/// <param name="Columns">The position of the column of each field the export has.</param>
internal sealed record MetaTraderLayout(char Delimiter, bool HasHeader, IReadOnlyDictionary<MetaTraderField, int> Columns)
{
	/// <summary>
	/// The number of columns of an export without a header that leaves its last field ambiguous: MetaTrader writes the
	/// tick volume and either the real volume or the spread.
	/// </summary>
	private const int AmbiguousHeaderlessColumnCount = 8;

	/// <summary>
	/// The fields every line has.
	/// </summary>
	public static readonly MetaTraderField[] RequiredFields =
	[
		MetaTraderField.Date,
		MetaTraderField.Time,
		MetaTraderField.Open,
		MetaTraderField.High,
		MetaTraderField.Low,
		MetaTraderField.Close
	];

	/// <summary>
	/// The characters that may separate the values of a line, the first one winning a tie.
	/// </summary>
	private static readonly char[] Delimiters = [',', '\t', ';'];

	/// <summary>
	/// The fields of the columns of an export without a header, in the order MetaTrader writes them.
	/// </summary>
	private static readonly MetaTraderField[] HeaderlessFields =
	[
		.. RequiredFields,
		MetaTraderField.TickVolume,
		MetaTraderField.RealVolume,
		MetaTraderField.Spread
	];

	/// <summary>
	/// The field each name of a header stands for, as <see cref="NormalizeHeaderName"/> writes the name.
	/// </summary>
	private static readonly Dictionary<string, MetaTraderField> FieldsByHeaderName = new()
	{
		["date"] = MetaTraderField.Date,
		["time"] = MetaTraderField.Time,
		["open"] = MetaTraderField.Open,
		["o"] = MetaTraderField.Open,
		["high"] = MetaTraderField.High,
		["h"] = MetaTraderField.High,
		["low"] = MetaTraderField.Low,
		["l"] = MetaTraderField.Low,
		["close"] = MetaTraderField.Close,
		["c"] = MetaTraderField.Close,
		["tickvol"] = MetaTraderField.TickVolume,
		["tickvolume"] = MetaTraderField.TickVolume,
		["tick_volume"] = MetaTraderField.TickVolume,
		["vol"] = MetaTraderField.RealVolume,
		["volume"] = MetaTraderField.RealVolume,
		["realvolume"] = MetaTraderField.RealVolume,
		["real_volume"] = MetaTraderField.RealVolume,
		["spread"] = MetaTraderField.Spread
	};

	/// <summary>
	/// Tells whether a line is blank: nothing but white space and the characters that separate values.
	/// </summary>
	public static bool IsBlank(string line)
	{
		return line.All(x => char.IsWhiteSpace(x) || Delimiters.Contains(x));
	}

	/// <summary>
	/// Finds the layout of an export from its first line that is not blank, as <see cref="MetaTraderCsvReader"/>
	/// describes it.
	/// </summary>
	/// <param name="line">The first line of the export that is not blank.</param>
	/// <param name="eighthHeaderlessField">
	/// The field of the eighth column of an export without a header, or <c>null</c> when the caller cannot tell.
	/// </param>
	/// <param name="sourceName">The name of the export, for the messages.</param>
	/// <param name="lineNumber">The number of the line in the export, for the messages.</param>
	/// <exception cref="InvalidDataException">
	/// The header names no column for one of the <see cref="RequiredFields"/>, or a line without a header has fewer
	/// columns than them, or eight without <paramref name="eighthHeaderlessField"/>.
	/// </exception>
	public static MetaTraderLayout Detect(string line, MetaTraderField? eighthHeaderlessField, string sourceName, int lineNumber)
	{
		char delimiter = DetectDelimiter(line);
		string[] values = SplitLine(line, delimiter);

		return LooksLikeHeader(values)
			? new MetaTraderLayout(delimiter, true, FindColumnsByName(values, sourceName, lineNumber))
			: new MetaTraderLayout(delimiter, false, FindColumnsByPosition(values.Length, eighthHeaderlessField, sourceName, lineNumber));
	}

	/// <summary>
	/// Finds the character that splits a line into the most values, the first of the <see cref="Delimiters"/> when
	/// several do.
	/// </summary>
	private static char DetectDelimiter(string line)
	{
		return Delimiters.MaxBy(x => line.AsSpan().Count(x));
	}

	private static string[] SplitLine(string line, char delimiter)
	{
		return line.Split(delimiter)
			.Select(x => x.Trim())
			.ToArray();
	}

	private static bool LooksLikeHeader(string[] values)
	{
		string firstValue = values[0];
		return firstValue.StartsWith('<') || NormalizeHeaderName(firstValue) is "date" or "datetime";
	}

	private static string NormalizeHeaderName(string name)
	{
		return name.Trim('<', '>')
			.Replace(" ", string.Empty)
			.ToLowerInvariant();
	}

	private static Dictionary<MetaTraderField, int> FindColumnsByName(string[] names, string sourceName, int lineNumber)
	{
		Dictionary<MetaTraderField, int> columns = [];

		for (int index = 0; index < names.Length; index++)
		{
			if (FieldsByHeaderName.TryGetValue(NormalizeHeaderName(names[index]), out MetaTraderField field))
				columns.TryAdd(field, index);
		}

		string[] missingFields = RequiredFields
			.Where(x => !columns.ContainsKey(x))
			.Select(x => x.GetName())
			.ToArray();

		if (missingFields.Length > 0)
		{
			throw new InvalidDataException($"{sourceName}, line {lineNumber}: the header names no column for the "
				+ $"{string.Join(", ", missingFields)}.");
		}

		return columns;
	}

	private static Dictionary<MetaTraderField, int> FindColumnsByPosition(int columnCount, MetaTraderField? eighthHeaderlessField,
		string sourceName, int lineNumber)
	{
		if (columnCount < RequiredFields.Length)
		{
			throw new InvalidDataException($"{sourceName}, line {lineNumber}: {columnCount} columns, without a header, "
				+ $"where an export has at least {RequiredFields.Length}: the {string.Join(", ", RequiredFields.Select(x => x.GetName()))}.");
		}

		IEnumerable<MetaTraderField> fields = HeaderlessFields.Take(columnCount);

		if (columnCount == AmbiguousHeaderlessColumnCount)
		{
			if (eighthHeaderlessField is null)
			{
				throw new InvalidDataException($"{sourceName}, line {lineNumber}: {columnCount} columns, without a header, "
					+ "so the last one may be the real volume or the spread.");
			}

			fields = [.. HeaderlessFields.Take(columnCount - 1), eighthHeaderlessField.Value];
		}

		return fields
			.Select((field, index) => (field, index))
			.ToDictionary(x => x.field, x => x.index);
	}

	/// <summary>
	/// Splits a line into its values, without the white space around them.
	/// </summary>
	public string[] SplitLine(string line)
	{
		return SplitLine(line, Delimiter);
	}

	/// <summary>
	/// Gives the value a line holds for a field, or an empty string when the export has no column for it or the line
	/// ends before it.
	/// </summary>
	/// <param name="values">The values of the line, as <see cref="SplitLine(string)"/> gives them.</param>
	/// <param name="field">The field.</param>
	public string GetValue(string[] values, MetaTraderField field)
	{
		return Columns.TryGetValue(field, out int index) && index < values.Length
			? values[index]
			: string.Empty;
	}
}