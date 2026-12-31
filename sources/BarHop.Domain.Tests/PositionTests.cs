namespace DustInTheWind.BarHop.Domain.Tests;

/// <summary>
/// The tests of <see cref="Position"/>.
/// </summary>
public sealed class PositionTests
{
	private static readonly DateTime OpenTime = new(2026, 1, 5, 0, 0, 0);

	private static readonly DateTime CloseTime = new(2026, 1, 5, 0, 5, 0);

	[Theory]
	[InlineData(Side.Long, 1.0980, 1.1020)]
	[InlineData(Side.Short, 1.1020, 1.0980)]
	public void OpensAtAPriceBetweenItsLevels(Side side, double stopLoss, double takeProfit)
	{
		Position position = new(side, OpenTime, 1.1000m, (decimal)stopLoss, (decimal)takeProfit);

		Assert.Equal((decimal)stopLoss, position.StopLoss);
		Assert.Equal((decimal)takeProfit, position.TakeProfit);
		Assert.Null(position.Outcome);
	}

	[Theory]
	[InlineData(Side.Long, 1.1000, null)]
	[InlineData(Side.Long, null, 1.0990)]
	[InlineData(Side.Short, 1.0990, null)]
	[InlineData(Side.Short, null, 1.1000)]
	public void DoesNotOpenAtAPriceNotStrictlyBetweenItsLevels(Side side, double? stopLoss, double? takeProfit)
	{
		Assert.Throws<ArgumentException>(() => new Position(side, OpenTime, 1.1000m, (decimal?)stopLoss, (decimal?)takeProfit));
	}

	[Fact]
	public void IsClosedAtThePriceAndWithTheOutcomeGiven()
	{
		Position position = new(Side.Short, OpenTime, 1.1000m);

		position.Close(CloseTime, 1.0990m, PositionOutcome.ClosedByStrategy);

		Assert.True(position.IsClosed);
		Assert.Equal(CloseTime, position.CloseTime);
		Assert.Equal(1.0990m, position.ClosePrice);
		Assert.Equal(PositionOutcome.ClosedByStrategy, position.Outcome);
		Assert.Equal(0.0010m, position.Profit);
	}

	[Fact]
	public void IsClosedAsAmbiguousAtNoPriceAndWithoutProfit()
	{
		Position position = new(Side.Long, OpenTime, 1.1000m, 1.0980m, 1.1020m);

		position.CloseAmbiguous(CloseTime);

		Assert.True(position.IsClosed);
		Assert.Equal(CloseTime, position.CloseTime);
		Assert.Null(position.ClosePrice);
		Assert.Equal(PositionOutcome.Ambiguous, position.Outcome);
		Assert.Null(position.Profit);
	}

	[Fact]
	public void IsNotClosedAtAPriceAsAmbiguous()
	{
		Position position = new(Side.Long, OpenTime, 1.1000m);

		Assert.Throws<ArgumentException>(() => position.Close(CloseTime, 1.1010m, PositionOutcome.Ambiguous));
		Assert.False(position.IsClosed);
	}

	[Fact]
	public void IsNotClosedTwice()
	{
		Position position = new(Side.Long, OpenTime, 1.1000m);
		position.CloseAmbiguous(CloseTime);

		Assert.Throws<InvalidOperationException>(() => position.Close(CloseTime, 1.1010m, PositionOutcome.EndOfData));
	}
}