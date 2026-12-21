# Keeping the rules in C#

Completes [Keeping the rules](../keeping-the-rules.md).

The dependency rule is checked by `NetArchTest` or `ArchUnitNET`, or by one project per layer, whose references the compiler checks. Each [port](ports.md) and each [adapter](adapters.md) is a project in either case, so that the compiler keeps a port self-contained and a technology's packages in its adapter.
