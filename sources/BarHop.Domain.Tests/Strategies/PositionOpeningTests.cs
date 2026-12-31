using DustInTheWind.BarHop.Domain.Strategies;

namespace DustInTheWind.BarHop.Domain.Tests.Strategies;

/// <summary>
/// The tests of <see cref="PositionOpening"/>.
/// </summary>
public sealed class PositionOpeningTests
{
	[Theory]
	[InlineData(Side.Long, 1.1020, 1.0980)]
	[InlineData(Side.Long, 1.1000, 1.1000)]
	[InlineData(Side.Short, 1.0980, 1.1020)]
	[InlineData(Side.Short, 1.1000, 1.1000)]
	public void DoesNotTakeLevelsOnTheWrongSidesOfEachOther(Side side, double stopLoss, double takeProfit)
	{
		Assert.Throws<ArgumentException>(() => new PositionOpening(side, stopLoss: (decimal)stopLoss, takeProfit: (decimal)takeProfit));
	}

	[Fact]
	public void DoesNotTakeATimeLimitOfLessThanOneBar()
	{
		Assert.Throws<ArgumentOutOfRangeException>(() => new PositionOpening(Side.Long, closeAfterBars: 0));
	}

	[Theory]
	[InlineData(Side.Long, 1.0990, true)]
	[InlineData(Side.Long, 1.0980, false)]
	[InlineData(Side.Long, 1.1020, false)]
	[InlineData(Side.Short, 1.0990, true)]
	[InlineData(Side.Short, 1.0970, false)]
	public void CanBeOpenedAtAPriceStrictlyBetweenItsLevelsOnly(Side side, double price, bool expected)
	{
		PositionOpening opening = side == Side.Long
			? new PositionOpening(side, stopLoss: 1.0980m, takeProfit: 1.1020m)
			: new PositionOpening(side, stopLoss: 1.1020m, takeProfit: 1.0980m);

		Assert.Equal(expected, opening.CanOpenAt((decimal)price));
	}

	[Fact]
	public void CanBeOpenedAtAnyPriceWithoutLevels()
	{
		PositionOpening opening = new(Side.Short);

		Assert.True(opening.CanOpenAt(0.0001m));
	}
}