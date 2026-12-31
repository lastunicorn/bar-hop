using DustInTheWind.BarHop.Domain.Strategies;

namespace DustInTheWind.BarHop.Domain.Tests.BacktestTests;

/// <summary>
/// The tests of how a <see cref="Backtest"/> settles a position when one bar reaches both its stop loss and its take
/// profit, by its <see cref="AmbiguityPolicy"/>.
/// </summary>
public sealed class AmbiguityTests
{
	private static readonly Bar Bar0 = TestBar.At(0, 1.1000m, 1.1005m, 1.0995m, 1.1000m);

	private static readonly Bar Bar1 = TestBar.At(1, 1.1000m, 1.1005m, 1.0995m, 1.1002m);

	/// <summary>
	/// A bar reaching both the stop loss and the take profit of <see cref="LongOpening"/>.
	/// </summary>
	private static readonly Bar BarReachingBothLevels = TestBar.At(2, 1.1002m, 1.1030m, 1.0970m, 1.1000m);

	private static readonly PositionOpening LongOpening = new(Side.Long, stopLoss: 1.0980m, takeProfit: 1.1020m);

	[Fact]
	public void ClosesAPositionAsAmbiguousAtNoPriceByDefaultWhenABarReachesBothItsLevels()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, LongOpening);
		Backtest backtest = new(strategy);

		backtest.Process([Bar0, Bar1, BarReachingBothLevels]);

		Position position = Assert.Single(backtest.Positions);
		Assert.Equal(PositionOutcome.Ambiguous, position.Outcome);
		Assert.Equal(BarReachingBothLevels.Time, position.CloseTime);
		Assert.Null(position.ClosePrice);
		Assert.Null(position.Profit);
	}

	[Fact]
	public void ClosesAPositionAtItsStopLossWhenABarReachesBothItsLevelsAssumingTheStopLoss()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, LongOpening);
		Backtest backtest = new(strategy, AmbiguityPolicy.AssumeStopLoss);

		backtest.Process([Bar0, Bar1, BarReachingBothLevels]);

		Position position = Assert.Single(backtest.Positions);
		Assert.Equal(PositionOutcome.StopLossHit, position.Outcome);
		Assert.Equal(BarReachingBothLevels.Time, position.CloseTime);
		Assert.Equal(1.0980m, position.ClosePrice);
	}

	[Fact]
	public void ClosesAPositionAtItsTakeProfitWhenABarReachesBothItsLevelsAssumingTheTakeProfit()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, LongOpening);
		Backtest backtest = new(strategy, AmbiguityPolicy.AssumeTakeProfit);

		backtest.Process([Bar0, Bar1, BarReachingBothLevels]);

		Position position = Assert.Single(backtest.Positions);
		Assert.Equal(PositionOutcome.TakeProfitHit, position.Outcome);
		Assert.Equal(BarReachingBothLevels.Time, position.CloseTime);
		Assert.Equal(1.1020m, position.ClosePrice);
	}

	[Fact]
	public void ClosesAShortAsAmbiguousWhenABarReachesBothItsLevels()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, new PositionOpening(Side.Short, stopLoss: 1.1020m, takeProfit: 1.0980m));
		Backtest backtest = new(strategy);

		backtest.Process([Bar0, Bar1, BarReachingBothLevels]);

		Position position = Assert.Single(backtest.Positions);
		Assert.Equal(PositionOutcome.Ambiguous, position.Outcome);
	}

	[Fact]
	public void ClosesAPositionAsAmbiguousWhenTheBarItIsOpenedOnReachesBothItsLevels()
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(1, LongOpening);
		Backtest backtest = new(strategy);

		backtest.Process([Bar0, Bar1, BarReachingBothLevels]);

		Position position = Assert.Single(backtest.Positions);
		Assert.Equal(BarReachingBothLevels.Time, position.OpenTime);
		Assert.Equal(PositionOutcome.Ambiguous, position.Outcome);
	}

	[Theory]
	[InlineData(AmbiguityPolicy.Exclude)]
	[InlineData(AmbiguityPolicy.AssumeStopLoss)]
	public void ClosesAPositionAtTheLevelOfTheFirstBarReachingOneWhateverThePolicy(AmbiguityPolicy ambiguityPolicy)
	{
		ScriptedStrategy strategy = new ScriptedStrategy()
			.OpenAfterBar(0, LongOpening);
		Backtest backtest = new(strategy, ambiguityPolicy);

		backtest.Process([Bar0, TestBar.At(1, 1.1000m, 1.1025m, 1.0995m, 1.1010m), BarReachingBothLevels]);

		Position position = Assert.Single(backtest.Positions);
		Assert.Equal(PositionOutcome.TakeProfitHit, position.Outcome);
		Assert.Equal(TestBar.Time(1), position.CloseTime);
	}

	[Fact]
	public void DoesNotTakeAPolicyThatIsNotADefinedValue()
	{
		ScriptedStrategy strategy = new();

		Assert.Throws<ArgumentException>(() => new Backtest(strategy, (AmbiguityPolicy)3));
	}
}