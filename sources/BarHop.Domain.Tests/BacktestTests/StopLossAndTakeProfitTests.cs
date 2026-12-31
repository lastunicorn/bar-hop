using DustInTheWind.BarHop.Domain.Strategies;

namespace DustInTheWind.BarHop.Domain.Tests.BacktestTests;

/// <summary>
/// The tests of how a <see cref="Backtest"/> closes the positions whose stop loss or take profit a bar reaches, and
/// skips those whose fill would be past one of them.
/// </summary>
public sealed class StopLossAndTakeProfitTests
{
	private static readonly Bar Bar0 = TestBar.At(0, 1.1000m, 1.1005m, 1.0995m, 1.1000m);

	[Fact]
	public void ClosesALongAtItsTakeProfitAtTheTimeOfALaterBarWhoseHighReachesIt()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, new PositionOpening(Side.Long, stopLoss: 1.0980m, takeProfit: 1.1020m));
		Backtest backtest = new(strategy);

		backtest.Process([
			Bar0,
			TestBar.At(1, 1.1000m, 1.1010m, 1.0990m, 1.1008m),
			TestBar.At(2, 1.1008m, 1.1025m, 1.1005m, 1.1015m),
			TestBar.At(3, 1.1015m, 1.1030m, 1.1010m, 1.1020m)
		]);

		Position position = Assert.Single(backtest.Positions);
		Assert.Equal(PositionOutcome.TakeProfitHit, position.Outcome);
		Assert.Equal(TestBar.Time(2), position.CloseTime);
		Assert.Equal(1.1020m, position.ClosePrice);
		Assert.Equal(0.0020m, position.Profit);
	}

	[Fact]
	public void ClosesALongAtItsStopLossWhenTheLowOfTheBarItIsOpenedOnReachesIt()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, new PositionOpening(Side.Long, stopLoss: 1.0990m, takeProfit: 1.1050m));
		Backtest backtest = new(strategy);

		backtest.Process([Bar0, TestBar.At(1, 1.1000m, 1.1005m, 1.0985m, 1.0990m)]);

		Position position = Assert.Single(backtest.Positions);
		Assert.Equal(PositionOutcome.StopLossHit, position.Outcome);
		Assert.Equal(TestBar.Time(1), position.CloseTime);
		Assert.Equal(1.0990m, position.ClosePrice);
		Assert.Equal(-0.0010m, position.Profit);
	}

	[Fact]
	public void ClosesALongAtItsStopLossWhenABarOpensPastIt()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, new PositionOpening(Side.Long, stopLoss: 1.0990m));
		Backtest backtest = new(strategy);

		backtest.Process([
			Bar0,
			TestBar.At(1, 1.1000m, 1.1005m, 1.0995m, 1.1000m),
			TestBar.At(2, 1.0980m, 1.0985m, 1.0970m, 1.0975m)
		]);

		// The fill is the level, as in the Python version, rather than the open of the bar, below it.
		Position position = Assert.Single(backtest.Positions);
		Assert.Equal(PositionOutcome.StopLossHit, position.Outcome);
		Assert.Equal(TestBar.Time(2), position.CloseTime);
		Assert.Equal(1.0990m, position.ClosePrice);
	}

	[Fact]
	public void ClosesAShortAtItsTakeProfitWhenTheLowOfABarReachesIt()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, new PositionOpening(Side.Short, stopLoss: 1.1020m, takeProfit: 1.0980m));
		Backtest backtest = new(strategy);

		backtest.Process([Bar0, TestBar.At(1, 1.1000m, 1.1005m, 1.0975m, 1.0985m)]);

		Position position = Assert.Single(backtest.Positions);
		Assert.Equal(PositionOutcome.TakeProfitHit, position.Outcome);
		Assert.Equal(1.0980m, position.ClosePrice);
		Assert.Equal(0.0020m, position.Profit);
	}

	[Fact]
	public void ClosesAShortAtItsStopLossWhenTheHighOfABarReachesIt()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, new PositionOpening(Side.Short, stopLoss: 1.1020m, takeProfit: 1.0980m));
		Backtest backtest = new(strategy);

		backtest.Process([Bar0, TestBar.At(1, 1.1000m, 1.1025m, 1.0995m, 1.1010m)]);

		Position position = Assert.Single(backtest.Positions);
		Assert.Equal(PositionOutcome.StopLossHit, position.Outcome);
		Assert.Equal(1.1020m, position.ClosePrice);
		Assert.Equal(-0.0020m, position.Profit);
	}

	[Fact]
	public void ClosesAPositionWhenABarReachesItsLevelExactly()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, new PositionOpening(Side.Long, takeProfit: 1.1010m));
		Backtest backtest = new(strategy);

		backtest.Process([Bar0, TestBar.At(1, 1.1000m, 1.1010m, 1.0995m, 1.1005m)]);

		Position position = Assert.Single(backtest.Positions);
		Assert.Equal(PositionOutcome.TakeProfitHit, position.Outcome);
		Assert.Equal(1.1010m, position.ClosePrice);
	}

	[Fact]
	public void KeepsOpenAPositionWhoseLevelsNoBarReaches()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, new PositionOpening(Side.Long, stopLoss: 1.0950m, takeProfit: 1.1050m));
		Backtest backtest = new(strategy);

		backtest.Process([Bar0, TestBar.At(1, 1.1000m, 1.1010m, 1.0990m, 1.1005m)]);

		Position position = Assert.Single(backtest.Positions);
		Assert.False(position.IsClosed);
		Assert.Equal(1.0950m, position.StopLoss);
		Assert.Equal(1.1050m, position.TakeProfit);
	}

	[Fact]
	public void ClosesAPositionWhoseLevelsNoBarReachesAtTheCloseOfTheLastBarAsEndOfData()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, new PositionOpening(Side.Short, stopLoss: 1.1050m));
		Backtest backtest = new(strategy);

		backtest.Process([Bar0, TestBar.At(1, 1.1000m, 1.1010m, 1.0990m, 1.1005m)]);
		backtest.CloseAllPositions();

		Position position = Assert.Single(backtest.Positions);
		Assert.Equal(PositionOutcome.EndOfData, position.Outcome);
		Assert.Equal(1.1005m, position.ClosePrice);
	}

	[Fact]
	public void ClosesAPositionAtItsTimeLimitBeforeABarReachesALevel()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, new PositionOpening(Side.Long, closeAfterBars: 2, stopLoss: 1.0950m, takeProfit: 1.1050m));
		Backtest backtest = new(strategy);

		backtest.Process([
			Bar0,
			TestBar.At(1, 1.1000m, 1.1010m, 1.0990m, 1.1005m),
			TestBar.At(2, 1.1005m, 1.1015m, 1.0995m, 1.1010m),
			TestBar.At(3, 1.1010m, 1.1060m, 1.1005m, 1.1055m)
		]);

		Position position = Assert.Single(backtest.Positions);
		Assert.Equal(PositionOutcome.TimeLimitReached, position.Outcome);
		Assert.Equal(TestBar.Time(3), position.CloseTime);
		Assert.Equal(1.1010m, position.ClosePrice);
	}

	[Fact]
	public void ClosesAPositionTheStrategyAsksToCloseAtTheOpenOfABarReachingALevel()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, new PositionOpening(Side.Long, takeProfit: 1.1050m))
			.CloseAllAfterBar(1);
		Backtest backtest = new(strategy);

		backtest.Process([
			Bar0,
			TestBar.At(1, 1.1000m, 1.1010m, 1.0990m, 1.1005m),
			TestBar.At(2, 1.1005m, 1.1060m, 1.1000m, 1.1055m)
		]);

		Position position = Assert.Single(backtest.Positions);
		Assert.Equal(PositionOutcome.ClosedByStrategy, position.Outcome);
		Assert.Equal(1.1005m, position.ClosePrice);
	}

	[Fact]
	public void DoesNotGiveTheStrategyAPositionClosedAtALevel()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, new PositionOpening(Side.Long, takeProfit: 1.1010m))
			.OpenAfterBar(0, new PositionOpening(Side.Long));
		Backtest backtest = new(strategy);

		backtest.Process([Bar0, TestBar.At(1, 1.1000m, 1.1015m, 1.0995m, 1.1010m)]);

		Position positionWithoutLevels = backtest.Positions[1];
		Assert.Equal([positionWithoutLevels], strategy.OpenPositionsGiven[1]);
	}

	[Fact]
	public void DoesNotOpenAPositionWhenTheOpenOfTheBarIsPastItsStopLoss()
	{
		PositionOpening opening = new(Side.Long, stopLoss: 1.0990m, takeProfit: 1.1050m);
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, opening);
		Backtest backtest = new(strategy);

		backtest.Process([Bar0, TestBar.At(1, 1.0985m, 1.0995m, 1.0980m, 1.0990m)]);

		Assert.Empty(backtest.Positions);
		Assert.Equal([new SkippedOpening(opening, TestBar.Time(1), 1.0985m)], backtest.SkippedOpenings);
	}

	[Fact]
	public void DoesNotOpenAShortWhenTheOpenOfTheBarIsPastItsTakeProfit()
	{
		PositionOpening opening = new(Side.Short, takeProfit: 1.0990m);
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, opening);
		Backtest backtest = new(strategy);

		backtest.Process([Bar0, TestBar.At(1, 1.0985m, 1.0995m, 1.0980m, 1.0990m)]);

		Assert.Empty(backtest.Positions);
		Assert.Equal([new SkippedOpening(opening, TestBar.Time(1), 1.0985m)], backtest.SkippedOpenings);
	}

	[Fact]
	public void DoesNotOpenAPositionWhenTheOpenOfTheBarIsAtOneOfItsLevels()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, new PositionOpening(Side.Long, takeProfit: 1.1000m));
		Backtest backtest = new(strategy);

		backtest.Process([Bar0, TestBar.At(1, 1.1000m, 1.1005m, 1.0995m, 1.1000m)]);

		Assert.Empty(backtest.Positions);
		Assert.Single(backtest.SkippedOpenings);
	}

	[Fact]
	public void OpensTheOtherPositionsAskedForAfterTheSameBarAsOneNotOpened()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, new PositionOpening(Side.Long, stopLoss: 1.0990m))
			.OpenAfterBar(0, new PositionOpening(Side.Short, stopLoss: 1.0990m));
		Backtest backtest = new(strategy);

		backtest.Process([Bar0, TestBar.At(1, 1.0985m, 1.0989m, 1.0980m, 1.0985m)]);

		Position position = Assert.Single(backtest.Positions);
		Assert.Equal(Side.Short, position.Side);
		Assert.Single(backtest.SkippedOpenings);
	}
}