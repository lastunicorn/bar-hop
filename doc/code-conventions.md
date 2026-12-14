# Code conventions

Conventions for the C# code, on top of what `.editorconfig` sets.

## Lambda parameters

When a lambda passed to a LINQ method, or to a method like it such as `List<T>.RemoveAll`, has a single parameter that stands for the item being processed, name it `x`:

```csharp
return positions
	.Select(x => new PositionRow(x.Side, x.OpenTime, x.OpenPrice, x.CloseTime, x.ClosePrice, x.Profit))
	.ToList();

openPositions.RemoveAll(x => x.Position.IsClosed);
```

## Braces

Prefer no braces around a body made of a single statement, in an `if`, `else`, `for`, `foreach`, `while` or `using`:

```csharp
if (closeRemainingPositions)
	CloseRemainingPositions();
```

A body whose single statement spans several lines keeps its braces, as `csharp_prefer_braces = when_multiline` in `.editorconfig` asks. That includes a statement holding a body of its own:

```csharp
foreach ((Position position, int closeBarIndex) in openPositions)
{
	if (closeBarIndex == barIndex)
		position.Close(bar.Time, bar.Open);
}
```
