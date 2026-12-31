using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using DustInTheWind.BarHop.Domain;
using DustInTheWind.BarHop.Domain.Sessions;
using DustInTheWind.BarHop.Domain.Symbols;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.UseCases.ListSessionBars;

/// <summary>
/// Lists the known trading sessions in the historical bars, read with the <see cref="IBarStore"/> of their format: each
/// period of a session holding bars, with the open, high, low and close of its bars, all of them or those starting
/// within a time interval.
/// </summary>
public sealed class ListSessionBarsUseCase(BarStoreCatalog barStoreCatalog)
{
	/// <summary>
	/// Lists the sessions named in the input, or every known session when it names none, in the bars of the historical
	/// data at the location given in the input, read with the bar store of the format named in the input, on the clock
	/// of the time zone named in the input, if any: the periods starting within the interval the input bounds, each one
	/// made of all its bars, even those after the end time, taken to be of the symbol named in the input, if any,
	/// whatever the instrument the data names, and quoted in the tick given in the input, if any, whatever the one the
	/// data reports, or, without one, in the one the data reports, if any, whose decimals the prices are written with.
	/// </summary>
	public ListSessionBarsResult Execute(ListSessionBarsInput input)
	{
		switch (SessionSteps.SelectSessions(input.SessionNames))
		{
			case SelectSessionsResult.SuccessResult success:
				return ListSessionBars(success.Sessions, input);

			case SelectSessionsResult.SessionNotFoundResult sessionNotFound:
				return ListSessionBarsResult.SessionNotFound(sessionNotFound.UnknownSessionNames, sessionNotFound.KnownSessionNames);

			default:
				throw new UnreachableException();
		}
	}

	private ListSessionBarsResult ListSessionBars(IReadOnlyList<TradingSession> sessions, ListSessionBarsInput input)
	{
		if (!FindSymbol(input, out Symbol? symbol, out ListSessionBarsResult? result))
			return result;

		if (!FindStore(input, out IBarStore? barStore, out result))
			return result;

		if (!FindConventions(input, out DataConventions? conventions, out result))
			return result;

		if (input.StartTime >= input.EndTime)
			return ListSessionBarsResult.InvalidTimeInterval();

		TimeInterval interval = CreateInterval(sessions, input.StartTime, input.EndTime);

		switch (barStore.GetBars(input.DataLocation, interval, conventions))
		{
			case BarsResult.SuccessResult success:
				IEnumerable<Bar> bars = success.Bars
					.Select(x => new Bar(x.Time, x.Open, x.High, x.Low, x.Close, x.TickVolume, x.RealVolume, x.Spread));

				List<SessionBarRow> rows = SessionBar.Aggregate(sessions, bars)
					.Where(x => StartsWithin(x.Period, input.StartTime, input.EndTime))
					.Select(x => ToSessionBarRow(x))
					.ToList();

				List<string> sessionNames = sessions
					.Select(x => x.Name)
					.ToList();

				InstrumentIdentification instrument = SymbolSteps.IdentifyInstrument(symbol, success.Instrument);
				TickSizeIdentification tickSize = TickSizeSteps.IdentifyTickSize(conventions.TickSize, success.TickSize);
				int? priceDecimals = TickSizeSteps.GetPriceDecimals(tickSize.TickSize);

				return ListSessionBarsResult.Success(instrument.Instrument, instrument.IsKnownSymbol,
					instrument.OverriddenInstrument, priceDecimals, tickSize.OverriddenTickSize, sessionNames, rows);

			case BarsResult.NotReadResult notRead:
				return ListSessionBarsResult.BarsNotRead(BarSteps.ToBarsNotReadReason(notRead.Reason));

			default:
				throw new UnreachableException();
		}
	}

	private static bool FindSymbol(ListSessionBarsInput input, out Symbol? symbol,
		[NotNullWhen(false)] out ListSessionBarsResult? result)
	{
		switch (SymbolSteps.FindSymbol(input.SymbolName))
		{
			case FindSymbolResult.SuccessResult success:
				symbol = success.Symbol;
				result = null;
				return true;

			case FindSymbolResult.SymbolNotFoundResult symbolNotFound:
				symbol = null;
				result = ListSessionBarsResult.SymbolNotFound(symbolNotFound.UnknownSymbolName, symbolNotFound.KnownSymbolNames);
				return false;

			default:
				throw new UnreachableException();
		}
	}

	private bool FindStore(ListSessionBarsInput input, [NotNullWhen(true)] out IBarStore? barStore,
		[NotNullWhen(false)] out ListSessionBarsResult? result)
	{
		switch (BarStoreSteps.FindStore(barStoreCatalog, input.DataFormat))
		{
			case FindStoreResult.SuccessResult success:
				barStore = success.BarStore;
				result = null;
				return true;

			case FindStoreResult.FormatNotFoundResult formatNotFound:
				barStore = null;
				result = ListSessionBarsResult.FormatNotFound(formatNotFound.UnknownFormat, formatNotFound.KnownFormats);
				return false;

			default:
				throw new UnreachableException();
		}
	}

	private static bool FindConventions(ListSessionBarsInput input, [NotNullWhen(true)] out DataConventions? conventions,
		[NotNullWhen(false)] out ListSessionBarsResult? result)
	{
		switch (ConventionsSteps.FindConventions(input.DataTimeZone, input.TickSize))
		{
			case FindConventionsResult.SuccessResult success:
				conventions = success.Conventions;
				result = null;
				return true;

			case FindConventionsResult.TimeZoneNotFoundResult timeZoneNotFound:
				conventions = null;
				result = ListSessionBarsResult.TimeZoneNotFound(timeZoneNotFound.TimeZone);
				return false;

			case FindConventionsResult.InvalidTickSizeResult:
				conventions = null;
				result = ListSessionBarsResult.InvalidTickSize();
				return false;

			default:
				throw new UnreachableException();
		}
	}

	/// <summary>
	/// The interval to ask the bars for: from the start time to the end time or, when it is later, to the end of the last
	/// period of a session starting before the end time, so that each period starting within the interval asked for gets
	/// all its bars.
	/// </summary>
	private static TimeInterval CreateInterval(IReadOnlyList<TradingSession> sessions, DateTime? startTime, DateTime? endTime)
	{
		if (endTime is null)
			return new TimeInterval(startTime, null);

		DateTime end = sessions
			.Select(x => x.GetLastPeriodStartingBefore(endTime.Value).End)
			.Append(endTime.Value)
			.Max();

		return new TimeInterval(startTime, end);
	}

	private static bool StartsWithin(TradingSessionPeriod period, DateTime? startTime, DateTime? endTime)
	{
		return (startTime is null || period.Start >= startTime) && (endTime is null || period.Start < endTime);
	}

	private static SessionBarRow ToSessionBarRow(SessionBar sessionBar)
	{
		TradingSessionPeriod period = sessionBar.Period;

		return new SessionBarRow(period.Session.Name, period.Start, period.End, sessionBar.Open, sessionBar.High,
			sessionBar.Low, sessionBar.Close, sessionBar.BarCount);
	}
}