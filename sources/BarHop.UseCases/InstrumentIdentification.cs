namespace DustInTheWind.BarHop.UseCases;

/// <summary>
/// What <see cref="SymbolSteps.IdentifyInstrument"/> returns: the instrument the bars are taken to be of, which each use
/// case puts in its own outcome.
/// </summary>
/// <param name="Instrument">
/// The instrument the bars are of: the name of the symbol asked for, or, without one, that of the known symbol of the
/// instrument the data names, such as EURUSD, or, when no known symbol has it, the name the data gives it, or <c>null</c>
/// if the data does not name it.
/// </param>
/// <param name="PriceDecimals">
/// The number of decimals the prices of the instrument are written with, those of its known symbol, or <c>null</c> if it
/// is no known symbol, or there is no instrument.
/// </param>
/// <param name="OverriddenInstrument">
/// The instrument the data names, which the symbol asked for overrides: the name of its known symbol, or, when no known
/// symbol has it, the name the data gives it, or <c>null</c> when no symbol is asked for, or the data names none, or
/// names the one asked for.
/// </param>
internal sealed record InstrumentIdentification(string? Instrument, int? PriceDecimals, string? OverriddenInstrument);