using DustInTheWind.BarHop.Domain.Strategies;

namespace DustInTheWind.BarHop.Domain.Tests.BacktestTests;

/// <summary>
/// The tests of how a <see cref="Backtest"/> carries out the decisions of its strategy, and closes the positions whose
/// time limit is reached, or that are still open after the last bar.
/// </summary>
public sealed class DecisionTests
{
	private static readonly Bar Bar0 = TestBar.At(0, 1.1000m, 1.1005m, 1.0995m, 1.1002m);

	private static readonly Bar Bar1 = TestBar.At(1, 1.1002m, 1.1008m, 1.0998m, 1.1004m);

	private static readonly Bar Bar2 = TestBar.At(2, 1.1004m, 1.1010m, 1.1000m, 1.1006m);

	private static readonly Bar Bar3 = TestBar.At(3, 1.1006m, 1.1012m, 1.1002m, 1.1008m);

	[Fact]
	public void OpensAPositionAtTheOpenOfTheBarAfterTheOneTheStrategyAsksForItAfter()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(1, new PositionOpening(Side.Short));
		Backtest backtest = new(strategy);

		backtest.Process([Bar0, Bar1, Bar2, Bar3]);

		Position position = Assert.Single(backtest.Positions);
		Assert.Equal(Side.Short, position.Side);
		Assert.Equal(Bar2.Time, position.OpenTime);
		Assert.Equal(Bar2.Open, position.OpenPrice);
		Assert.False(position.IsClosed);
	}

	[Fact]
	public void ClosesAPositionTheStrategyAsksToCloseAtTheOpenOfTheNextBarAsClosedByStrategy()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, new PositionOpening(Side.Long))
			.CloseAllAfterBar(2);
		Backtest backtest = new(strategy);

		backtest.Process([Bar0, Bar1, Bar2, Bar3]);

		Position position = Assert.Single(backtest.Positions);
		Assert.Equal(PositionOutcome.ClosedByStrategy, position.Outcome);
		Assert.Equal(Bar3.Time, position.CloseTime);
		Assert.Equal(Bar3.Open, position.ClosePrice);
	}

	[Fact]
	public void ClosesAPositionAtTheOpenOfTheBarItsTimeLimitIsReachedAtAsTimeLimitReached()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, new PositionOpening(Side.Long, closeAfterBars: 2));
		Backtest backtest = new(strategy);

		backtest.Process([Bar0, Bar1, Bar2, Bar3]);

		// Opened on Bar1, and closed two bars later, at the open of Bar3.
		Position position = Assert.Single(backtest.Positions);
		Assert.Equal(PositionOutcome.TimeLimitReached, position.Outcome);
		Assert.Equal(Bar3.Time, position.CloseTime);
		Assert.Equal(Bar3.Open, position.ClosePrice);
	}

	[Fact]
	public void ClosesThePositionsStillOpenAtTheCloseOfTheLastBarAsEndOfData()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, new PositionOpening(Side.Long))
			.OpenAfterBar(1, new PositionOpening(Side.Short, closeAfterBars: 5));
		Backtest backtest = new(strategy);

		backtest.Process([Bar0, Bar1, Bar2, Bar3]);
		backtest.CloseAllPositions();

		Assert.All(backtest.Positions, x => Assert.Equal(PositionOutcome.EndOfData, x.Outcome));
		Assert.All(backtest.Positions, x => Assert.Equal(Bar3.Time, x.CloseTime));
		Assert.All(backtest.Positions, x => Assert.Equal(Bar3.Close, x.ClosePrice));
	}

	[Fact]
	public void DropsWhatTheStrategyDecidedAfterTheLastBarWhenClosingThePositions()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(1, new PositionOpening(Side.Long));
		Backtest backtest = new(strategy);

		backtest.Process([Bar0, Bar1]);
		backtest.CloseAllPositions();
		backtest.Process([Bar2]);

		Assert.Empty(backtest.Positions);
	}

	[Fact]
	public void CarriesOutWhatTheStrategyDecidedAfterTheLastBarOfACallAtTheFirstBarOfTheNextCall()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(1, new PositionOpening(Side.Long, closeAfterBars: 1));
		Backtest backtest = new(strategy);

		backtest.Process([Bar0, Bar1]);
		backtest.Process([Bar2, Bar3]);

		Position position = Assert.Single(backtest.Positions);
		Assert.Equal(Bar2.Time, position.OpenTime);
		Assert.Equal(Bar3.Time, position.CloseTime);
		Assert.Equal(PositionOutcome.TimeLimitReached, position.Outcome);
	}

	[Fact]
	public void GivesTheStrategyThePositionsOpenAfterEachBar()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, new PositionOpening(Side.Long, closeAfterBars: 2));
		Backtest backtest = new(strategy);

		backtest.Process([Bar0, Bar1, Bar2, Bar3]);

		Position position = Assert.Single(backtest.Positions);
		Assert.Equal<IReadOnlyList<Position>>([[], [position], [position], []], strategy.OpenPositionsGiven);
	}
}